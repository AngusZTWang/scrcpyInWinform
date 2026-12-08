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
            AntdUI.MenuItem menuItem30 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem31 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem32 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem33 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem34 = new AntdUI.MenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.windowBar = new AntdUI.PageHeader();
            this.menu3 = new AntdUI.Menu();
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
            // menu3
            // 
            this.menu3.Collapsed = true;
            this.menu3.Dock = System.Windows.Forms.DockStyle.Right;
            menuItem19.IconSvg = "HomeOutlined";
            menuItem19.Tag = "home";
            menuItem19.Text = "主页";
            menuItem20.IconSvg = "ArrowLeftOutlined";
            menuItem20.Tag = "back";
            menuItem20.Text = "返回";
            menuItem21.IconSvg = "AppstoreOutlined";
            menuItem21.Tag = "recent";
            menuItem21.Text = "任务栏";
            menuItem22.IconSvg = "MenuOutlined";
            menuItem22.Tag = "menu";
            menuItem22.Text = "菜单键";
            menuItem23.IconSvg = "AudioOutlined";
            menuItem23.Tag = "volume_up";
            menuItem23.Text = "音量+";
            menuItem24.IconSvg = "AudioMutedOutlined";
            menuItem24.Tag = "volume_down";
            menuItem24.Text = "音量-";
            menuItem25.IconSvg = "PoweroffOutlined";
            menuItem25.Tag = "power";
            menuItem25.Text = "电源键";
            menuItem26.IconSvg = "EyeInvisibleOutlined";
            menuItem26.Tag = "screen_off";
            menuItem26.Text = "关闭屏幕";
            menuItem27.IconSvg = "EyeOutlined";
            menuItem27.Tag = "screen_on";
            menuItem27.Text = "打开屏幕";
            menuItem28.IconSvg = "NotificationOutlined";
            menuItem28.Tag = "expand_notif";
            menuItem28.Text = "展开通知";
            menuItem29.IconSvg = "ClockCircleOutlined";
            menuItem29.Tag = "collapse_notif";
            menuItem29.Text = "收起通知";
            menuItem30.IconSvg = "CopyOutlined";
            menuItem30.Tag = "copy";
            menuItem30.Text = "复制";
            menuItem31.IconSvg = "ScissorOutlined";
            menuItem31.Tag = "cut";
            menuItem31.Text = "剪切";
            menuItem32.IconSvg = "SnippetsOutlined";
            menuItem32.Tag = "paste";
            menuItem32.Text = "粘贴";
            menuItem33.IconSvg = "FontSizeOutlined";
            menuItem33.Tag = "paste_text";
            menuItem33.Text = "粘贴输入";
            menuItem34.IconSvg = "PictureOutlined";
            menuItem34.Tag = "clipboard_img_to_phone";
            menuItem34.Text = "图片→手机";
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
            this.menu3.Items.Add(menuItem30);
            this.menu3.Items.Add(menuItem31);
            this.menu3.Items.Add(menuItem32);
            this.menu3.Items.Add(menuItem33);
            this.menu3.Items.Add(menuItem34);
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
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "scrcpy embedded";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panel1;
        private AntdUI.PageHeader windowBar;
        private AntdUI.Menu menu3;
    }
}
