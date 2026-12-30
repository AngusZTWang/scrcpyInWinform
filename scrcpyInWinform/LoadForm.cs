using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace scrcpyInWinform
{
    public partial class LoadForm : AntdUI.Window
    {
        private readonly string _exeDir = AppDomain.CurrentDomain.BaseDirectory;
        private readonly string _scrcpyExe;

        public LoadForm()
        {
            InitializeComponent();

            string localScrcpy = Path.Combine(_exeDir, "scrcpy-win64-v5.0.1", "scrcpy.exe");
            _scrcpyExe = File.Exists(localScrcpy)
                ? localScrcpy
                : @"D:\APP\scrcpy-win64-v5.0.1\scrcpy.exe";

            // Load 时自动读 config.json 填到输入框
            LoadConfig();
        }

        private void LoadConfig()
        {
            string cfgPath = Path.Combine(_exeDir, "config.json");
            if (!File.Exists(cfgPath)) return;

            var cfg = JsonConfig.Load(cfgPath);
            if (!string.IsNullOrEmpty(cfg.Ip))
                input_IP.Text = cfg.Ip;
            if (!string.IsNullOrEmpty(cfg.Port))
                input1.Text = cfg.Port;
            if (cfg.Args != null && cfg.Args.Length > 0)
                input_args.Text = string.Join("\r\n", cfg.Args);
        }

        private void SaveConfig(string ip, string port, string[] args)
        {
            try
            {
                string cfgPath = Path.Combine(_exeDir, "config.json");
                var sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine($"  \"ip\": \"{ip.Replace("\"", "\\\"")}\",");
                sb.AppendLine($"  \"port\": \"{port.Replace("\"", "\\\"")}\",");
                sb.AppendLine("  \"args\": [");
                if (args != null && args.Length > 0)
                {
                    for (int i = 0; i < args.Length; i++)
                    {
                        string esc = args[i].Replace("\"", "\\\"");
                        sb.Append("    \"").Append(esc).Append("\"");
                        if (i < args.Length - 1) sb.Append(",");
                        sb.AppendLine();
                    }
                }
                sb.AppendLine("  ]");
                sb.AppendLine("}");
                File.WriteAllText(cfgPath, sb.ToString());
            }
            catch { /* 保存失败不阻塞启动 */ }
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            // 退出软件
            Application.Exit();
        }

        private void button_start_Click(object sender, EventArgs e)
        {
            if (!File.Exists(_scrcpyExe))
            {
                AntdUI.Modal.open(this, "错误", "找不到 scrcpy.exe：" + _scrcpyExe, AntdUI.TType.Error);
                return;
            }

            // 从输入框取配置
            string ip = input_IP.Text.Trim();
            string port = input1.Text.Trim();
            string tcpipTarget = string.IsNullOrEmpty(ip)
                ? null
                : (string.IsNullOrEmpty(port) ? ip : ip + ":" + port);

            // args 输入框按行拆分
            var extraArgs = input_args.Text
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim())
                .Where(a => !string.IsNullOrEmpty(a))
                .ToArray();

            // ★保存到 config.json，下次打开自动回填
            SaveConfig(ip, port, extraArgs);

            // 构造命令行
            var sb = new StringBuilder();
            sb.Append("/c \"\"").Append(_scrcpyExe).Append("\"");
            sb.Append($" --no-audio --keep-active --turn-screen-off " +
                $"--push-target=/sdcard/0_scrcpyTempPictures/{DateTime.Now:yyyyMMdd}/");
            if (tcpipTarget != null)
                sb.Append(" --tcpip=").Append(tcpipTarget);

            foreach (var a in extraArgs)
                sb.Append(" \"").Append(a.Replace("\"", "\"\"")).Append("\"");
            sb.Append("\"");

            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = sb.ToString(),
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                WorkingDirectory = Path.GetDirectoryName(_scrcpyExe)
            };

            Process cmd;
            try
            {
                cmd = Process.Start(psi);
            }
            catch (Exception ex)
            {
                AntdUI.Modal.open(this, "错误", "启动失败：" + ex.Message, AntdUI.TType.Error);
                return;
            }

            // 后台线程等窗口
            bool wireless = tcpipTarget != null;
            var timeout = wireless ? TimeSpan.FromSeconds(5) : TimeSpan.FromSeconds(3);

            // 禁用按钮防重复点
            button_start.Enabled = false;
            button_start.Text = "连接中...";

            var thread = new Thread(() =>
            {
                IntPtr hwnd = WaitForScrcpyWindow(timeout);

                if (hwnd == IntPtr.Zero)
                {
                    // 超时 → 清理 + 提示
                    try { foreach (var p in Process.GetProcessesByName("scrcpy")) p.Kill(); } catch { }
                    if (!cmd.HasExited) { try { cmd.Kill(); } catch { } }

                    this.BeginInvoke(new Action(() =>
                    {
                        button_start.Enabled = true;
                        button_start.Text = "启动";
                        AntdUI.Modal.open(this, "错误", "scrcpy 窗口未出现（已超时）" +
                            (wireless ? $"\n\n{tcpipTarget}\n提示：无线连接请确认设备已开启 TCP/IP 调试" : ""),
                            AntdUI.TType.Error);
                    }));
                    return;
                }

                // 拿到 hwnd，读真实画面尺寸
                Win32.RECT cr;
                Win32.GetClientRect(hwnd, out cr);
                int videoW = cr.Right - cr.Left;
                int videoH = cr.Bottom - cr.Top;

                this.BeginInvoke(new Action(() =>
                {
                    // 关掉 LoadForm，打开 MainForm
                    this.Hide();
                    var main = new MainForm(hwnd, cmd, videoW, videoH, Path.GetDirectoryName(_scrcpyExe));
                    // 不能用 ShowDialog：模态窗体 Hide() 会直接结束 ShowDialog 返回，紧接着 LoadForm.Close() 就退出整个程序
                    main.FormClosed += (s, args) => this.Close();
                    main.Show();
                }));
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private static IntPtr WaitForScrcpyWindow(TimeSpan timeout)
        {
            DateTime deadline = DateTime.Now + timeout;
            while (DateTime.Now < deadline)
            {
                try
                {
                    foreach (var p in Process.GetProcessesByName("scrcpy"))
                    {
                        if (p.MainWindowHandle != IntPtr.Zero) return p.MainWindowHandle;
                    }
                }
                catch { }
                Thread.Sleep(5);
            }
            return IntPtr.Zero;
        }

        // ===== Win32 最小封装（LoadForm 自己用，MainForm 里也有同名类） =====
        internal static class Win32
        {
            [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
            [StructLayout(LayoutKind.Sequential)]
            public struct RECT { public int Left, Top, Right, Bottom; }
        }

        private void tableLayoutPanel1_MouseDown(object sender, MouseEventArgs e)
        {
            DraggableMouseDown();
        }
    }
    // 极简 config.json 解析器，只读我们需要的 key：ip, port, args[]
    internal class JsonConfig
    {
        public string Ip { get; set; }
        public string Port { get; set; }
        public string[] Args { get; set; }

        public static JsonConfig Load(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                var cfg = new JsonConfig();

                // "ip": "10.10.10.237"
                MatchString(json, "\"ip\"", v => cfg.Ip = v);
                MatchString(json, "\"port\"", v => cfg.Port = v);

                // "args": ["--max-size=1024", "--turn-screen-off"]
                int argsIdx = json.IndexOf("\"args\"", StringComparison.OrdinalIgnoreCase);
                if (argsIdx >= 0)
                {
                    int bracket = json.IndexOf('[', argsIdx);
                    int end = json.IndexOf(']', bracket);
                    if (bracket >= 0 && end > bracket)
                    {
                        var list = new List<string>();
                        int i = bracket + 1;
                        while (i < end)
                        {
                            int q1 = json.IndexOf('"', i);
                            if (q1 < 0 || q1 > end) break;
                            int q2 = json.IndexOf('"', q1 + 1);
                            while (q2 > 0 && json[q2 - 1] == '\\')
                                q2 = json.IndexOf('"', q2 + 1);
                            if (q2 < 0 || q2 > end) break;
                            list.Add(json.Substring(q1 + 1, q2 - q1 - 1).Replace("\\\"", "\""));
                            i = q2 + 1;
                        }
                        cfg.Args = list.ToArray();
                    }
                }

                return cfg;
            }
            catch
            {
                return new JsonConfig(); // 坏配置就忽略，回到默认
            }
        }

        private static void MatchString(string json, string key, Action<string> assign)
        {
            int idx = json.IndexOf(key, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return;
            int colon = json.IndexOf(':', idx + key.Length);
            int q1 = json.IndexOf('"', colon);
            int q2 = json.IndexOf('"', q1 + 1);
            while (q2 > 0 && json[q2 - 1] == '\\')
                q2 = json.IndexOf('"', q2 + 1);
            if (q1 < 0 || q2 < 0) return;
            assign(json.Substring(q1 + 1, q2 - q1 - 1).Replace("\\\"", "\""));
        }
    }
}
