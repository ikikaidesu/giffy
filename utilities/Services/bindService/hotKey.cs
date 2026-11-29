using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;


namespace giffy.utilities.Services.bindService
{
    // весь этот класс я взял с стековерфлоу переделав под себя, так что я не знаю что делают большинство вещей...
    public class HotKey : IDisposable
    {
        private const int WM_HOTKEY = 0x0312;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(
            IntPtr hWnd,
            int id,
            uint fsModifiers,
            uint vk
        );

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(
            IntPtr hWnd,
            int id
        );

        private readonly HwndSource _source;
        private readonly IntPtr _handle;

        private int _nextId = 0;
        private Dictionary<int, Key> _registeredKeys = new Dictionary<int, Key>();

        public event Action<Key> HotKeyPressed;

        public HotKey(Window window)
        {
            _handle = new WindowInteropHelper(window).EnsureHandle();

            _source = HwndSource.FromHwnd(_handle);
            _source.AddHook(WndProc);
        }

        public bool Register(Key key)
        {
            if (_registeredKeys.Values.Contains(key))
            {
                return false;
            }
            int id = _nextId;
            _nextId++;

            bool result = RegisterHotKey(
                _handle,
                id,
                0,
                (uint)KeyInterop.VirtualKeyFromKey(key)
            );

            if (result == false)
                return false;

            _registeredKeys.Add(id, key);
            return true;
        }

        public void Unregister(int id)
        {
            if (_registeredKeys.ContainsKey(id) == false)
            {
                return;
            }
            UnregisterHotKey(_handle, id);
            _registeredKeys.Remove(id);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();

                if (_registeredKeys.TryGetValue(id, out Key key))
                {
                    HotKeyPressed?.Invoke(key);
                    handled = true;
                }
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            foreach (int id in _registeredKeys.Keys.ToList())
            {
                Unregister(id);
            }

            _source.RemoveHook(WndProc);
        }

        public void DisposeBind(string keyString)
        {
            Enum.TryParse(keyString, true, out Key key);
            int bindId = _registeredKeys.First(ch => ch.Value == key).Key;

            Unregister(bindId);
        }
    }
}
