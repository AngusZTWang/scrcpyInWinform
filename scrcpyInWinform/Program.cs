using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace scrcpyInWinform
{
    internal static class Program
    {
        // DPI 感知 V2：Win32 GetClientRect 返回物理像素，WinForms ClientSize 也按物理算，不打架
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr DPIAwarenessContext);
        private static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool AllowSetForegroundWindow(int dwProcessId);

        private const string MutexName = "scrcpyInWinform_SingleInstance";
        private const string ActivateEventName = "scrcpyInWinform_Activate";

        [STAThread]
        static void Main(string[] args)
        {
            // 单实例：已有实例运行时，通知它还原并获取焦点，然后退出
            using (var mutex = new Mutex(true, MutexName, out bool createdNew))
            {
                if (!createdNew)
                {
                    try
                    {
                        AllowSetForegroundWindow(-1); // ASFW_ANY：授权旧实例把窗口置前
                        using (var ev = EventWaitHandle.OpenExisting(ActivateEventName))
                            ev.Set();
                    }
                    catch { }
                    return;
                }

                using (var activateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ActivateEventName))
                {
                    StartActivateListener(activateEvent);
                    Run(args);
                }
            }
        }

        private static void StartActivateListener(EventWaitHandle activateEvent)
        {
            var t = new Thread(() =>
            {
                while (true)
                {
                    activateEvent.WaitOne();
                    Form target = null;
                    foreach (Form f in Application.OpenForms)
                    {
                        if (f is MainForm) { target = f; break; }
                    }
                    if (target == null)
                    {
                        foreach (Form f in Application.OpenForms) { target = f; break; }
                    }
                    if (target == null) continue;

                    var form = target;
                    form.BeginInvoke(new Action(() =>
                    {
                        if (form.WindowState == FormWindowState.Minimized)
                            form.WindowState = FormWindowState.Normal;
                        form.Show();
                        form.Activate();
                        SetForegroundWindow(form.Handle);
                    }));
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        private static void Run(string[] args)
        {
            // === DPI V2 ===
            try { SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2); } catch { }

            // === AntdUI 主题 ===
            AntdUI.Config.Theme().Dark("#000", "#fff").Light("#fff", "#000").Header("f3f3f3", "111111").FormBorderColor();
            AntdUI.Config.TextRenderingHighQuality = true;
            AntdUI.Config.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            AntdUI.Config.IsDark = true;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoadForm());
        }
    }

}
