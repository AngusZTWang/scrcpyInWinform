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
            AntdUI.MenuItem menuItem1 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem2 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem3 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem4 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem5 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem6 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem7 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem8 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem9 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem10 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem11 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem12 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem13 = new AntdUI.MenuItem();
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
            this.panel1.Size = new System.Drawing.Size(319, 868);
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
            // menu3
            // 
            this.menu3.Collapsed = true;
            this.menu3.Dock = System.Windows.Forms.DockStyle.Right;
            menuItem1.IconSvg = "HomeOutlined";
            menuItem1.Tag = "home";
            menuItem1.Text = "主页";
            menuItem2.IconSvg = "ArrowLeftOutlined";
            menuItem2.Tag = "back";
            menuItem2.Text = "返回";
            menuItem3.IconSvg = "AppstoreOutlined";
            menuItem3.Tag = "recent";
            menuItem3.Text = "任务栏";
            menuItem4.IconSvg = "MenuOutlined";
            menuItem4.Tag = "menu";
            menuItem4.Text = "菜单键";
            menuItem5.IconSvg = "AudioOutlined";
            menuItem5.Tag = "volume_up";
            menuItem5.Text = "音量+";
            menuItem6.IconSvg = "AudioMutedOutlined";
            menuItem6.Tag = "volume_down";
            menuItem6.Text = "音量-";
            menuItem7.IconSvg = "PoweroffOutlined";
            menuItem7.Tag = "power";
            menuItem7.Text = "电源键";
            menuItem8.IconSvg = "EyeInvisibleOutlined";
            menuItem8.Tag = "screen_off";
            menuItem8.Text = "关闭屏幕";
            menuItem9.IconSvg = "NotificationOutlined";
            menuItem9.Tag = "expand_notif";
            menuItem9.Text = "展开通知";
            menuItem10.IconSvg = "CopyOutlined";
            menuItem10.Tag = "copy";
            menuItem10.Text = "复制";
            menuItem11.IconSvg = "ScissorOutlined";
            menuItem11.Tag = "cut";
            menuItem11.Text = "剪切";
            menuItem12.IconSvg = "SnippetsOutlined";
            menuItem12.Tag = "paste";
            menuItem12.Text = "粘贴";
            menuItem13.IconSvg = "PictureOutlined";
            menuItem13.Tag = "clipboard_img_to_phone";
            menuItem13.Text = "图片→手机";
            this.menu3.Items.Add(menuItem1);
            this.menu3.Items.Add(menuItem2);
            this.menu3.Items.Add(menuItem3);
            this.menu3.Items.Add(menuItem4);
            this.menu3.Items.Add(menuItem5);
            this.menu3.Items.Add(menuItem6);
            this.menu3.Items.Add(menuItem7);
            this.menu3.Items.Add(menuItem8);
            this.menu3.Items.Add(menuItem9);
            this.menu3.Items.Add(menuItem10);
            this.menu3.Items.Add(menuItem11);
            this.menu3.Items.Add(menuItem12);
            this.menu3.Items.Add(menuItem13);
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
    }
}
