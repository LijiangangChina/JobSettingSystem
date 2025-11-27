namespace JobSettingSystem
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.panel_top = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btn_min = new System.Windows.Forms.Button();
            this.btn_max = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.panel_bigMenu = new System.Windows.Forms.Panel();
            this.panel_empSubMenu = new System.Windows.Forms.Panel();
            this.sbtn_svnToLenovo = new System.Windows.Forms.Button();
            this.btn_JobSettings = new System.Windows.Forms.Button();
            this.btn_home = new System.Windows.Forms.Button();
            this.panel_logo = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel_bottom = new System.Windows.Forms.Panel();
            this.label_time = new System.Windows.Forms.Label();
            this.label_userRole = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label_logOut = new System.Windows.Forms.Label();
            this.panel_childForm = new System.Windows.Forms.Panel();
            this.timer_time = new System.Windows.Forms.Timer(this.components);
            this.panel_top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel_bigMenu.SuspendLayout();
            this.panel_empSubMenu.SuspendLayout();
            this.panel_logo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel_bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_top
            // 
            this.panel_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.panel_top.Controls.Add(this.label8);
            this.panel_top.Controls.Add(this.pictureBox2);
            this.panel_top.Controls.Add(this.btn_min);
            this.panel_top.Controls.Add(this.btn_max);
            this.panel_top.Controls.Add(this.btn_close);
            this.panel_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_top.Location = new System.Drawing.Point(0, 0);
            this.panel_top.Margin = new System.Windows.Forms.Padding(4);
            this.panel_top.Name = "panel_top";
            this.panel_top.Size = new System.Drawing.Size(1280, 50);
            this.panel_top.TabIndex = 0;
            this.panel_top.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(150)))), ((int)(((byte)(219)))));
            this.label8.Location = new System.Drawing.Point(61, 15);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(132, 21);
            this.label8.TabIndex = 2;
            this.label8.Text = "Job配置管理系统";
            this.label8.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(19, 9);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(32, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // btn_min
            // 
            this.btn_min.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_min.FlatAppearance.BorderSize = 0;
            this.btn_min.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_min.Image = ((System.Drawing.Image)(resources.GetObject("btn_min.Image")));
            this.btn_min.Location = new System.Drawing.Point(1132, 0);
            this.btn_min.Name = "btn_min";
            this.btn_min.Size = new System.Drawing.Size(50, 50);
            this.btn_min.TabIndex = 0;
            this.btn_min.UseVisualStyleBackColor = true;
            this.btn_min.Click += new System.EventHandler(this.btn_min_Click);
            // 
            // btn_max
            // 
            this.btn_max.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_max.FlatAppearance.BorderSize = 0;
            this.btn_max.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_max.Image = ((System.Drawing.Image)(resources.GetObject("btn_max.Image")));
            this.btn_max.Location = new System.Drawing.Point(1181, 0);
            this.btn_max.Name = "btn_max";
            this.btn_max.Size = new System.Drawing.Size(50, 50);
            this.btn_max.TabIndex = 0;
            this.btn_max.UseVisualStyleBackColor = true;
            this.btn_max.Click += new System.EventHandler(this.btn_max_Click);
            // 
            // btn_close
            // 
            this.btn_close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_close.FlatAppearance.BorderSize = 0;
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Image = ((System.Drawing.Image)(resources.GetObject("btn_close.Image")));
            this.btn_close.Location = new System.Drawing.Point(1230, 0);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(50, 50);
            this.btn_close.TabIndex = 0;
            this.btn_close.UseVisualStyleBackColor = true;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            this.btn_close.MouseLeave += new System.EventHandler(this.btn_close_MouseLeave);
            this.btn_close.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btn_close_MouseMove);
            // 
            // panel_bigMenu
            // 
            this.panel_bigMenu.AutoScroll = true;
            this.panel_bigMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(59)))));
            this.panel_bigMenu.Controls.Add(this.panel_empSubMenu);
            this.panel_bigMenu.Controls.Add(this.btn_JobSettings);
            this.panel_bigMenu.Controls.Add(this.btn_home);
            this.panel_bigMenu.Controls.Add(this.panel_logo);
            this.panel_bigMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_bigMenu.Location = new System.Drawing.Point(0, 50);
            this.panel_bigMenu.Margin = new System.Windows.Forms.Padding(4);
            this.panel_bigMenu.Name = "panel_bigMenu";
            this.panel_bigMenu.Size = new System.Drawing.Size(220, 750);
            this.panel_bigMenu.TabIndex = 0;
            // 
            // panel_empSubMenu
            // 
            this.panel_empSubMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.panel_empSubMenu.Controls.Add(this.sbtn_svnToLenovo);
            this.panel_empSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_empSubMenu.Location = new System.Drawing.Point(0, 210);
            this.panel_empSubMenu.Name = "panel_empSubMenu";
            this.panel_empSubMenu.Size = new System.Drawing.Size(220, 47);
            this.panel_empSubMenu.TabIndex = 7;
            // 
            // sbtn_svnToLenovo
            // 
            this.sbtn_svnToLenovo.Dock = System.Windows.Forms.DockStyle.Top;
            this.sbtn_svnToLenovo.FlatAppearance.BorderSize = 0;
            this.sbtn_svnToLenovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sbtn_svnToLenovo.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.sbtn_svnToLenovo.ForeColor = System.Drawing.Color.LightGray;
            this.sbtn_svnToLenovo.Location = new System.Drawing.Point(0, 0);
            this.sbtn_svnToLenovo.Name = "sbtn_svnToLenovo";
            this.sbtn_svnToLenovo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.sbtn_svnToLenovo.Size = new System.Drawing.Size(220, 50);
            this.sbtn_svnToLenovo.TabIndex = 0;
            this.sbtn_svnToLenovo.Text = "SVN同步至Lenovo云盘";
            this.sbtn_svnToLenovo.UseVisualStyleBackColor = true;
            this.sbtn_svnToLenovo.Click += new System.EventHandler(this.sbtn_svnToLenovo_Click);
            // 
            // btn_JobSettings
            // 
            this.btn_JobSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_JobSettings.FlatAppearance.BorderSize = 0;
            this.btn_JobSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_JobSettings.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_JobSettings.ForeColor = System.Drawing.Color.Gainsboro;
            this.btn_JobSettings.Image = ((System.Drawing.Image)(resources.GetObject("btn_JobSettings.Image")));
            this.btn_JobSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_JobSettings.Location = new System.Drawing.Point(0, 155);
            this.btn_JobSettings.Name = "btn_JobSettings";
            this.btn_JobSettings.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btn_JobSettings.Size = new System.Drawing.Size(220, 55);
            this.btn_JobSettings.TabIndex = 6;
            this.btn_JobSettings.Text = "配置管理";
            this.btn_JobSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_JobSettings.UseVisualStyleBackColor = true;
            this.btn_JobSettings.Click += new System.EventHandler(this.btn_JobSettings_Click);
            // 
            // btn_home
            // 
            this.btn_home.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_home.FlatAppearance.BorderSize = 0;
            this.btn_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_home.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_home.ForeColor = System.Drawing.Color.Gainsboro;
            this.btn_home.Image = ((System.Drawing.Image)(resources.GetObject("btn_home.Image")));
            this.btn_home.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_home.Location = new System.Drawing.Point(0, 100);
            this.btn_home.Name = "btn_home";
            this.btn_home.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btn_home.Size = new System.Drawing.Size(220, 55);
            this.btn_home.TabIndex = 1;
            this.btn_home.Text = "  首 页";
            this.btn_home.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_home.UseVisualStyleBackColor = true;
            this.btn_home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // panel_logo
            // 
            this.panel_logo.Controls.Add(this.label1);
            this.panel_logo.Controls.Add(this.pictureBox1);
            this.panel_logo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_logo.Location = new System.Drawing.Point(0, 0);
            this.panel_logo.Name = "panel_logo";
            this.panel_logo.Size = new System.Drawing.Size(220, 100);
            this.panel_logo.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(150)))), ((int)(((byte)(219)))));
            this.label1.Location = new System.Drawing.Point(94, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "Job Settings";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(19, 18);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 64);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel_bottom
            // 
            this.panel_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(37)))), ((int)(((byte)(70)))));
            this.panel_bottom.Controls.Add(this.label_time);
            this.panel_bottom.Controls.Add(this.label_userRole);
            this.panel_bottom.Controls.Add(this.label2);
            this.panel_bottom.Controls.Add(this.label_logOut);
            this.panel_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_bottom.Location = new System.Drawing.Point(220, 760);
            this.panel_bottom.Name = "panel_bottom";
            this.panel_bottom.Size = new System.Drawing.Size(1060, 40);
            this.panel_bottom.TabIndex = 1;
            // 
            // label_time
            // 
            this.label_time.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label_time.AutoSize = true;
            this.label_time.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_time.ForeColor = System.Drawing.Color.White;
            this.label_time.Location = new System.Drawing.Point(799, 10);
            this.label_time.Name = "label_time";
            this.label_time.Size = new System.Drawing.Size(92, 21);
            this.label_time.TabIndex = 0;
            this.label_time.Text = "HH:MM:SS";
            // 
            // label_userRole
            // 
            this.label_userRole.AutoSize = true;
            this.label_userRole.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_userRole.ForeColor = System.Drawing.Color.White;
            this.label_userRole.Location = new System.Drawing.Point(89, 10);
            this.label_userRole.Name = "label_userRole";
            this.label_userRole.Size = new System.Drawing.Size(137, 21);
            this.label_userRole.TabIndex = 0;
            this.label_userRole.Text = "root (系统管理员)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(7, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "当前用户:";
            // 
            // label_logOut
            // 
            this.label_logOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label_logOut.AutoSize = true;
            this.label_logOut.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_logOut.ForeColor = System.Drawing.Color.White;
            this.label_logOut.Location = new System.Drawing.Point(974, 9);
            this.label_logOut.Name = "label_logOut";
            this.label_logOut.Size = new System.Drawing.Size(74, 21);
            this.label_logOut.TabIndex = 0;
            this.label_logOut.Text = "退出登录";
            this.label_logOut.Click += new System.EventHandler(this.label_logOut_Click);
            this.label_logOut.MouseLeave += new System.EventHandler(this.label_logOut_MouseLeave);
            this.label_logOut.MouseMove += new System.Windows.Forms.MouseEventHandler(this.label_logOut_MouseMove);
            // 
            // panel_childForm
            // 
            this.panel_childForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(78)))), ((int)(((byte)(126)))));
            this.panel_childForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_childForm.Location = new System.Drawing.Point(220, 50);
            this.panel_childForm.Name = "panel_childForm";
            this.panel_childForm.Size = new System.Drawing.Size(1060, 710);
            this.panel_childForm.TabIndex = 0;
            // 
            // timer_time
            // 
            this.timer_time.Tick += new System.EventHandler(this.timer_time_Tick);
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.panel_childForm);
            this.Controls.Add(this.panel_bottom);
            this.Controls.Add(this.panel_bigMenu);
            this.Controls.Add(this.panel_top);
            this.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "FormMain";
            this.Text = "Form_Main";
            this.panel_top.ResumeLayout(false);
            this.panel_top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel_bigMenu.ResumeLayout(false);
            this.panel_empSubMenu.ResumeLayout(false);
            this.panel_logo.ResumeLayout(false);
            this.panel_logo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel_bottom.ResumeLayout(false);
            this.panel_bottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_top;
        private System.Windows.Forms.Panel panel_bigMenu;
        private System.Windows.Forms.Button btn_min;
        private System.Windows.Forms.Button btn_max;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_home;
        private System.Windows.Forms.Panel panel_logo;
        private System.Windows.Forms.Panel panel_empSubMenu;
        private System.Windows.Forms.Button sbtn_svnToLenovo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_bottom;
        private System.Windows.Forms.Panel panel_childForm;
        private System.Windows.Forms.Label label_logOut;
        private System.Windows.Forms.Timer timer_time;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_time;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox2;
        public System.Windows.Forms.Button btn_JobSettings;
        public System.Windows.Forms.Label label_userRole;

    }
}