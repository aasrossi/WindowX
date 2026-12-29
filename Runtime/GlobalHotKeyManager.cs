using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WindowX.Config;

namespace WindowX.Runtime
{
    public sealed class GlobalHotKeyManager : NativeWindow, IDisposable
    {
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_NOREPEAT = 0x4000;
        private const int ERROR_INVALID_PARAMETER = 87;

        private readonly Dictionary<int, Action> _callbacks = new Dictionary<int, Action>();
        private int _nextId = 1;
        private bool _disposed;

        public GlobalHotKeyManager()
        {
            CreateHandle(new CreateParams());
        }

        public (bool Success, int Win32Error) Register(HotKeyBinding binding, Action callback)
        {
            ArgumentNullException.ThrowIfNull(binding);
            ArgumentNullException.ThrowIfNull(callback);
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (binding.IsEmpty)
            {
                return (false, ERROR_INVALID_PARAMETER);
            }

            // HotKeyModifiers uses the same bit values as the Win32 MOD_* flags.
            uint modifiers = (uint)binding.Modifiers | MOD_NOREPEAT;
            if (!RegisterHotKey(Handle, _nextId, modifiers, (uint)binding.VirtualKey))
            {
                return (false, Marshal.GetLastWin32Error());
            }

            _callbacks[_nextId] = callback;
            _nextId++;
            return (true, 0);
        }

        public void UnregisterAll()
        {
            foreach (int id in _callbacks.Keys)
            {
                UnregisterHotKey(Handle, id);
            }

            _callbacks.Clear();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            UnregisterAll();
            DestroyHandle();
            _disposed = true;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && _callbacks.TryGetValue(m.WParam.ToInt32(), out Action? callback))
            {
                callback();
                return;
            }

            base.WndProc(ref m);
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }
}
