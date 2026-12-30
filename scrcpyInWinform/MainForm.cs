using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace scrcpyInWinform
{
    public partial class MainForm : AntdUI.Window
    {
        private readonly Process _cmd;
        private readonly IntPtr _hScrcpy;
        private readonly int _videoW;
        private readonly int _videoH;
        // 四周各缩 4px，露出 panel1 边缘让鼠标能穿透到 MainForm，
        // 否则 scrcpy 子窗口会吃掉所有鼠标消息，AntdUI 的边缘 resize 逻辑收不到触发
        private const int pad = 4;
        /// <summary>scrcpy.exe 所在目录（adb.exe 也在这）</summary>
        private readonly string _scrcpyDir;
        private NotifyIcon _notifyIcon;

        public MainForm(IntPtr hScrcpy, Process cmd, int videoW, int videoH, string scrcpyDir)
        {
            _hScrcpy = hScrcpy;
            _cmd = cmd;
            _videoW = videoW;
            _videoH = videoH;
            _scrcpyDir = scrcpyDir;
            InitializeComponent();
            InitTray();
            switch_tray.Checked = true;
        }

        /// <summary>初始化托盘图标 + 右键菜单（还原/退出）</summary>
        private void InitTray()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("还原", null, (s, e) => RestoreWindow());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("退出", null, (s, e) => { switch_tray.Checked = false; Close(); });

            _notifyIcon = new NotifyIcon
            {
                Text = "scrcpy",
                Icon = this.Icon ?? SystemIcons.Application,
                Visible = true,         // 默认隐藏，开关打开才显示
                ContextMenuStrip = menu
            };
            // 左键单击还原；右键由 ContextMenuStrip 自动弹出
            _notifyIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) RestoreWindow();
            };
            _notifyIcon.MouseDoubleClick += (s, e) => RestoreWindow();
        }

        private void RestoreWindow()
        {
            if (this.Visible)
            {
                this.Hide();
                return;
            }
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void menu3_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            if (e.Value is AntdUI.MenuItem item && item.Tag is string code)
            {
                BeginInvoke(() =>
                {
                    DoMenuAction(code);
                });
            }
        }

        /// <summary>btn_more 和 menu3 共用的菜单动作分发</summary>
        private void DoMenuAction(string code)
        {
            switch (code)
            {
                case "home": AdbKeyevent("3"); break;            // KEYCODE_HOME
                case "back": AdbKeyevent("4"); break;           // KEYCODE_BACK
                case "recent": AdbKeyevent("187"); break;       // KEYCODE_APP_SWITCH
                case "menu": AdbKeyevent("82"); break;          // KEYCODE_MENU
                case "volume_up": AdbKeyevent("24"); break;     // KEYCODE_VOLUME_UP
                case "volume_down": AdbKeyevent("25"); break;   // KEYCODE_VOLUME_DOWN
                case "power": AdbKeyevent("26"); break;         // KEYCODE_POWER
                case "screen_off": PostScrcpyKey(VK_MENU, (byte)'O'); break;
                case "expand_notif": PostScrcpyKey(VK_MENU, (byte)'N'); break;
                case "copy": PostScrcpyKey(VK_MENU, (byte)'C'); break;
                case "cut": PostScrcpyKey(VK_MENU, (byte)'X'); break;
                case "paste": PostScrcpyKey(VK_MENU, (byte)'V'); break;
                case "clipboard_img_to_phone": ClipboardImageToPhone(); break;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            EmbedScrcpy();
        }

        private void EmbedScrcpy()
        {
            if (_hScrcpy == IntPtr.Zero) return;

            // 1) 先强制隐藏 scrcpy 原窗，避免中间态闪烁
            Win32.ShowWindow(_hScrcpy, Win32.SW_HIDE);

            // 2) 改风格：去掉标题栏/边框/菜单
            //    关键：★保留 WS_POPUP，不加 WS_CHILD ★
            //    SDL 对 WS_CHILD 子窗口不开启完整的键盘快捷键分发链（Alt/MOD 键监听失效），
            //    必须保持 scrcpy 是顶级窗口身份，SetParent 仍然会把它挂在 panel1 下并跟随移动
            int style = Win32.GetWindowLong(_hScrcpy, Win32.GWL_STYLE);
            style &= ~(Win32.WS_CAPTION | Win32.WS_THICKFRAME |
                       Win32.WS_SYSMENU | Win32.WS_MINIMIZEBOX | Win32.WS_MAXIMIZEBOX);
            // 不加 WS_CHILD！保持 WS_POPUP / WS_OVERLAPPEDWINDOW 身份
            style |= Win32.WS_CLIPCHILDREN | Win32.WS_CLIPSIBLINGS;
            Win32.SetWindowLong(_hScrcpy, Win32.GWL_STYLE, style);

            int exStyle = Win32.GetWindowLong(_hScrcpy, Win32.GWL_EXSTYLE);
            exStyle &= ~(Win32.WS_EX_APPWINDOW | Win32.WS_EX_WINDOWEDGE | Win32.WS_EX_CLIENTEDGE);
            exStyle |= Win32.WS_EX_TOOLWINDOW;
            Win32.SetWindowLong(_hScrcpy, Win32.GWL_EXSTYLE, exStyle);

            // 3) 改父子关系
            Win32.SetParent(_hScrcpy, panel1.Handle);

            // 4) 宿主位置 → 屏幕右侧停靠
            var wa = Screen.FromControl(this).WorkingArea;
            this.Location = new Point(wa.Right - _videoW - menu3.Width - 20, wa.Top + 5);
            this.ClientSize = new Size(_videoW + menu3.Width + pad * 2, _videoH + windowBar.Height + pad * 2);

            // 5) scrcpy 填满 Panel
            ResizeScrcpy();

            // 6) 让 scrcpy 在宿主里可见
            Win32.ShowWindow(_hScrcpy, Win32.SW_SHOW);

            // 7) 后台监控连接状态：scrcpy 进程退出 / SDL 窗口消失 → 自动关软件
            StartWatchDog();
        }

        private volatile bool _watchDogStop = false;
        private void StartWatchDog()
        {
            var t = new Thread(() =>
            {
                while (!_watchDogStop)
                {
                    Thread.Sleep(1000);
                    if (_watchDogStop) break;

                    bool dead = false;
                    string reason = null;

                    // 检查 1：启动的 cmd 进程是否已退出（scrcpy 是它的子进程，adb 断开时 scrcpy 会先死，cmd 也随之退出）
                    if (_cmd != null && _cmd.HasExited)
                    {
                        dead = true;
                        reason = "scrcpy 进程已退出";
                    }
                    // 检查 2：HWND 对应的 SDL 窗口是否还活着（某些情况下 cmd 还活着但 scrcpy 窗口没了）
                    else if (!Win32.IsWindow(_hScrcpy))
                    {
                        dead = true;
                        reason = "scrcpy 窗口已消失";
                    }

                    if (dead)
                    {
                        _watchDogStop = true;
                        this.BeginInvoke(new Action(() =>
                        {
                            //MessageBox.Show("连接已断开：" + reason, "scrcpyInWinform",
                            //    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }));
                        return;
                    }
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void ResizeScrcpy()
        {
            if (_hScrcpy == IntPtr.Zero) return;
            Win32.MoveWindow(_hScrcpy, pad, pad, panel1.Width - pad * 2, panel1.Height - pad * 2, true);
        }

        private void panel1_Resize(object sender, EventArgs e)
        {
            ResizeScrcpy();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 拦截：开关打开 + 用户主动点关闭 + 不是托盘菜单"退出" → 最小化到托盘而非退出
            if (switch_tray.Checked && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                return;
            }

            _watchDogStop = true;
            try { foreach (var p in Process.GetProcessesByName("scrcpy")) p.Kill(); } catch { }
            if (_cmd != null && !_cmd.HasExited)
            {
                try { _cmd.Kill(); } catch { }
            }
            // 真实退出：隐藏并释放托盘图标
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
                _notifyIcon = null;
            }
        }
        // ===== PostMessage 常量与 helper =====

        private const byte VK_MENU = 0x12;   // Alt
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;

        /// <summary>
        /// 构造 WM_KEYDOWN / WM_KEYUP 的 lParam
        /// 格式：[31]transition [30]prev [29]context [16-23]scancode [0-15]repeat
        /// key=虚拟键码，altHeld=Alt是否按下（影响 context code bit29）
        /// </summary>
        private static IntPtr KeyLParam(byte key, bool isDown, bool altHeld)
        {
            uint scan = Win32.MapVirtualKey(key, 0); // MAPVK_VK_TO_VSC = 0
            uint ctx = altHeld ? (1u << 29) : 0;    // bit29 context code
            uint prev = isDown ? 0u : (1u << 30);   // bit30 previous state
            uint trans = isDown ? 0u : (1u << 31);  // bit31 transition state
            uint lparam = 1 | (scan << 16) | ctx | prev | trans;
            return new IntPtr((int)lparam);
        }

        /// <summary>发 MOD(Alt) + 单键 → WM_KEYDOWN/WM_KEYUP 到 scrcpy HWND</summary>
        private void PostScrcpyKey(byte mod, byte key)
        {
            Win32.PostMessage(_hScrcpy, WM_KEYDOWN, mod, KeyLParam(mod, true, false));
            Thread.Sleep(5);
            Win32.PostMessage(_hScrcpy, WM_KEYDOWN, key, KeyLParam(key, true, altHeld: true));
            Thread.Sleep(5);
            Win32.PostMessage(_hScrcpy, WM_KEYUP, key, KeyLParam(key, false, altHeld: true));
            Thread.Sleep(5);
            Win32.PostMessage(_hScrcpy, WM_KEYUP, mod, KeyLParam(mod, false, false));
        }

        /// <summary>
        /// 直接 adb shell input keyevent 绕过 scrcpy 键盘处理。
        /// 适用于 PostMessage 投递给 scrcpy 窗口不生效的功能键（方向键/电源/屏幕）。
        /// 在后台线程执行，不阻塞 UI。
        /// keycode 参考：https://developer.android.com/reference/android/view/KeyEvent
        /// 常见：24=VOLUME_UP, 25=VOLUME_DOWN, 26=POWER, 223=SLEEP, 224=WAKEUP
        /// </summary>
        private void AdbKeyevent(string keycode)
        {
            string adbExe = Path.Combine(_scrcpyDir, "adb.exe");
            if (!File.Exists(adbExe)) return;

            var thread = new Thread(() =>
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = adbExe,
                        Arguments = $"shell input keyevent {keycode}",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WorkingDirectory = _scrcpyDir
                    };
                    using (var p = Process.Start(psi))
                    {
                        p.WaitForExit(3000); // 最多等 3s，避免 adb 卡死前
                    }
                }
                catch { /* adb 失败静默忽略（可能是 adb 还没启动完全） */ }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        // ===== 剪贴板图片 → 手机 =====

        /// <summary>
        /// 从电脑剪贴板取图片 → 存临时 PNG → adb push 到 /sdcard/Pictures/scrcpy_clip_时间戳.png
        /// scrcpy 本身不支持图片剪贴板传输，直接用 adb push 最简单
        /// </summary>
        private void ClipboardImageToPhone()
        {
            // 1) 先在 UI 线程（STA + 消息循环）读剪贴板
            string tmpPng = null;

            Image img = null;
            try
            {
                img = Clipboard.GetImage();
            }
            catch (Exception ex)
            {
                AntdUI.Modal.open(this, "错误", "读取剪贴板失败：" + ex.Message, AntdUI.TType.Error);
                return;
            }

            if (img == null)
            {
                // 再试一遍——某些情况下剪贴板格式不是标准 bitmap，需要遍历 DataFormats
                try
                {
                    var data = Clipboard.GetDataObject();
                    if (data != null && data.GetDataPresent(DataFormats.Bitmap))
                        img = (Image)data.GetData(DataFormats.Bitmap);
                    else if (data != null && data.GetDataPresent(DataFormats.Dib))
                    {
                        // Device Independent Bitmap 也能转
                        var dib = (byte[])data.GetData(DataFormats.Dib);
                        using (var ms = new MemoryStream(dib))
                            img = Image.FromStream(ms);
                    }
                }
                catch { }
            }

            if (img == null)
            {
                AntdUI.Modal.open(this, "提示", "剪贴板里没有图片（可能是 PNG/HTML 格式，Windows 剪贴板 API 读不到）", AntdUI.TType.Info);
                return;
            }

            string adbExe = Path.Combine(_scrcpyDir, "adb.exe");
            if (!File.Exists(adbExe))
            {
                AntdUI.Modal.open(this, "错误", "找不到 adb.exe：" + adbExe, AntdUI.TType.Error);
                return;
            }

            // 2) 保存 PNG 在 UI 线程（Image 是 GDI+ 对象，线程绑定的）
            try
            {
                tmpPng = Path.Combine(Path.GetTempPath(),
                    "scrcpy_clip_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
                using (img) img.Save(tmpPng, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch (Exception ex)
            {
                AntdUI.Modal.open(this, "错误", "保存 PNG 失败：" + ex.Message, AntdUI.TType.Error);
                return;
            }

            // 3) 后台线程做 adb push（耗时，不卡 UI）
            var localPng = tmpPng;
            var remote = $"/sdcard/0_scrcpyTempPictures/{DateTime.Now:yyyyMMdd}/{DateTime.Now:HHmmssf}.png";

            var thread = new Thread(() =>
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = adbExe,
                        Arguments = $"push \"{localPng}\" \"{remote}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardError = true,
                        WorkingDirectory = _scrcpyDir
                    };
                    using (var p = Process.Start(psi))
                    {
                        string err = p.StandardError.ReadToEnd();
                        p.WaitForExit();
                        if (p.ExitCode != 0)
                        {
                            this.BeginInvoke(new Action(() =>
                                AntdUI.Modal.open(this, "错误", "adb push 失败：\n" + err, AntdUI.TType.Error)));
                            return;
                        }
                    }

                    this.BeginInvoke(new Action(() =>
                        AntdUI.Modal.open(this, "成功", "已推送到：\n" + remote, AntdUI.TType.Success)));
                }
                catch (Exception ex)
                {
                    this.BeginInvoke(new Action(() =>
                        AntdUI.Modal.open(this, "错误", "出错：" + ex.Message, AntdUI.TType.Error)));
                }
                finally
                {
                    try { File.Delete(localPng); } catch { }
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private void btn_mode_Click(object sender, EventArgs e)
        {
            menu3.Width = menu3.Width == 0 ? 60 : 0;
            btn_mode.Toggle = menu3.Width == 0;
        }
    }

    /// <summary>user32.dll / user32 封装</summary>
    internal static class Win32
    {
        // ===== 窗口关系 =====

        [DllImport("user32.dll")] public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        // ===== 键盘消息发送 =====

        /// <summary>异步投递消息，不阻塞调用线程</summary>
        [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        // byte wParam 版本的 PostMessage，方便直接传虚拟键码
        public static bool PostMessage(IntPtr hWnd, int msg, byte wParam, IntPtr lParam)
            => PostMessage(hWnd, msg, new IntPtr(wParam), lParam);


        // ===== 虚拟键码 ← 扫描码 转换 =====

        /// <summary>把虚拟键码转成硬件扫描码（uMapType=0 = MAPVK_VK_TO_VSC）</summary>
        [DllImport("user32.dll")] public static extern uint MapVirtualKey(byte uCode, uint uMapType);

        // ===== 窗口显示/尺寸 =====

        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr hWnd, int x, int y, int w, int h, bool repaint);

        // ===== 窗口尺寸读取 & 存活检测 =====
        /// <summary>判断 HWND 是否是现存的有效窗口（进程已退/窗口被销毁 → false）</summary>
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);

        // ===== 窗口样式 =====

        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);


        public const int GWL_STYLE = -16;
        public const int GWL_EXSTYLE = -20;

        public const int WS_CAPTION = 0x00C00000;
        public const int WS_THICKFRAME = 0x00040000;
        public const int WS_SYSMENU = 0x00080000;
        public const int WS_MINIMIZEBOX = 0x00020000;
        public const int WS_MAXIMIZEBOX = 0x00010000;
        public const int WS_CLIPCHILDREN = 0x02000000;
        public const int WS_CLIPSIBLINGS = 0x04000000;

        public const int WS_EX_APPWINDOW = 0x00040000;
        public const int WS_EX_WINDOWEDGE = 0x00000100;
        public const int WS_EX_CLIENTEDGE = 0x00000200;
        public const int WS_EX_TOOLWINDOW = 0x00000080;

        public const int SW_HIDE = 0;
        public const int SW_SHOW = 5;
    }
}
