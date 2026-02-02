#nullable enable
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace KeyboardHookApp
{
    public static class GlobalKeyboardHook
    {
        private const int WhKeyboardLl = 13;
        private static IntPtr _hookId = IntPtr.Zero;
        private static readonly LowLevelKeyboardProc Proc = HookCallback;

        public static event EventHandler<KeyPressEventArgsWinForms>? KeyPressed;

        public static void SetHook()
        {
            _hookId = SetHook(Proc);
        }

        public static void Unhook()
        {
            UnhookWindowsHookEx(_hookId);
        }

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using var curProcess = Process.GetCurrentProcess();
            using var curModule = curProcess.MainModule;
            return curModule != null
                ? SetWindowsHookEx(WhKeyboardLl, proc, GetModuleHandle(curModule.ModuleName), IntPtr.Zero)
                : IntPtr.Zero;
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode < 0)
            {
                return CallNextHookEx(_hookId, nCode, wParam, lParam);
            }

            var kbInfo = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))!;
            var key = (Keys)kbInfo.vkCode;

            switch ((int)wParam) // 修正：确保 case 语句接收编译时常量
            {
                case WmKeydown:
                case WmSystemKeydown:
                    {
                        var keyboardState = new byte[256];
                        GetKeyboardState(keyboardState);
                        var sb = new StringBuilder(2);
                        if (ToUnicode(kbInfo.vkCode, kbInfo.scanCode, keyboardState, sb, sb.Capacity, 0) > 0)
                        {
                            KeyPressed?.Invoke(null, new KeyPressEventArgsWinForms(sb.ToString(), key));
                        }
                        break;
                    }
            }

            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private const int WmKeydown = 0x0100;
        private const int WmSystemKeydown = 0x0104;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, IntPtr dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern int ToUnicode(uint wVirtKey, uint wScanCode, byte[] lpKeyState,
            [Out, MarshalAs(UnmanagedType.LPWStr, SizeParamIndex = 4)] StringBuilder pwszBuff, int cchBuff, uint flags);

        [DllImport("user32.dll")]
        private static extern bool GetKeyboardState(byte[] lpKeyState);

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
    }

    public class KeyPressEventArgsWinForms : EventArgs
    {
        public string? Character { get; }
        public Keys Key { get; }

        public KeyPressEventArgsWinForms(string? character, Keys key)
        {
            Character = character;
            Key = key;
        }
    }
}
