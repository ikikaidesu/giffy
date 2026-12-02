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
    // весь этот класс я взял с стековерфлоу переделав под себя, так что объяснить все я не смогу...
    public class HotKey : IDisposable
    {
        // адрес/что-то чтобы дать понять винде, что мы остлеижваем нажатия клавиши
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

        // список действующих биндов
        private Dictionary<int, Key> _registeredKeys = new Dictionary<int, Key>();

        public event Action<Key> HotKeyPressed;

        public HotKey(Window window)
        {
            _handle = new WindowInteropHelper(window).EnsureHandle();

            _source = HwndSource.FromHwnd(_handle);
            _source.AddHook(WndProc);
        }

        /// <summary>
        /// Метод регистрации/добавления бинда в список отслеживаемых биндов
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Метод удаления регистрации бинда
        /// </summary>
        /// <param name="id"></param>
        public void Unregister(int id)
        {
            if (_registeredKeys.ContainsKey(id) == false)
            {
                return;
            }
            UnregisterHotKey(_handle, id);
            _registeredKeys.Remove(id);
        }

        /// <summary>
        /// Метод получения сообщений от винды дабы она смогла нам сказать когда клавиша нажата.
        /// Грубо говоря винда сообщает нам когда выбранные нами клавиши нажаты и указывает какая именно
        /// </summary>
        /// <param name="hwnd"></param>
        /// <param name="msg"></param>
        /// <param name="wParam"></param>
        /// <param name="lParam"></param>
        /// <param name="handled"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Метод уничтожения хоткеев
        /// </summary>
        public void Dispose()
        {
            foreach (int id in _registeredKeys.Keys.ToList())
            {
                Unregister(id);
            }

            _source.RemoveHook(WndProc);
        }

        /// <summary>
        /// Метод удаления бинда по его названию
        /// </summary>
        /// <param name="keyString"></param>
        public void DisposeBind(string keyString)
        {
            Enum.TryParse(keyString, true, out Key key);
            int bindId = _registeredKeys.First(ch => ch.Value == key).Key;

            Unregister(bindId);
        }
    }
}
