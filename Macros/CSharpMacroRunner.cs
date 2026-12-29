using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using WindowX.Engine;

namespace WindowX.Macros
{
    // The members a C# macro can use by name. Helpers throw when they cannot do what was asked.
    public sealed class MacroGlobals
    {
        private const int SW_MAXIMIZE = 3;
        private const int SW_MINIMIZE = 6;

        public MacroGlobals(IntPtr targetWindow, WindowSizingEngine engine, bool compensateDwmFrame)
        {
            TargetWindow = targetWindow;
            Engine = engine;
            CompensateDwmFrame = compensateDwmFrame;
        }

        public IntPtr TargetWindow { get; }

        public WindowSizingEngine Engine { get; }

        public bool CompensateDwmFrame { get; set; }

        public void Resize(
            int? w,
            int? h,
            RelocateAnchor anchor = RelocateAnchor.DontMove,
            int? monitorIndex = null,
            CoordinateSpace space = CoordinateSpace.WorkArea,
            IntPtr? hwnd = null)
        {
            Apply(Require(hwnd), new WindowResizeRequest
            {
                Width = w,
                Height = h,
                Anchor = anchor,
                MonitorIndex = monitorIndex,
                Space = space
            });
        }

        // x and y are screen coordinates; the window may be placed partly off screen.
        public void Move(int x, int y, int? w = null, int? h = null, IntPtr? hwnd = null)
        {
            IntPtr window = Require(hwnd);
            Rectangle desktop = Engine.GetTargetAreaBounds(window, MonitorScope.AllMonitors, CoordinateSpace.MonitorBounds);
            Apply(window, new WindowResizeRequest
            {
                Width = w,
                Height = h,
                Anchor = RelocateAnchor.UserDefined,
                CustomLeft = x - desktop.Left,
                CustomTop = y - desktop.Top,
                Scope = MonitorScope.AllMonitors,
                Space = CoordinateSpace.MonitorBounds,
                AllowOutsideBounds = true
            });
        }

        // Application windows of other programs, front to back; both filters ignore case.
        public IReadOnlyList<IntPtr> FindWindows(string? processContains = null, string? titleContains = null) =>
            SizerMacroRunner.FindWindows((processId, title) =>
                (titleContains is null || title.Contains(titleContains, StringComparison.OrdinalIgnoreCase))
                && (processContains is null || SizerMacroRunner.GetExecutableName(processId)
                    .Contains(processContains, StringComparison.OrdinalIgnoreCase)));

        public void Maximize(IntPtr? hwnd = null) => NativeMethods.ShowWindow(Require(hwnd), SW_MAXIMIZE);

        public void Minimize(IntPtr? hwnd = null) => NativeMethods.ShowWindow(Require(hwnd), SW_MINIMIZE);

        public void Restore(IntPtr? hwnd = null) => NativeMethods.ShowWindow(Require(hwnd), NativeMethods.SW_RESTORE);

        private IntPtr Require(IntPtr? hwnd)
        {
            IntPtr window = hwnd ?? TargetWindow;
            if (window == IntPtr.Zero || !NativeMethods.IsWindow(window))
            {
                throw new InvalidOperationException("there is no target window");
            }

            // Moving a hung window would block, and freeze WindowX with it.
            if (SizerMacroRunner.IsHungAppWindow(window))
            {
                throw new InvalidOperationException("a window is not responding");
            }

            return window;
        }

        private void Apply(IntPtr window, WindowResizeRequest request)
        {
            request.CompensateDwmFrame = CompensateDwmFrame;
            WindowResizeResult result = Engine.Apply(window, request);
            if (!result.Success)
            {
                throw new InvalidOperationException(result.Message);
            }
        }
    }

    // Macros run with the full rights of the user who runs WindowX; they are not sandboxed.
    public static class CSharpMacroRunner
    {
        private static readonly ConcurrentDictionary<string, ScriptRunner<object>> Compiled =
            new ConcurrentDictionary<string, ScriptRunner<object>>(StringComparer.Ordinal);

        private static readonly ScriptOptions Options = ScriptOptions.Default
            .AddReferences(
                typeof(object).Assembly,
                typeof(Enumerable).Assembly,
                typeof(Point).Assembly,
                typeof(WindowSizingEngine).Assembly)
            .AddImports("System", "System.Drawing", "System.Linq", "System.Collections.Generic", "WindowX.Engine");

        public static (bool Success, string Error) Run(string code, IntPtr target, bool compensateDwmFrame = true)
        {
            SynchronizationContext? callerContext = SynchronizationContext.Current;
            try
            {
                code ??= string.Empty;
                if (!Compiled.TryGetValue(code, out ScriptRunner<object>? runner))
                {
                    Script<object> script = CSharpScript.Create<object>(code, Options, typeof(MacroGlobals));
                    Diagnostic? error = script.Compile()
                        .FirstOrDefault(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
                    if (error is not null)
                    {
                        int line = error.Location.GetLineSpan().StartLinePosition.Line + 1;
                        return (false, $"line {line}: {error.GetMessage().TrimEnd('.')}");
                    }

                    runner = script.CreateDelegate();
                    Compiled[code] = runner;
                }

                // A macro that awaits would otherwise post back to this blocked thread and hang.
                SynchronizationContext.SetSynchronizationContext(null);
                runner(new MacroGlobals(target, new WindowSizingEngine(), compensateDwmFrame)).GetAwaiter().GetResult();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                // A macro is user code and may throw anything; none of it may end WindowX.
                return (false, ex.Message.TrimEnd('.'));
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(callerContext);
            }
        }
    }
}
