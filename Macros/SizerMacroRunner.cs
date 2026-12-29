using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using WindowX.Engine;

namespace WindowX.Macros
{
    public sealed class SizerMacroRunner
    {
        private const int SW_MAXIMIZE = 3;
        private const int SW_MINIMIZE = 6;
        private const uint GW_OWNER = 4;
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int DWMWA_CLOAKED = 14;

        private readonly WindowSizingEngine _engine = new WindowSizingEngine();

        // The whole macro is read before it runs, so a syntax error moves nothing.
        public (bool Success, string Error) Run(string macroText, IntPtr activeWindow, bool compensateDwmFrame = true)
        {
            try
            {
                List<Action<RunState>> statements = Parse(macroText ?? string.Empty);
                var state = new RunState(activeWindow, compensateDwmFrame);
                foreach (Action<RunState> statement in statements)
                {
                    statement(state);
                }

                return (true, string.Empty);
            }
            catch (SizerScriptException ex)
            {
                return (false, ex.Message);
            }
        }

        private List<Action<RunState>> Parse(string macroText)
        {
            var reader = new SizerTokenReader(macroText);
            var statements = new List<Action<RunState>>();
            while (reader.Current.Kind != SizerTokenKind.End)
            {
                if (reader.IsName("option"))
                {
                    statements.Add(ReadOption(reader));
                }
                else if (reader.IsName("resize"))
                {
                    statements.Add(ReadResizeBlock(reader));
                }
                else if (reader.Current.Kind == SizerTokenKind.Variable)
                {
                    Action<RunState> assignment = ReadVariable(reader);
                    statements.Add(state => Attempt(state, () => assignment(state)));
                }
                else
                {
                    throw reader.Unexpected("option, resize or a variable");
                }
            }

            return statements;
        }

        // option compensate_frame_effects|ignore_runtime_errors [=] on|off
        private static Action<RunState> ReadOption(SizerTokenReader reader)
        {
            reader.Take();
            bool compensate = reader.IsName("compensate_frame_effects");
            if (!compensate && !reader.IsName("ignore_runtime_errors"))
            {
                throw reader.Unexpected("compensate_frame_effects or ignore_runtime_errors");
            }

            reader.Take();
            reader.TryTake('=');
            bool on = reader.IsName("on");
            if (!on && !reader.IsName("off"))
            {
                throw reader.Unexpected("on or off");
            }

            reader.Take();
            if (compensate)
            {
                return state => state.Context.CompensateDwmFrame = on;
            }

            return state => state.IgnoreErrors = on;
        }

        private static Action<RunState> ReadVariable(SizerTokenReader reader)
        {
            if (reader.Current.Text.StartsWith("$_", StringComparison.Ordinal))
            {
                throw reader.Error($"{reader.Current.Text} is reserved and cannot be assigned");
            }

            string name = reader.Take().Text;
            reader.Expect('=');
            SizerExpressionEvaluator.Node value = SizerExpressionEvaluator.ReadExpression(reader);
            return state => state.Context.Variables[name] = value(state.Context);
        }

        // resize [: active|last|proc[text][:n]|cap[text][:n] [*]] followed by its actions
        private Action<RunState> ReadResizeBlock(SizerTokenReader reader)
        {
            reader.Take();
            var qualifier = new Qualifier("active", string.Empty, 1, false);
            if (reader.TryTake(':'))
            {
                qualifier = ReadQualifier(reader);
            }

            var actions = new List<Action<RunState>>();
            while (true)
            {
                Action<RunState>? action = ReadAction(reader);
                if (action is null)
                {
                    break;
                }

                actions.Add(action);
            }

            return state => RunBlock(state, qualifier, actions);
        }

        private static Qualifier ReadQualifier(SizerTokenReader reader)
        {
            string kind = reader.Current.Text.ToLowerInvariant();
            if (kind is not ("active" or "last" or "proc" or "cap"))
            {
                throw reader.Unexpected("active, last, proc or cap");
            }

            reader.Take();
            string text = string.Empty;
            int index = 1;
            bool hasIndex = false;
            if (kind is "proc" or "cap")
            {
                if (reader.Current.Kind != SizerTokenKind.Text)
                {
                    throw reader.Unexpected("[\"text\"]");
                }

                text = reader.Take().Text;
                if (reader.TryTake(':'))
                {
                    if (!int.TryParse(reader.Current.Text, NumberStyles.None, CultureInfo.InvariantCulture, out index) || index < 1)
                    {
                        throw reader.Unexpected("a window number");
                    }

                    reader.Take();
                    hasIndex = true;
                }
            }

            bool all = reader.TryTake('*');
            if (all && hasIndex)
            {
                throw reader.Error("use a window number or \"*\", not both");
            }

            return new Qualifier(kind, text, index, all);
        }

        // Returns null when the next word does not belong to the resize block.
        private Action<RunState>? ReadAction(SizerTokenReader reader)
        {
            SizerToken token = reader.Current;
            if (token.Kind == SizerTokenKind.Variable)
            {
                return ReadVariable(reader);
            }

            if (token.Kind != SizerTokenKind.Name)
            {
                return null;
            }

            string word = token.Text.ToLowerInvariant();
            switch (word)
            {
                case "maximize":
                case "restore":
                case "minimize":
                    reader.Take();
                    int command = word == "maximize" ? SW_MAXIMIZE
                        : word == "minimize" ? SW_MINIMIZE
                        : NativeMethods.SW_RESTORE;
                    return state => NativeMethods.ShowWindow(state.Context.Window, command);
                case "l":
                case "t":
                case "w":
                case "h":
                    reader.Take();
                    reader.Expect('=');
                    SizerExpressionEvaluator.Node value = SizerExpressionEvaluator.ReadExpression(reader);
                    return state => Move(state, word, value);
                default:
                    return null;
            }
        }

        // Each assignment is applied at once, so later formulas see the new size.
        private void Move(RunState state, string dimension, SizerExpressionEvaluator.Node value)
        {
            IntPtr window = state.Context.Window;

            // A minimized window reports a meaningless size to formulas.
            if (NativeMethods.IsIconic(window))
            {
                NativeMethods.ShowWindow(window, NativeMethods.SW_RESTORE);
            }

            int pixels = SizerExpressionEvaluator.ToInt(value(state.Context));
            var request = new WindowResizeRequest
            {
                Anchor = RelocateAnchor.UserDefined,
                Scope = MonitorScope.AllMonitors,
                Space = CoordinateSpace.MonitorBounds,
                AllowOutsideBounds = true,
                CompensateDwmFrame = state.Context.CompensateDwmFrame
            };

            // Macro positions are screen coordinates; the engine counts from the desktop's corner.
            Rectangle desktop = _engine.GetTargetAreaBounds(window, request.Scope, request.Space);
            switch (dimension)
            {
                case "l":
                    request.CustomLeft = pixels - desktop.Left;
                    break;
                case "t":
                    request.CustomTop = pixels - desktop.Top;
                    break;
                case "w":
                    request.Width = pixels;
                    break;
                default:
                    request.Height = pixels;
                    break;
            }

            WindowResizeResult result = _engine.Apply(window, request);
            if (!result.Success)
            {
                throw new SizerScriptException(result.Message.TrimEnd('.'));
            }
        }

        private static void RunBlock(RunState state, Qualifier qualifier, List<Action<RunState>> actions)
        {
            List<IntPtr> windows = new List<IntPtr>();
            Attempt(state, () => windows = Resolve(state, qualifier));

            SizerEvalContext context = state.Context;
            for (int i = 0; i < windows.Count; i++)
            {
                // Moving a hung window would block, and freeze WindowX with it.
                if (IsHungAppWindow(windows[i]))
                {
                    Attempt(state, () => throw new SizerScriptException("a window is not responding"));
                    continue;
                }

                context.Window = windows[i];
                context.Variables["$_index"] = i + 1;
                context.Variables["$_count"] = windows.Count;
                foreach (Action<RunState> action in actions)
                {
                    Attempt(state, () => action(state));
                }

                state.LastWindow = windows[i];
            }

            context.Window = context.ActiveWindow;
            context.Variables.Remove("$_index");
            context.Variables.Remove("$_count");
        }

        private static List<IntPtr> Resolve(RunState state, Qualifier qualifier)
        {
            if (qualifier.Kind is "active" or "last")
            {
                IntPtr window = qualifier.Kind == "last" && state.LastWindow != IntPtr.Zero
                    ? state.LastWindow
                    : state.Context.ActiveWindow;
                if (window == IntPtr.Zero || !NativeMethods.IsWindow(window))
                {
                    throw new SizerScriptException($"there is no {qualifier.Kind} window");
                }

                return new List<IntPtr> { window };
            }

            List<IntPtr> matches = FindWindows((processId, title) =>
                (qualifier.Kind == "cap" ? title : GetExecutableName(processId))
                    .Contains(qualifier.Text, StringComparison.OrdinalIgnoreCase));
            if (qualifier.All)
            {
                return matches;
            }

            return qualifier.Index <= matches.Count
                ? new List<IntPtr> { matches[qualifier.Index - 1] }
                : throw new SizerScriptException(
                    $"window {qualifier.Index} of {qualifier.Kind}[\"{qualifier.Text}\"] was not found");
        }

        // Top-level application windows of other programs, front to back.
        internal static List<IntPtr> FindWindows(Func<uint, string, bool> isMatch)
        {
            var matches = new List<IntPtr>();
            EnumWindows(
                (window, _) =>
                {
                    if (IsApplicationWindow(window, out uint processId, out string title) && isMatch(processId, title))
                    {
                        matches.Add(window);
                    }

                    return true;
                },
                IntPtr.Zero);
            return matches;
        }

        private static bool IsApplicationWindow(IntPtr window, out uint processId, out string title)
        {
            processId = 0;
            title = string.Empty;

            // Dialogs have a visible owner; cloaked windows are hidden or on another desktop.
            IntPtr owner = GetWindow(window, GW_OWNER);
            if (!IsWindowVisible(window)
                || (owner != IntPtr.Zero && IsWindowVisible(owner))
                || (GetWindowLong(window, GWL_EXSTYLE) & WS_EX_TOOLWINDOW) != 0
                || (DwmGetWindowAttribute(window, DWMWA_CLOAKED, out int cloaked, sizeof(int)) == 0 && cloaked != 0))
            {
                return false;
            }

            GetWindowThreadProcessId(window, out processId);
            var text = new StringBuilder(512);
            GetWindowText(window, text, text.Capacity);
            title = text.ToString();
            var className = new StringBuilder(256);
            GetClassName(window, className, className.Capacity);
            return processId != (uint)Environment.ProcessId
                && title.Length > 0
                && className.ToString() is not ("Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd");
        }

        internal static string GetExecutableName(uint processId)
        {
            try
            {
                using Process process = Process.GetProcessById((int)processId);
                return process.ProcessName + ".exe";
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception)
            {
                // The process ended while the windows were being listed.
                return string.Empty;
            }
        }

        private static void Attempt(RunState state, Action step)
        {
            try
            {
                step();
            }
            catch (SizerScriptException) when (state.IgnoreErrors)
            {
                // "option ignore_runtime_errors = on" asks for exactly this.
            }
        }

        private sealed record Qualifier(string Kind, string Text, int Index, bool All);

        private sealed class RunState
        {
            public RunState(IntPtr activeWindow, bool compensateDwmFrame)
            {
                Context = new SizerEvalContext
                {
                    Window = activeWindow,
                    ActiveWindow = activeWindow,
                    CompensateDwmFrame = compensateDwmFrame
                };
            }

            public SizerEvalContext Context { get; }

            public bool IgnoreErrors { get; set; }

            public IntPtr LastWindow { get; set; }
        }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsHungAppWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);
    }
}
