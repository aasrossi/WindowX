using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using WindowX.Config;
using WindowX.Engine;
using WindowX.Macros;
using WindowX.UI;

namespace WindowX.Runtime
{
    // Outcome of registering one configured hot key; ErrorCode is 0 when it succeeded.
    public sealed record HotKeyStatus(string Name, string HotKey, bool Registered, int ErrorCode);

    public sealed class SizerApplicationContext : ApplicationContext
    {
        private const string AppName = "WindowX";
        private const int BalloonMilliseconds = 5000;
        private const int ERROR_HOTKEY_ALREADY_REGISTERED = 1409;

        private readonly SizerConfigStore _store = new SizerConfigStore();
        private readonly WindowSizingEngine _engine = new WindowSizingEngine();
        private readonly GlobalHotKeyManager _hotKeys = new GlobalHotKeyManager();
        private readonly SizerMenuBuilder _menuBuilder;
        private readonly ContextMenuStrip _trayMenu;
        private readonly NotifyIcon _notifyIcon;
        private readonly Icon _trayIcon = LoadTrayIcon();
        private readonly string _configPath;
        private readonly SizerConfiguration _config;
        private readonly bool _canSave;
        private ContextMenuStrip? _popupMenu;
        private ConfigForm? _configForm;
        private ResizeTooltipTracker? _tooltipTracker;
        private BorderRightClickHook? _borderHook;
        private IntPtr _targetWindow;
        private readonly List<HotKeyStatus> _hotKeyStatuses = new List<HotKeyStatus>();

        // Results of the last registration pass, for the Hot Keys tab.
        public IReadOnlyList<HotKeyStatus> HotKeyStatuses => _hotKeyStatuses;

        public SizerApplicationContext(string[] args)
        {
            _configPath = _store.GetDefaultConfigPath();
            _config = LoadConfiguration(_configPath, out _canSave);
            _menuBuilder = new SizerMenuBuilder(entry => RunEntry(entry, _targetWindow));

            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("Configure...", null, (_, _) => ShowConfigForm());
            _trayMenu.Items.Add("Exit", null, (_, _) => ExitThread());

            _notifyIcon = new NotifyIcon
            {
                Icon = _trayIcon,
                Text = AppName,
                ContextMenuStrip = _trayMenu,
                Visible = true
            };
            _notifyIcon.MouseClick += notifyIcon_MouseClick;
            _notifyIcon.DoubleClick += notifyIcon_DoubleClick;

            RegisterHotKeys();
            if (!_config.Options.StartInSafeMode)
            {
                StartHooks();
            }

            if (!Array.Exists(args, arg => string.Equals(arg, "-tray", StringComparison.OrdinalIgnoreCase)))
            {
                ShowConfigForm();
            }
        }

        protected override void ExitThreadCore()
        {
            ReleaseShellResources();
            base.ExitThreadCore();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ReleaseShellResources();
                _popupMenu?.Dispose();
                _trayMenu.Dispose();
            }

            base.Dispose(disposing);
        }

        private void ReleaseShellResources()
        {
            _configForm?.Dispose();
            _borderHook?.Dispose();
            _tooltipTracker?.Dispose();
            _hotKeys.Dispose();
            _notifyIcon.Dispose();
            _trayIcon.Dispose();
        }

        // The application icon, at the frame size that fits the tray.
        private static Icon LoadTrayIcon()
        {
            using Stream stream = typeof(SizerApplicationContext).Assembly.GetManifestResourceStream("WindowX.wxlogo.ico")!;
            return new Icon(stream, SystemInformation.SmallIconSize);
        }

        private SizerConfiguration LoadConfiguration(string path, out bool canSave)
        {
            try
            {
                SizerConfiguration configuration = _store.Load(path);
                canSave = true;
                return configuration;
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                canSave = false;
                MessageBox.Show(
                    $"The configuration file could not be loaded:\n{path}\n\n{ex.Message}\n\n" +
                    "Default settings are used for this session. The file will not be overwritten.",
                    AppName,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return SizerConfiguration.CreateDefault();
            }
        }

        private void RegisterHotKeys()
        {
            var failures = new List<string>();
            _hotKeyStatuses.Clear();
            TryRegisterHotKey(_config.Options.MenuHotKey, ShowPopupMenu, "popup menu", failures);
            RegisterEntryHotKeys(_config.MenuItems, 0, failures);
            if (failures.Count > 0)
            {
                Notify("Hotkey not available: " + string.Join("; ", failures), ToolTipIcon.Warning);
            }
        }

        private void RegisterEntryHotKeys(IEnumerable<SizerMenuEntry> entries, int depth, List<string> failures)
        {
            foreach (SizerMenuEntry entry in entries)
            {
                if (entry.Kind == MenuItemKind.Group)
                {
                    if (depth < SizerMenuEntry.MaxGroupDepth)
                    {
                        RegisterEntryHotKeys(entry.Children, depth + 1, failures);
                    }
                }
                else if (entry.Kind != MenuItemKind.Separator)
                {
                    TryRegisterHotKey(entry.HotKey, () => RunHotKeyEntry(entry), entry.Description, failures);
                }
            }
        }

        private void TryRegisterHotKey(HotKeyBinding binding, Action callback, string name, List<string> failures)
        {
            if (binding.IsEmpty)
            {
                return;
            }

            (bool success, int error) = _hotKeys.Register(binding, callback);
            _hotKeyStatuses.Add(new HotKeyStatus(name, binding.ToDisplayString(), success, success ? 0 : error));
            if (!success)
            {
                string reason = error == ERROR_HOTKEY_ALREADY_REGISTERED ? "already in use" : $"Win32 error {error}";
                failures.Add($"{binding.ToDisplayString()} ({name}, {reason})");
            }
        }

        private void ShowPopupMenu()
        {
            IntPtr foreground = NativeMethods.GetForegroundWindow();
            if (IsOwnWindow(foreground) && _popupMenu is { Visible: true })
            {
                return;
            }

            IntPtr target = IsUsableTarget(foreground) ? foreground : IntPtr.Zero;
            ShowMenuFor(target, Cursor.Position);
        }

        private void ShowBorderMenu(IntPtr window, Point location)
        {
            // A mouse hook gives no right to take the foreground; an empty mouse input restores it.
            var input = new INPUT { Type = INPUT_MOUSE };
            SendInput(1, ref input, Marshal.SizeOf<INPUT>());
            ShowMenuFor(window, location);
        }

        private void ShowMenuFor(IntPtr target, Point location)
        {
            _targetWindow = target;

            _popupMenu?.Dispose();
            _popupMenu = _menuBuilder.Build(_config.MenuItems);
            _popupMenu.Closed += (_, e) =>
            {
                // The configuration window keeps the focus when it is open.
                if (_configForm is { Visible: true })
                {
                    return;
                }

                // Give focus back after Esc or a selection, but not when the user clicked elsewhere.
                if (target != IntPtr.Zero
                    && e.CloseReason is ToolStripDropDownCloseReason.Keyboard or ToolStripDropDownCloseReason.ItemClicked)
                {
                    SetForegroundWindow(target);
                }
            };
            _popupMenu.Show(location);

            // Without this the menu does not close when the user clicks outside it.
            SetForegroundWindow(_popupMenu.Handle);
        }

        private void RunHotKeyEntry(SizerMenuEntry entry)
        {
            IntPtr foreground = NativeMethods.GetForegroundWindow();
            RunEntry(entry, IsUsableTarget(foreground) ? foreground : IntPtr.Zero);
        }

        private void RunEntry(SizerMenuEntry entry, IntPtr target)
        {
            switch (entry.Kind)
            {
                case MenuItemKind.Size:
                    ApplySize(entry, target);
                    break;
                case MenuItemKind.CurrentAsNewEntry:
                    AddCurrentAsNewEntry(target);
                    break;
                case MenuItemKind.Configure:
                    ShowConfigForm();
                    break;
                case MenuItemKind.Macro:
                    RunMacro(entry, target);
                    break;
            }
        }

        private void ApplySize(SizerMenuEntry entry, IntPtr target)
        {
            if (target == IntPtr.Zero)
            {
                Notify("There is no window to resize.", ToolTipIcon.Info);
                return;
            }

            var context = new SizerEvalContext
            {
                Window = target,
                ActiveWindow = target,
                CompensateDwmFrame = _config.Options.CompensateDwmFrame
            };
            int? width = null;
            int? height = null;
            int? left = null;
            int? top = null;
            try
            {
                if (!entry.DontResize)
                {
                    width = EvaluateOptional(entry.WidthExpression, context);
                    height = EvaluateOptional(entry.HeightExpression, context);
                }

                if (entry.Anchor == RelocateAnchor.UserDefined)
                {
                    left = EvaluateOptional(entry.CustomLeftExpression, context);
                    top = EvaluateOptional(entry.CustomTopExpression, context);
                }
            }
            catch (SizerScriptException ex)
            {
                Notify($"\"{entry.Description}\" was not applied: {ex.Message}.", ToolTipIcon.Warning);
                return;
            }

            var request = new WindowResizeRequest
            {
                Width = width,
                Height = height,
                DontResize = entry.DontResize,
                Anchor = entry.Anchor,
                MonitorIndex = entry.MonitorIndex,
                CustomLeft = left,
                CustomTop = top,
                Scope = entry.Scope,
                Space = entry.Space,
                AllowOutsideBounds = entry.AllowOutsideBounds,
                CompensateDwmFrame = _config.Options.CompensateDwmFrame
            };

            WindowResizeResult result = _engine.Apply(target, request);
            if (!result.Success)
            {
                Notify(result.Message, ToolTipIcon.Warning);
            }
        }

        private void AddCurrentAsNewEntry(IntPtr target)
        {
            if (!_canSave)
            {
                Notify("Nothing was added: sizer.xml could not be loaded, so it will not be overwritten.", ToolTipIcon.Warning);
                return;
            }

            // The open window edits its own copy and would overwrite the new entry.
            if (_configForm is not null)
            {
                Notify("Nothing was added: close the configuration window first.", ToolTipIcon.Info);
                return;
            }

            Rectangle bounds = _engine.GetVisibleWindowBounds(target, _config.Options.CompensateDwmFrame);
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                Notify("There is no window to read a size from.", ToolTipIcon.Info);
                return;
            }

            Rectangle workArea = _engine.GetTargetAreaBounds(target, MonitorScope.ActiveWindowMonitor, CoordinateSpace.WorkArea);
            string width = bounds.Width.ToString(CultureInfo.InvariantCulture);
            string height = bounds.Height.ToString(CultureInfo.InvariantCulture);
            var entry = new SizerMenuEntry
            {
                Description = $"{width}x{height}",
                WidthExpression = width,
                HeightExpression = height,
                // A size larger than the work area would otherwise be shrunk when applied.
                Space = bounds.Width > workArea.Width || bounds.Height > workArea.Height
                    ? CoordinateSpace.MonitorBounds
                    : CoordinateSpace.WorkArea
            };

            // New sizes join the other sizes, above the first separator.
            int separator = _config.MenuItems.FindIndex(item => item.Kind == MenuItemKind.Separator);
            int index = separator < 0 ? _config.MenuItems.Count : separator;
            _config.MenuItems.Insert(index, entry);

            try
            {
                _store.Save(_configPath, _config);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
            {
                _config.MenuItems.RemoveAt(index);
                Notify($"Could not save {_configPath}: {ex.Message}", ToolTipIcon.Warning);
                return;
            }

            Notify($"Added {entry.Description} to the menu.", ToolTipIcon.Info);
        }

        private void ShowConfigForm()
        {
            if (_configForm is null)
            {
                _configForm = new ConfigForm(_config, _store, _configPath, ApplyConfiguration, () => HotKeyStatuses);
                _configForm.FormClosed += configForm_FormClosed;
            }
            else if (_configForm.WindowState == FormWindowState.Minimized)
            {
                _configForm.WindowState = FormWindowState.Normal;
            }

            _configForm.Show();
            _configForm.BringToFront();
            _configForm.Activate();

            // A dialog opened by the form must come to the front instead of the disabled form.
            SetForegroundWindow(GetLastActivePopup(_configForm.Handle));
        }

        private void configForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _configForm = null;
        }

        private void notifyIcon_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowConfigForm();
            }
        }

        private void notifyIcon_DoubleClick(object? sender, EventArgs e)
        {
            ShowConfigForm();
        }

        private void ApplyConfiguration(SizerConfiguration configuration)
        {
            _config.Options = configuration.Options;
            _config.MenuItems = configuration.MenuItems;
            _tooltipTracker?.UpdateOptions(_config.Options.TooltipMode, _config.Options.CompensateDwmFrame);
            SaveConfiguration();
            _hotKeys.UnregisterAll();
            RegisterHotKeys();
        }

        private void StartHooks()
        {
            _tooltipTracker = new ResizeTooltipTracker();
            _tooltipTracker.UpdateOptions(_config.Options.TooltipMode, _config.Options.CompensateDwmFrame);
            _borderHook = new BorderRightClickHook(IsUsableTarget, ShowBorderMenu);
            bool tooltipStarted = _tooltipTracker.Start();
            bool borderStarted = _borderHook.Start();
            if (!tooltipStarted || !borderStarted)
            {
                Notify("The resize tooltip or the border right-click could not be started.", ToolTipIcon.Warning);
            }
        }

        private void SaveConfiguration()
        {
            if (!_canSave)
            {
                Notify("Changes apply to this session only: sizer.xml could not be loaded, so it will not be overwritten.", ToolTipIcon.Warning);
                return;
            }

            try
            {
                _store.Save(_configPath, _config);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
            {
                MessageBox.Show(
                    $"Could not save {_configPath}:\n{ex.Message}\n\nThe changes apply to this session only.",
                    AppName,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void RunMacro(SizerMenuEntry entry, IntPtr target)
        {
            (bool success, string error) = CSharpMacroRunner.Run(entry.MacroText, target, _config.Options.CompensateDwmFrame);
            if (!success)
            {
                Notify($"Macro \"{entry.Description}\" stopped: {error}.", ToolTipIcon.Warning);
            }
        }

        private void Notify(string message, ToolTipIcon icon) =>
            _notifyIcon.ShowBalloonTip(BalloonMilliseconds, AppName, message, icon);

        private static int? EvaluateOptional(string expression, SizerEvalContext context) =>
            string.IsNullOrWhiteSpace(expression) ? null : SizerExpressionEvaluator.Evaluate(expression, context);

        private static bool IsOwnWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero)
            {
                return false;
            }

            GetWindowThreadProcessId(hWnd, out uint processId);
            return processId == (uint)Environment.ProcessId;
        }

        private static bool IsUsableTarget(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero || IsOwnWindow(hWnd))
            {
                return false;
            }

            var className = new StringBuilder(256);
            GetClassName(hWnd, className, className.Capacity);

            // The desktop and taskbars can hold the foreground but must never be resized.
            return className.ToString() is not ("Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd");
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private const uint INPUT_MOUSE = 0;

        // Mirrors the Win32 INPUT structure; the mouse member is the largest of its union.
        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint Type;
            public MOUSEINPUT Mouse;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int X;
            public int Y;
            public uint MouseData;
            public uint Flags;
            public uint Time;
            public IntPtr ExtraInfo;
        }

        [DllImport("user32.dll")]
        private static extern uint SendInput(uint nInputs, ref INPUT pInputs, int cbSize);

        // Gives the window's open dialog, or the window itself when it has none.
        [DllImport("user32.dll")]
        private static extern IntPtr GetLastActivePopup(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
    }
}
