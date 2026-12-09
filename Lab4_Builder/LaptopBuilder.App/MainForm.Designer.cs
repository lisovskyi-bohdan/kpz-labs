namespace LaptopBuilder.App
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
            this.components = new System.ComponentModel.Container();
            this.grpOrder = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.rbFull = new System.Windows.Forms.RadioButton();
            this.rbNoOs = new System.Windows.Forms.RadioButton();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnAuto = new System.Windows.Forms.Button();
            this.btnInstant = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblSteps = new System.Windows.Forms.Label();
            this.lstSteps = new System.Windows.Forms.ListBox();
            this.lblLaptop = new System.Windows.Forms.Label();
            this.txtLaptop = new System.Windows.Forms.TextBox();
            this.timerAuto = new System.Windows.Forms.Timer(this.components);
            this.grpOrder.SuspendLayout();
            this.SuspendLayout();
            //
            // grpOrder
            //
            this.grpOrder.Controls.Add(this.lblType);
            this.grpOrder.Controls.Add(this.cmbType);
            this.grpOrder.Controls.Add(this.rbFull);
            this.grpOrder.Controls.Add(this.rbNoOs);
            this.grpOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpOrder.Location = new System.Drawing.Point(15, 10);
            this.grpOrder.Name = "grpOrder";
            this.grpOrder.Size = new System.Drawing.Size(330, 150);
            this.grpOrder.TabIndex = 0;
            this.grpOrder.TabStop = false;
            this.grpOrder.Text = "Замовлення";
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(15, 27);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(105, 19);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Тип ноутбука:";
            //
            // cmbType
            //
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Location = new System.Drawing.Point(15, 50);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(300, 25);
            this.cmbType.TabIndex = 1;
            //
            // rbFull
            //
            this.rbFull.AutoSize = true;
            this.rbFull.Checked = true;
            this.rbFull.Location = new System.Drawing.Point(15, 88);
            this.rbFull.Name = "rbFull";
            this.rbFull.Size = new System.Drawing.Size(250, 23);
            this.rbFull.TabIndex = 2;
            this.rbFull.TabStop = true;
            this.rbFull.Text = "Повне збирання з ОС (BuildFull)";
            this.rbFull.UseVisualStyleBackColor = true;
            //
            // rbNoOs
            //
            this.rbNoOs.AutoSize = true;
            this.rbNoOs.Location = new System.Drawing.Point(15, 115);
            this.rbNoOs.Name = "rbNoOs";
            this.rbNoOs.Size = new System.Drawing.Size(250, 23);
            this.rbNoOs.TabIndex = 3;
            this.rbNoOs.Text = "Без ОС (BuildWithoutOs)";
            this.rbNoOs.UseVisualStyleBackColor = true;
            //
            // btnStart
            //
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnStart.Location = new System.Drawing.Point(15, 170);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(330, 36);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "1. Почати збирання";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnNext
            //
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnNext.Location = new System.Drawing.Point(15, 212);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(330, 36);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "2. Наступний крок";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            //
            // btnAuto
            //
            this.btnAuto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAuto.Location = new System.Drawing.Point(15, 254);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(330, 36);
            this.btnAuto.TabIndex = 3;
            this.btnAuto.Text = "Зібрати автоматично (1 крок за секунду)";
            this.btnAuto.UseVisualStyleBackColor = true;
            this.btnAuto.Click += new System.EventHandler(this.btnAuto_Click);
            //
            // btnInstant
            //
            this.btnInstant.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnInstant.Location = new System.Drawing.Point(15, 296);
            this.btnInstant.Name = "btnInstant";
            this.btnInstant.Size = new System.Drawing.Size(330, 36);
            this.btnInstant.TabIndex = 4;
            this.btnInstant.Text = "Зібрати одразу через LaptopShop";
            this.btnInstant.UseVisualStyleBackColor = true;
            this.btnInstant.Click += new System.EventHandler(this.btnInstant_Click);
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(15, 345);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(330, 25);
            this.progressBar.TabIndex = 5;
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.Location = new System.Drawing.Point(15, 380);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(330, 100);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Оберіть тип ноутбука та натисніть «Почати збирання»";
            //
            // lblSteps
            //
            this.lblSteps.AutoSize = true;
            this.lblSteps.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSteps.Location = new System.Drawing.Point(360, 10);
            this.lblSteps.Name = "lblSteps";
            this.lblSteps.Size = new System.Drawing.Size(300, 19);
            this.lblSteps.TabIndex = 7;
            this.lblSteps.Text = "Кроки збирання (LaptopDirector → Builder):";
            //
            // lstSteps
            //
            this.lstSteps.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstSteps.ItemHeight = 17;
            this.lstSteps.Location = new System.Drawing.Point(360, 33);
            this.lstSteps.Name = "lstSteps";
            this.lstSteps.Size = new System.Drawing.Size(520, 208);
            this.lstSteps.TabIndex = 8;
            //
            // lblLaptop
            //
            this.lblLaptop.AutoSize = true;
            this.lblLaptop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLaptop.Location = new System.Drawing.Point(360, 255);
            this.lblLaptop.Name = "lblLaptop";
            this.lblLaptop.Size = new System.Drawing.Size(300, 19);
            this.lblLaptop.TabIndex = 9;
            this.lblLaptop.Text = "Ноутбук, що збирається (builder.GetResult()):";
            //
            // txtLaptop
            //
            this.txtLaptop.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLaptop.Location = new System.Drawing.Point(360, 278);
            this.txtLaptop.Multiline = true;
            this.txtLaptop.Name = "txtLaptop";
            this.txtLaptop.ReadOnly = true;
            this.txtLaptop.Size = new System.Drawing.Size(520, 205);
            this.txtLaptop.TabIndex = 10;
            //
            // timerAuto
            //
            this.timerAuto.Interval = 1000;
            this.timerAuto.Tick += new System.EventHandler(this.timerAuto_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 497);
            this.Controls.Add(this.grpOrder);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnAuto);
            this.Controls.Add(this.btnInstant);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblSteps);
            this.Controls.Add(this.lstSteps);
            this.Controls.Add(this.lblLaptop);
            this.Controls.Add(this.txtLaptop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Будівельник ноутбуків (патерн Builder)";
            this.grpOrder.ResumeLayout(false);
            this.grpOrder.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpOrder;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.RadioButton rbFull;
        private System.Windows.Forms.RadioButton rbNoOs;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnAuto;
        private System.Windows.Forms.Button btnInstant;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSteps;
        private System.Windows.Forms.ListBox lstSteps;
        private System.Windows.Forms.Label lblLaptop;
        private System.Windows.Forms.TextBox txtLaptop;
        private System.Windows.Forms.Timer timerAuto;
    }
}
