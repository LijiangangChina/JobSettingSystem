namespace JobSettingSystem.ChildForm
{
    partial class ChildFormSettingsSvnToLenovo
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_center = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnExportTemplate = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDisable = new System.Windows.Forms.Button();
            this.btnSync = new System.Windows.Forms.Button();
            this.btnEnable = new System.Windows.Forms.Button();
            this.panel_bottom = new System.Windows.Forms.Panel();
            this.gcSettingSvnToLenovo = new DevExpress.XtraGrid.GridControl();
            this.gvSettingSvnToLenovo = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.clFId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clShortCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clFSvnUrl = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clFLenovoUrl = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clFStatusDisplay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clFLenovoLastUpdateTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clFStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.clLastTimeDisplay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.panel1.SuspendLayout();
            this.panel_center.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel_bottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcSettingSvnToLenovo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSettingSvnToLenovo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(137)))), ((int)(((byte)(152)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.Color.Gainsboro;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1060, 44);
            this.panel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.LightGray;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(372, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "位置：配置管理 > SVN同步至Lenovo云盘";
            // 
            // panel_center
            // 
            this.panel_center.Controls.Add(this.flowLayoutPanel1);
            this.panel_center.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_center.Location = new System.Drawing.Point(0, 44);
            this.panel_center.Name = "panel_center";
            this.panel_center.Size = new System.Drawing.Size(1060, 127);
            this.panel_center.TabIndex = 53;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.groupBox2);
            this.flowLayoutPanel1.Controls.Add(this.groupBox1);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1060, 125);
            this.flowLayoutPanel1.TabIndex = 35;
            // 
            // groupBox2
            // 
            this.groupBox2.AutoSize = true;
            this.groupBox2.Controls.Add(this.btnExport);
            this.groupBox2.Controls.Add(this.btnQuery);
            this.groupBox2.Controls.Add(this.btnImport);
            this.groupBox2.Controls.Add(this.btnExportTemplate);
            this.groupBox2.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(465, 116);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "功能";
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(149)))), ((int)(((byte)(255)))));
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(105, 42);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(114, 42);
            this.btnExport.TabIndex = 33;
            this.btnExport.Text = "导出数据";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnQuery
            // 
            this.btnQuery.BackColor = System.Drawing.Color.Maroon;
            this.btnQuery.FlatAppearance.BorderSize = 0;
            this.btnQuery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuery.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnQuery.ForeColor = System.Drawing.Color.White;
            this.btnQuery.Location = new System.Drawing.Point(14, 42);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(85, 42);
            this.btnQuery.TabIndex = 31;
            this.btnQuery.Text = "查 询";
            this.btnQuery.UseVisualStyleBackColor = false;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // btnImport
            // 
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(223)))), ((int)(((byte)(163)))));
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(345, 42);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(114, 42);
            this.btnImport.TabIndex = 32;
            this.btnImport.Text = "导入数据";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // btnExportTemplate
            // 
            this.btnExportTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(149)))), ((int)(((byte)(255)))));
            this.btnExportTemplate.FlatAppearance.BorderSize = 0;
            this.btnExportTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportTemplate.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExportTemplate.ForeColor = System.Drawing.Color.White;
            this.btnExportTemplate.Location = new System.Drawing.Point(225, 42);
            this.btnExportTemplate.Name = "btnExportTemplate";
            this.btnExportTemplate.Size = new System.Drawing.Size(114, 42);
            this.btnExportTemplate.TabIndex = 31;
            this.btnExportTemplate.Text = "导出模板";
            this.btnExportTemplate.UseVisualStyleBackColor = false;
            this.btnExportTemplate.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnDisable);
            this.groupBox1.Controls.Add(this.btnSync);
            this.groupBox1.Controls.Add(this.btnEnable);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox1.Location = new System.Drawing.Point(474, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(374, 116);
            this.groupBox1.TabIndex = 33;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "数据操作";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(190, 42);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(86, 42);
            this.btnDelete.TabIndex = 35;
            this.btnDelete.Text = "删 除";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnDisable
            // 
            this.btnDisable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDisable.FlatAppearance.BorderSize = 0;
            this.btnDisable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisable.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDisable.ForeColor = System.Drawing.Color.White;
            this.btnDisable.Location = new System.Drawing.Point(98, 42);
            this.btnDisable.Name = "btnDisable";
            this.btnDisable.Size = new System.Drawing.Size(86, 42);
            this.btnDisable.TabIndex = 34;
            this.btnDisable.Text = "禁 用";
            this.btnDisable.UseVisualStyleBackColor = false;
            this.btnDisable.Click += new System.EventHandler(this.btnDisable_Click);
            // 
            // btnSync
            // 
            this.btnSync.BackColor = System.Drawing.Color.Blue;
            this.btnSync.FlatAppearance.BorderSize = 0;
            this.btnSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSync.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSync.ForeColor = System.Drawing.Color.White;
            this.btnSync.Location = new System.Drawing.Point(282, 42);
            this.btnSync.Name = "btnSync";
            this.btnSync.Size = new System.Drawing.Size(86, 42);
            this.btnSync.TabIndex = 36;
            this.btnSync.Text = "同 步";
            this.btnSync.UseVisualStyleBackColor = false;
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);
            // 
            // btnEnable
            // 
            this.btnEnable.BackColor = System.Drawing.Color.Green;
            this.btnEnable.FlatAppearance.BorderSize = 0;
            this.btnEnable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnable.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEnable.ForeColor = System.Drawing.Color.White;
            this.btnEnable.Location = new System.Drawing.Point(6, 42);
            this.btnEnable.Name = "btnEnable";
            this.btnEnable.Size = new System.Drawing.Size(86, 42);
            this.btnEnable.TabIndex = 33;
            this.btnEnable.Text = "启 用";
            this.btnEnable.UseVisualStyleBackColor = false;
            this.btnEnable.Click += new System.EventHandler(this.btnEnable_Click);
            // 
            // panel_bottom
            // 
            this.panel_bottom.Controls.Add(this.gcSettingSvnToLenovo);
            this.panel_bottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_bottom.Location = new System.Drawing.Point(0, 171);
            this.panel_bottom.Name = "panel_bottom";
            this.panel_bottom.Size = new System.Drawing.Size(1060, 539);
            this.panel_bottom.TabIndex = 54;
            // 
            // gcSettingSvnToLenovo
            // 
            this.gcSettingSvnToLenovo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcSettingSvnToLenovo.Location = new System.Drawing.Point(0, 0);
            this.gcSettingSvnToLenovo.MainView = this.gvSettingSvnToLenovo;
            this.gcSettingSvnToLenovo.Name = "gcSettingSvnToLenovo";
            this.gcSettingSvnToLenovo.Size = new System.Drawing.Size(1060, 539);
            this.gcSettingSvnToLenovo.TabIndex = 1;
            this.gcSettingSvnToLenovo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSettingSvnToLenovo});
            // 
            // gvSettingSvnToLenovo
            // 
            this.gvSettingSvnToLenovo.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.clFId,
            this.clShortCode,
            this.clFSvnUrl,
            this.clFLenovoUrl,
            this.clFStatusDisplay,
            this.clFLenovoLastUpdateTime,
            this.clFStatus,
            this.clLastTimeDisplay});
            this.gvSettingSvnToLenovo.GridControl = this.gcSettingSvnToLenovo;
            this.gvSettingSvnToLenovo.Name = "gvSettingSvnToLenovo";
            this.gvSettingSvnToLenovo.OptionsView.ShowGroupPanel = false;
            // 
            // clFId
            // 
            this.clFId.Caption = "Id";
            this.clFId.FieldName = "FId";
            this.clFId.Name = "clFId";
            // 
            // clShortCode
            // 
            this.clShortCode.Caption = "短代码";
            this.clShortCode.FieldName = "FShortode";
            this.clShortCode.Name = "clShortCode";
            this.clShortCode.Width = 133;
            // 
            // clFSvnUrl
            // 
            this.clFSvnUrl.Caption = "SVN路径";
            this.clFSvnUrl.FieldName = "FSvnUrl";
            this.clFSvnUrl.Name = "clFSvnUrl";
            this.clFSvnUrl.Visible = true;
            this.clFSvnUrl.VisibleIndex = 0;
            this.clFSvnUrl.Width = 663;
            // 
            // clFLenovoUrl
            // 
            this.clFLenovoUrl.Caption = "Lenovo路径";
            this.clFLenovoUrl.FieldName = "FLenovoUrl";
            this.clFLenovoUrl.Name = "clFLenovoUrl";
            this.clFLenovoUrl.Visible = true;
            this.clFLenovoUrl.VisibleIndex = 1;
            this.clFLenovoUrl.Width = 618;
            // 
            // clFStatusDisplay
            // 
            this.clFStatusDisplay.Caption = "状态";
            this.clFStatusDisplay.FieldName = "FStatusDisplay";
            this.clFStatusDisplay.Name = "clFStatusDisplay";
            this.clFStatusDisplay.Visible = true;
            this.clFStatusDisplay.VisibleIndex = 2;
            this.clFStatusDisplay.Width = 37;
            // 
            // clFLenovoLastUpdateTime
            // 
            this.clFLenovoLastUpdateTime.Caption = "上次同步时间";
            this.clFLenovoLastUpdateTime.FieldName = "FLenovoLastUpdateTime";
            this.clFLenovoLastUpdateTime.Name = "clFLenovoLastUpdateTime";
            this.clFLenovoLastUpdateTime.Width = 156;
            // 
            // clFStatus
            // 
            this.clFStatus.Caption = "状态";
            this.clFStatus.FieldName = "FStatus";
            this.clFStatus.Name = "clFStatus";
            // 
            // clLastTimeDisplay
            // 
            this.clLastTimeDisplay.Caption = "上次同步时间";
            this.clLastTimeDisplay.FieldName = "FLenovoLastUpdateTimeDisplay";
            this.clLastTimeDisplay.Name = "clLastTimeDisplay";
            this.clLastTimeDisplay.Visible = true;
            this.clLastTimeDisplay.VisibleIndex = 3;
            this.clLastTimeDisplay.Width = 235;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // ChildFormSettingsSvnToLenovo
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1060, 710);
            this.Controls.Add(this.panel_bottom);
            this.Controls.Add(this.panel_center);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ChildFormSettingsSvnToLenovo";
            this.Text = "childForm_Settings_SvnToLenovo";
            this.Load += new System.EventHandler(this.ChildFormSettingsSvnToLenovo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel_center.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.panel_bottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcSettingSvnToLenovo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSettingSvnToLenovo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_center;
        private System.Windows.Forms.Panel panel_bottom;
        private DevExpress.XtraGrid.GridControl gcSettingSvnToLenovo;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSettingSvnToLenovo;
        private DevExpress.XtraGrid.Columns.GridColumn clFId;
        private DevExpress.XtraGrid.Columns.GridColumn clShortCode;
        private DevExpress.XtraGrid.Columns.GridColumn clFSvnUrl;
        private DevExpress.XtraGrid.Columns.GridColumn clFLenovoUrl;
        private DevExpress.XtraGrid.Columns.GridColumn clFStatusDisplay;
        private DevExpress.XtraGrid.Columns.GridColumn clFLenovoLastUpdateTime;
        private DevExpress.XtraGrid.Columns.GridColumn clFStatus;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnExportTemplate;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnEnable;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDisable;
        private System.Windows.Forms.Button btnSync;
        private DevExpress.XtraGrid.Columns.GridColumn clLastTimeDisplay;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}