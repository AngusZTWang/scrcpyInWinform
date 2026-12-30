namespace scrcpyInWinform
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            AntdUI.MenuItem menuItem27 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem28 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem29 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem30 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem31 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem32 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem33 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem34 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem35 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem36 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem37 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem38 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem39 = new AntdUI.MenuItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.windowBar = new AntdUI.PageHeader();
            this.btn_mode = new AntdUI.Button();
            this.switch_tray = new AntdUI.Switch();
            this.menu3 = new AntdUI.Menu();
            this.windowBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 46);
            this.panel1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(319, 868);
            this.panel1.TabIndex = 0;
            this.panel1.Resize += new System.EventHandler(this.panel1_Resize);
            // 
            // windowBar
            // 
            this.windowBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.windowBar.Controls.Add(this.btn_mode);
            this.windowBar.Controls.Add(this.switch_tray);
            this.windowBar.DividerMargin = 3;
            this.windowBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.windowBar.Location = new System.Drawing.Point(0, 0);
            this.windowBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.windowBar.Name = "windowBar";
            this.windowBar.ShowButton = true;
            this.windowBar.Size = new System.Drawing.Size(379, 46);
            this.windowBar.SubText = "";
            this.windowBar.TabIndex = 1;
            this.windowBar.Text = " ";
            // 
            // btn_mode
            // 
            this.btn_mode.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_mode.Ghost = true;
            this.btn_mode.IconSvg = "PushpinFilled";
            this.btn_mode.Location = new System.Drawing.Point(153, 0);
            this.btn_mode.Name = "btn_mode";
            this.btn_mode.Radius = 0;
            this.btn_mode.Size = new System.Drawing.Size(46, 46);
            this.btn_mode.TabIndex = 7;
            this.btn_mode.ToggleIconSvg = "VerticalLeftOutlined";
            this.btn_mode.WaveSize = 0;
            this.btn_mode.Click += new System.EventHandler(this.btn_mode_Click);
            // 
            // switch_tray
            // 
            this.switch_tray.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.switch_tray.Location = new System.Drawing.Point(97, 9);
            this.switch_tray.Name = "switch_tray";
            this.switch_tray.Size = new System.Drawing.Size(50, 28);
            this.switch_tray.TabIndex = 8;
            this.switch_tray.WaveSize = 0;
            // 
            // menu3
            // 
            this.menu3.Collapsed = true;
            this.menu3.Dock = System.Windows.Forms.DockStyle.Right;
            menuItem27.IconSvg = "HomeOutlined";
            menuItem27.Tag = "home";
            menuItem27.Text = "主页";
            menuItem28.IconSvg = "AppstoreOutlined";
            menuItem28.Tag = "recent";
            menuItem28.Text = "任务栏";
            menuItem29.IconSvg = "NotificationOutlined";
            menuItem29.Tag = "expand_notif";
            menuItem29.Text = "展开通知";
            menuItem30.IconSvg = "MenuOutlined";
            menuItem30.Tag = "menu";
            menuItem30.Text = "菜单键";
            menuItem31.IconSvg = "ArrowLeftOutlined";
            menuItem31.Tag = "back";
            menuItem31.Text = "返回";
            menuItem32.IconSvg = "AudioOutlined";
            menuItem32.Tag = "volume_up";
            menuItem32.Text = "音量+";
            menuItem33.IconSvg = "AudioMutedOutlined";
            menuItem33.Tag = "volume_down";
            menuItem33.Text = "音量-";
            menuItem34.IconSvg = "PoweroffOutlined";
            menuItem34.Tag = "power";
            menuItem34.Text = "电源键";
            menuItem35.IconSvg = "EyeInvisibleOutlined";
            menuItem35.Tag = "screen_off";
            menuItem35.Text = "关闭屏幕";
            menuItem36.IconSvg = "CopyOutlined";
            menuItem36.Tag = "copy";
            menuItem36.Text = "复制";
            menuItem37.IconSvg = "ScissorOutlined";
            menuItem37.Tag = "cut";
            menuItem37.Text = "剪切";
            menuItem38.IconSvg = "SnippetsOutlined";
            menuItem38.Tag = "paste";
            menuItem38.Text = "粘贴";
            menuItem39.IconSvg = "PictureOutlined";
            menuItem39.Tag = "clipboard_img_to_phone";
            menuItem39.Text = "图片→手机";
            this.menu3.Items.Add(menuItem27);
            this.menu3.Items.Add(menuItem28);
            this.menu3.Items.Add(menuItem29);
            this.menu3.Items.Add(menuItem30);
            this.menu3.Items.Add(menuItem31);
            this.menu3.Items.Add(menuItem32);
            this.menu3.Items.Add(menuItem33);
            this.menu3.Items.Add(menuItem34);
            this.menu3.Items.Add(menuItem35);
            this.menu3.Items.Add(menuItem36);
            this.menu3.Items.Add(menuItem37);
            this.menu3.Items.Add(menuItem38);
            this.menu3.Items.Add(menuItem39);
            this.menu3.Location = new System.Drawing.Point(319, 46);
            this.menu3.Mode = AntdUI.TMenuMode.Vertical;
            this.menu3.Name = "menu3";
            this.menu3.ScrollBarBlock = true;
            this.menu3.Size = new System.Drawing.Size(60, 868);
            this.menu3.TabIndex = 5;
            this.menu3.SelectChanged += new AntdUI.SelectEventHandler(this.menu3_SelectChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 914);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menu3);
            this.Controls.Add(this.windowBar);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "scrcpy embedded";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.windowBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panel1;
        private AntdUI.PageHeader windowBar;
        private AntdUI.Menu menu3;
        private AntdUI.Button btn_mode;
        private AntdUI.Switch switch_tray;
    }
}
