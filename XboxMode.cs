using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

class Program {
    [DllImport("user32.dll")]
    static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    const uint WM_CLOSE = 0x0010;

    static void PressWinF11() {
        keybd_event(0x5B, 0, 0, UIntPtr.Zero);
        keybd_event(0x7A, 0, 0, UIntPtr.Zero);
        Thread.Sleep(50);
        keybd_event(0x7A, 0, 2, UIntPtr.Zero);
        keybd_event(0x5B, 0, 2, UIntPtr.Zero);
    }

    static IntPtr GetXboxWindowHandle() {
        foreach (Process p in Process.GetProcessesByName("XboxPcApp")) {
            if (p.MainWindowHandle != IntPtr.Zero) {
                return p.MainWindowHandle;
            }
        }
        return IntPtr.Zero;
    }

    [STAThread]
    static void Main() {
        // Clicking XboxMode.exe a second time exits XBOX mode and sends a clean WM_CLOSE to the running host
        Process current = Process.GetCurrentProcess();
        Process[] existing = Process.GetProcessesByName(current.ProcessName);
        if (existing.Length > 1) {
            PressWinF11();
            Thread.Sleep(500);
            foreach (Process p in existing) {
                if (p.Id != current.Id && p.MainWindowHandle != IntPtr.Zero) {
                    PostMessage(p.MainWindowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                }
            }
            return;
        }

        // Real host window so AMD Adrenalin reliably triggers and holds Eyefinity
        Form hostForm = new Form {
            Text = "XboxMode Eyefinity Host",
            FormBorderStyle = FormBorderStyle.None,
            Size = new Size(1, 1),
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-10000, -10000),
            ShowInTaskbar = true,
            Opacity = 0.01
        };

        hostForm.Shown += (s, e) => {
            new Thread(() => {
                // Wait 3.5 seconds for Adrenalin Eyefinity to finish merging displays
                Thread.Sleep(3500);
                PressWinF11();

                // Pull XBOX Mode to the foreground
                Thread.Sleep(1500);
                IntPtr xboxHandle = GetXboxWindowHandle();
                if (xboxHandle != IntPtr.Zero) {
                    SetForegroundWindow(xboxHandle);
                }
            }) { IsBackground = true }.Start();
        };

        // Stays alive unconditionally until you click XboxMode.exe again or close it
        Application.Run(hostForm);
    }
}
