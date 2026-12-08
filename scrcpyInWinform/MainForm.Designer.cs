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
            AntdUI.MenuItem menuItem17 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem18 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem19 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem20 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem21 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem22 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem23 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem24 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem25 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem26 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem27 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem28 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem29 = new AntdUI.MenuItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.windowBar = new AntdUI.PageHeader();
            this.btn_mode = new AntdUI.Button();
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
            this.panel1.Size = new System.Drawing.Size(486, 970);
            this.panel1.TabIndex = 0;
            this.panel1.Resize += new System.EventHandler(this.panel1_Resize);
            // 
            // windowBar
            // 
            this.windowBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.windowBar.Controls.Add(this.btn_mode);
            this.windowBar.DividerMargin = 3;
            this.windowBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.windowBar.Location = new System.Drawing.Point(0, 0);
            this.windowBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.windowBar.Name = "windowBar";
            this.windowBar.ShowButton = true;
            this.windowBar.Size = new System.Drawing.Size(546, 46);
            this.windowBar.SubText = "";
            this.windowBar.TabIndex = 1;
            this.windowBar.Text = " ";
            // 
            // btn_mode
            // 
            this.btn_mode.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_mode.Ghost = true;
            this.btn_mode.IconSvg = "PushpinFilled";
            this.btn_mode.Location = new System.Drawing.Point(320, 0);
            this.btn_mode.Name = "btn_mode";
            this.btn_mode.Radius = 0;
            this.btn_mode.Size = new System.Drawing.Size(46, 46);
            this.btn_mode.TabIndex = 7;
            this.btn_mode.ToggleIconSvg = "MoonOutlined";
            this.btn_mode.WaveSize = 0;
            this.btn_mode.Click += new System.EventHandler(this.btn_mode_Click);
            // 
            // menu3
            // 
            this.menu3.Collapsed = true;
            this.menu3.Dock = System.Windows.Forms.DockStyle.Right;
            menuItem17.IconSvg = "HomeOutlined";
            menuItem17.Tag = "home";
            menuItem17.Text = "主页";
            menuItem18.IconSvg = "ArrowLeftOutlined";
            menuItem18.Tag = "back";
            menuItem18.Text = "返回";
            menuItem19.IconSvg = "AppstoreOutlined";
            menuItem19.Tag = "recent";
            menuItem19.Text = "任务栏";
            menuItem20.IconSvg = "MenuOutlined";
            menuItem20.Tag = "menu";
            menuItem20.Text = "菜单键";
            menuItem21.IconSvg = "AudioOutlined";
            menuItem21.Tag = "volume_up";
            menuItem21.Text = "音量+";
            menuItem22.IconSvg = "AudioMutedOutlined";
            menuItem22.Tag = "volume_down";
            menuItem22.Text = "音量-";
            menuItem23.IconSvg = "PoweroffOutlined";
            menuItem23.Tag = "power";
            menuItem23.Text = "电源键";
            menuItem24.IconSvg = "EyeInvisibleOutlined";
            menuItem24.Tag = "screen_off";
            menuItem24.Text = "关闭屏幕";
            menuItem25.IconSvg = "NotificationOutlined";
            menuItem25.Tag = "expand_notif";
            menuItem25.Text = "展开通知";
            menuItem26.IconSvg = "CopyOutlined";
            menuItem26.Tag = "copy";
            menuItem26.Text = "复制";
            menuItem27.IconSvg = "ScissorOutlined";
            menuItem27.Tag = "cut";
            menuItem27.Text = "剪切";
            menuItem28.IconSvg = "SnippetsOutlined";
            menuItem28.Tag = "paste";
            menuItem28.Text = "粘贴";
            menuItem29.IconSvg = "PictureOutlined";
            menuItem29.Tag = "clipboard_img_to_phone";
            menuItem29.Text = "图片→手机";
            this.menu3.Items.Add(menuItem17);
            this.menu3.Items.Add(menuItem18);
            this.menu3.Items.Add(menuItem19);
            this.menu3.Items.Add(menuItem20);
            this.menu3.Items.Add(menuItem21);
            this.menu3.Items.Add(menuItem22);
            this.menu3.Items.Add(menuItem23);
            this.menu3.Items.Add(menuItem24);
            this.menu3.Items.Add(menuItem25);
            this.menu3.Items.Add(menuItem26);
            this.menu3.Items.Add(menuItem27);
            this.menu3.Items.Add(menuItem28);
            this.menu3.Items.Add(menuItem29);
            this.menu3.Location = new System.Drawing.Point(486, 46);
            this.menu3.Mode = AntdUI.TMenuMode.Vertical;
            this.menu3.Name = "menu3";
            this.menu3.ScrollBarBlock = true;
            this.menu3.Size = new System.Drawing.Size(60, 970);
            this.menu3.TabIndex = 5;
            this.menu3.SelectChanged += new AntdUI.SelectEventHandler(this.menu3_SelectChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(546, 1016);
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
    }
}
