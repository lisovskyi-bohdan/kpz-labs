namespace LaptopStore.App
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
            this.grpBuild = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.rbFull = new System.Windows.Forms.RadioButton();
            this.rbNoOs = new System.Windows.Forms.RadioButton();
            this.btnBuild = new System.Windows.Forms.Button();
            this.grpClone = new System.Windows.Forms.GroupBox();
            this.lblCopies = new System.Windows.Forms.Label();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.btnClone = new System.Windows.Forms.Button();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.cmbRam = new System.Windows.Forms.ComboBox();
            this.btnSetRam = new System.Windows.Forms.Button();
            this.txtAccessory = new System.Windows.Forms.TextBox();
            this.btnAddAccessory = new System.Windows.Forms.Button();
            this.lblList = new System.Windows.Forms.Label();
            this.lstDevices = new System.Windows.Forms.ListBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.txtInfo = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpBuild.SuspendLayout();
            this.grpClone.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.grpEdit.SuspendLayout();
            this.SuspendLayout();
            //
            // grpBuild
            //
            this.grpBuild.Controls.Add(this.lblType);
            this.grpBuild.Controls.Add(this.cmbType);
            this.grpBuild.Controls.Add(this.rbFull);
            this.grpBuild.Controls.Add(this.rbNoOs);
            this.grpBuild.Controls.Add(this.btnBuild);
            this.grpBuild.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpBuild.Location = new System.Drawing.Point(15, 10);
            this.grpBuild.Name = "grpBuild";
            this.grpBuild.Size = new System.Drawing.Size(300, 200);
            this.grpBuild.TabIndex = 0;
            this.grpBuild.TabStop = false;
            this.grpBuild.Text = "1. Будівельник: новий прототип";
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(12, 27);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(105, 19);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Тип ноутбука:";
            //
            // cmbType
            //
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Location = new System.Drawing.Point(12, 50);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(275, 25);
            this.cmbType.TabIndex = 1;
            //
            // rbFull
            //
            this.rbFull.AutoSize = true;
            this.rbFull.Checked = true;
            this.rbFull.Location = new System.Drawing.Point(12, 85);
            this.rbFull.Name = "rbFull";
            this.rbFull.Size = new System.Drawing.Size(150, 23);
            this.rbFull.TabIndex = 2;
            this.rbFull.TabStop = true;
            this.rbFull.Text = "З ОС (BuildFull)";
            this.rbFull.UseVisualStyleBackColor = true;
            //
            // rbNoOs
            //
            this.rbNoOs.AutoSize = true;
            this.rbNoOs.Location = new System.Drawing.Point(12, 112);
            this.rbNoOs.Name = "rbNoOs";
            this.rbNoOs.Size = new System.Drawing.Size(200, 23);
            this.rbNoOs.TabIndex = 3;
            this.rbNoOs.Text = "Без ОС (BuildWithoutOs)";
            this.rbNoOs.UseVisualStyleBackColor = true;
            //
            // btnBuild
            //
            this.btnBuild.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBuild.Location = new System.Drawing.Point(12, 148);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(275, 38);
            this.btnBuild.TabIndex = 4;
            this.btnBuild.Text = "Зібрати прототип";
            this.btnBuild.UseVisualStyleBackColor = true;
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);
            //
            // grpClone
            //
            this.grpClone.Controls.Add(this.lblCopies);
            this.grpClone.Controls.Add(this.nudCount);
            this.grpClone.Controls.Add(this.btnClone);
            this.grpClone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpClone.Location = new System.Drawing.Point(15, 220);
            this.grpClone.Name = "grpClone";
            this.grpClone.Size = new System.Drawing.Size(300, 115);
            this.grpClone.TabIndex = 1;
            this.grpClone.TabStop = false;
            this.grpClone.Text = "2. Прототип: копії обраного об\'єкта";
            //
            // lblCopies
            //
            this.lblCopies.AutoSize = true;
            this.lblCopies.Location = new System.Drawing.Point(12, 30);
            this.lblCopies.Name = "lblCopies";
            this.lblCopies.Size = new System.Drawing.Size(120, 19);
            this.lblCopies.TabIndex = 0;
            this.lblCopies.Text = "Кількість копій:";
            //
            // nudCount
            //
            this.nudCount.Location = new System.Drawing.Point(150, 28);
            this.nudCount.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(70, 25);
            this.nudCount.TabIndex = 1;
            this.nudCount.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // btnClone
            //
            this.btnClone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClone.Location = new System.Drawing.Point(12, 65);
            this.btnClone.Name = "btnClone";
            this.btnClone.Size = new System.Drawing.Size(275, 38);
            this.btnClone.TabIndex = 2;
            this.btnClone.Text = "Створити копії (Clone)";
            this.btnClone.UseVisualStyleBackColor = true;
            this.btnClone.Click += new System.EventHandler(this.btnClone_Click);
            //
            // grpEdit
            //
            this.grpEdit.Controls.Add(this.cmbRam);
            this.grpEdit.Controls.Add(this.btnSetRam);
            this.grpEdit.Controls.Add(this.txtAccessory);
            this.grpEdit.Controls.Add(this.btnAddAccessory);
            this.grpEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpEdit.Location = new System.Drawing.Point(15, 345);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Size = new System.Drawing.Size(300, 125);
            this.grpEdit.TabIndex = 2;
            this.grpEdit.TabStop = false;
            this.grpEdit.Text = "3. Змінити обраний об\'єкт";
            //
            // cmbRam
            //
            this.cmbRam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRam.Location = new System.Drawing.Point(12, 30);
            this.cmbRam.Name = "cmbRam";
            this.cmbRam.Size = new System.Drawing.Size(140, 25);
            this.cmbRam.TabIndex = 0;
            //
            // btnSetRam
            //
            this.btnSetRam.Location = new System.Drawing.Point(160, 28);
            this.btnSetRam.Name = "btnSetRam";
            this.btnSetRam.Size = new System.Drawing.Size(127, 30);
            this.btnSetRam.TabIndex = 1;
            this.btnSetRam.Text = "Змінити ОЗП";
            this.btnSetRam.UseVisualStyleBackColor = true;
            this.btnSetRam.Click += new System.EventHandler(this.btnSetRam_Click);
            //
            // txtAccessory
            //
            this.txtAccessory.Location = new System.Drawing.Point(12, 75);
            this.txtAccessory.Name = "txtAccessory";
            this.txtAccessory.PlaceholderText = "напр. миша, сумка";
            this.txtAccessory.Size = new System.Drawing.Size(140, 25);
            this.txtAccessory.TabIndex = 2;
            //
            // btnAddAccessory
            //
            this.btnAddAccessory.Location = new System.Drawing.Point(160, 73);
            this.btnAddAccessory.Name = "btnAddAccessory";
            this.btnAddAccessory.Size = new System.Drawing.Size(127, 30);
            this.btnAddAccessory.TabIndex = 3;
            this.btnAddAccessory.Text = "Додати аксесуар";
            this.btnAddAccessory.UseVisualStyleBackColor = true;
            this.btnAddAccessory.Click += new System.EventHandler(this.btnAddAccessory_Click);
            //
            // lblList
            //
            this.lblList.AutoSize = true;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblList.Location = new System.Drawing.Point(330, 10);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(150, 19);
            this.lblList.TabIndex = 3;
            this.lblList.Text = "Усі об\'єкти (оберіть один):";
            //
            // lstDevices
            //
            this.lstDevices.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstDevices.ItemHeight = 15;
            this.lstDevices.Location = new System.Drawing.Point(330, 33);
            this.lstDevices.Name = "lstDevices";
            this.lstDevices.Size = new System.Drawing.Size(360, 409);
            this.lstDevices.TabIndex = 4;
            this.lstDevices.SelectedIndexChanged += new System.EventHandler(this.lstDevices_SelectedIndexChanged);
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCount.Location = new System.Drawing.Point(330, 450);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(120, 19);
            this.lblCount.TabIndex = 5;
            this.lblCount.Text = "Усього об\'єктів: 0";
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblInfo.Location = new System.Drawing.Point(705, 10);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(150, 19);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Text = "Обраний об\'єкт:";
            //
            // txtInfo
            //
            this.txtInfo.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtInfo.Location = new System.Drawing.Point(705, 33);
            this.txtInfo.Multiline = true;
            this.txtInfo.Name = "txtInfo";
            this.txtInfo.ReadOnly = true;
            this.txtInfo.Size = new System.Drawing.Size(430, 409);
            this.txtInfo.TabIndex = 7;
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.Location = new System.Drawing.Point(15, 480);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1120, 25);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Зберіть прототип, оберіть його у списку та створіть копії";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 515);
            this.Controls.Add(this.grpBuild);
            this.Controls.Add(this.grpClone);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.lstDevices);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.txtInfo);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Будівельник + Прототип: ноутбуки";
            this.grpBuild.ResumeLayout(false);
            this.grpBuild.PerformLayout();
            this.grpClone.ResumeLayout(false);
            this.grpClone.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpBuild;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.RadioButton rbFull;
        private System.Windows.Forms.RadioButton rbNoOs;
        private System.Windows.Forms.Button btnBuild;
        private System.Windows.Forms.GroupBox grpClone;
        private System.Windows.Forms.Label lblCopies;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Button btnClone;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.ComboBox cmbRam;
        private System.Windows.Forms.Button btnSetRam;
        private System.Windows.Forms.TextBox txtAccessory;
        private System.Windows.Forms.Button btnAddAccessory;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.ListBox lstDevices;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TextBox txtInfo;
        private System.Windows.Forms.Label lblStatus;
    }
}
