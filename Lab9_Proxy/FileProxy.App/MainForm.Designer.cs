namespace FileProxy.App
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpMode = new System.Windows.Forms.GroupBox();
            this.rbProxy = new System.Windows.Forms.RadioButton();
            this.rbDirect = new System.Windows.Forms.RadioButton();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.grpFiles = new System.Windows.Forms.GroupBox();
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblRealCreated = new System.Windows.Forms.Label();
            this.lblDiskReads = new System.Windows.Forms.Label();
            this.lblCacheHits = new System.Windows.Forms.Label();
            this.lblDenied = new System.Windows.Forms.Label();
            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.grpMode.SuspendLayout();
            this.grpFiles.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.grpEditor.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();
            //
            // grpMode
            //
            this.grpMode.Controls.Add(this.rbProxy);
            this.grpMode.Controls.Add(this.rbDirect);
            this.grpMode.Controls.Add(this.lblRole);
            this.grpMode.Controls.Add(this.cmbRole);
            this.grpMode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpMode.Location = new System.Drawing.Point(15, 15);
            this.grpMode.Size = new System.Drawing.Size(300, 150);
            this.grpMode.TabIndex = 0;
            this.grpMode.TabStop = false;
            this.grpMode.Text = "Режим роботи";
            this.grpMode.Name = "grpMode";
            //
            // rbProxy
            //
            this.rbProxy.AutoSize = true;
            this.rbProxy.Checked = true;
            this.rbProxy.Location = new System.Drawing.Point(15, 28);
            this.rbProxy.TabIndex = 0;
            this.rbProxy.TabStop = true;
            this.rbProxy.Text = "Через замісник (FileStorageProxy)";
            this.rbProxy.Name = "rbProxy";
            //
            // rbDirect
            //
            this.rbDirect.AutoSize = true;
            this.rbDirect.Location = new System.Drawing.Point(15, 55);
            this.rbDirect.TabIndex = 1;
            this.rbDirect.Text = "Напряму (FileStorage)";
            this.rbDirect.Name = "rbDirect";
            this.rbDirect.CheckedChanged += new System.EventHandler(this.rbMode_CheckedChanged);
            //
            // lblRole
            //
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(15, 92);
            this.lblRole.Text = "Роль користувача:";
            this.lblRole.Name = "lblRole";
            //
            // cmbRole
            //
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Location = new System.Drawing.Point(15, 113);
            this.cmbRole.Size = new System.Drawing.Size(270, 25);
            this.cmbRole.TabIndex = 2;
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            //
            // grpFiles
            //
            this.grpFiles.Controls.Add(this.lstFiles);
            this.grpFiles.Controls.Add(this.btnRefresh);
            this.grpFiles.Controls.Add(this.btnDelete);
            this.grpFiles.Controls.Add(this.btnOpenFolder);
            this.grpFiles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpFiles.Location = new System.Drawing.Point(15, 175);
            this.grpFiles.Size = new System.Drawing.Size(300, 320);
            this.grpFiles.TabIndex = 1;
            this.grpFiles.TabStop = false;
            this.grpFiles.Text = "Файли";
            this.grpFiles.Name = "grpFiles";
            //
            // lstFiles
            //
            this.lstFiles.IntegralHeight = false;
            this.lstFiles.Location = new System.Drawing.Point(15, 28);
            this.lstFiles.Size = new System.Drawing.Size(270, 205);
            this.lstFiles.TabIndex = 0;
            this.lstFiles.Name = "lstFiles";
            this.lstFiles.SelectedIndexChanged += new System.EventHandler(this.lstFiles_SelectedIndexChanged);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(15, 240);
            this.btnRefresh.Size = new System.Drawing.Size(130, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Оновити список";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(155, 240);
            this.btnDelete.Size = new System.Drawing.Size(130, 32);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.Location = new System.Drawing.Point(15, 278);
            this.btnOpenFolder.Size = new System.Drawing.Size(270, 32);
            this.btnOpenFolder.TabIndex = 3;
            this.btnOpenFolder.Text = "Відкрити папку у провіднику";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            //
            // grpStats
            //
            this.grpStats.Controls.Add(this.lblRealCreated);
            this.grpStats.Controls.Add(this.lblDiskReads);
            this.grpStats.Controls.Add(this.lblCacheHits);
            this.grpStats.Controls.Add(this.lblDenied);
            this.grpStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpStats.Location = new System.Drawing.Point(15, 505);
            this.grpStats.Size = new System.Drawing.Size(300, 120);
            this.grpStats.TabIndex = 2;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Статистика замісника";
            this.grpStats.Name = "grpStats";
            //
            // lblRealCreated
            //
            this.lblRealCreated.Location = new System.Drawing.Point(15, 25);
            this.lblRealCreated.Size = new System.Drawing.Size(275, 22);
            this.lblRealCreated.Text = "";
            this.lblRealCreated.Name = "lblRealCreated";
            //
            // lblDiskReads
            //
            this.lblDiskReads.Location = new System.Drawing.Point(15, 48);
            this.lblDiskReads.Size = new System.Drawing.Size(275, 22);
            this.lblDiskReads.Text = "";
            this.lblDiskReads.Name = "lblDiskReads";
            //
            // lblCacheHits
            //
            this.lblCacheHits.Location = new System.Drawing.Point(15, 71);
            this.lblCacheHits.Size = new System.Drawing.Size(275, 22);
            this.lblCacheHits.Text = "";
            this.lblCacheHits.Name = "lblCacheHits";
            //
            // lblDenied
            //
            this.lblDenied.Location = new System.Drawing.Point(15, 94);
            this.lblDenied.Size = new System.Drawing.Size(275, 22);
            this.lblDenied.Text = "";
            this.lblDenied.Name = "lblDenied";
            //
            // grpEditor
            //
            this.grpEditor.Controls.Add(this.lblName);
            this.grpEditor.Controls.Add(this.txtName);
            this.grpEditor.Controls.Add(this.btnNew);
            this.grpEditor.Controls.Add(this.txtContent);
            this.grpEditor.Controls.Add(this.btnSave);
            this.grpEditor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpEditor.Location = new System.Drawing.Point(330, 15);
            this.grpEditor.Size = new System.Drawing.Size(655, 330);
            this.grpEditor.TabIndex = 3;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "Вміст файлу";
            this.grpEditor.Name = "grpEditor";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 31);
            this.lblName.Text = "Ім'я файлу:";
            this.lblName.Name = "lblName";
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(105, 28);
            this.txtName.Size = new System.Drawing.Size(380, 25);
            this.txtName.TabIndex = 0;
            this.txtName.Name = "txtName";
            //
            // btnNew
            //
            this.btnNew.Location = new System.Drawing.Point(500, 26);
            this.btnNew.Size = new System.Drawing.Size(140, 30);
            this.btnNew.TabIndex = 1;
            this.btnNew.Text = "Новий файл";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Name = "btnNew";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // txtContent
            //
            this.txtContent.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtContent.Location = new System.Drawing.Point(15, 65);
            this.txtContent.Multiline = true;
            this.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent.Size = new System.Drawing.Size(625, 215);
            this.txtContent.TabIndex = 2;
            this.txtContent.Name = "txtContent";
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(15, 288);
            this.btnSave.Size = new System.Drawing.Size(200, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Зберегти";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // grpLog
            //
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpLog.Location = new System.Drawing.Point(330, 355);
            this.grpLog.Size = new System.Drawing.Size(655, 270);
            this.grpLog.TabIndex = 4;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Журнал операцій";
            this.grpLog.Name = "grpLog";
            //
            // lstLog
            //
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.IntegralHeight = false;
            this.lstLog.Location = new System.Drawing.Point(15, 28);
            this.lstLog.Size = new System.Drawing.Size(625, 195);
            this.lstLog.TabIndex = 0;
            this.lstLog.Name = "lstLog";
            //
            // btnClearLog
            //
            this.btnClearLog.Location = new System.Drawing.Point(15, 230);
            this.btnClearLog.Size = new System.Drawing.Size(160, 30);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Очистити журнал";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.grpMode);
            this.Controls.Add(this.grpFiles);
            this.Controls.Add(this.grpStats);
            this.Controls.Add(this.grpEditor);
            this.Controls.Add(this.grpLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Робота з файлами через замісник (патерн Proxy)";
            this.grpMode.ResumeLayout(false);
            this.grpMode.PerformLayout();
            this.grpFiles.ResumeLayout(false);
            this.grpFiles.PerformLayout();
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpMode;
        private System.Windows.Forms.RadioButton rbProxy;
        private System.Windows.Forms.RadioButton rbDirect;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.GroupBox grpFiles;
        private System.Windows.Forms.ListBox lstFiles;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblRealCreated;
        private System.Windows.Forms.Label lblDiskReads;
        private System.Windows.Forms.Label lblCacheHits;
        private System.Windows.Forms.Label lblDenied;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Button btnClearLog;
    }
}
