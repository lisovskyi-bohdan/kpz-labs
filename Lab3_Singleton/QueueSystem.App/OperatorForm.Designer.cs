namespace QueueSystem.App
{
    partial class OperatorForm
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
            this.lblWindow = new System.Windows.Forms.Label();
            this.nudWindow = new System.Windows.Forms.NumericUpDown();
            this.lblService = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.btnCallNext = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblSingletons = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudWindow)).BeginInit();
            this.SuspendLayout();
            //
            // lblWindow
            //
            this.lblWindow.AutoSize = true;
            this.lblWindow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWindow.Location = new System.Drawing.Point(20, 20);
            this.lblWindow.Name = "lblWindow";
            this.lblWindow.Size = new System.Drawing.Size(95, 19);
            this.lblWindow.TabIndex = 0;
            this.lblWindow.Text = "Номер вікна:";
            //
            // nudWindow
            //
            this.nudWindow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudWindow.Location = new System.Drawing.Point(150, 18);
            this.nudWindow.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudWindow.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudWindow.Name = "nudWindow";
            this.nudWindow.Size = new System.Drawing.Size(60, 25);
            this.nudWindow.TabIndex = 1;
            this.nudWindow.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudWindow.ValueChanged += new System.EventHandler(this.nudWindow_ValueChanged);
            //
            // lblService
            //
            this.lblService.AutoSize = true;
            this.lblService.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblService.Location = new System.Drawing.Point(20, 58);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(65, 19);
            this.lblService.TabIndex = 2;
            this.lblService.Text = "Послуга:";
            //
            // cmbService
            //
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbService.Location = new System.Drawing.Point(150, 55);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(200, 25);
            this.cmbService.TabIndex = 3;
            //
            // btnCallNext
            //
            this.btnCallNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCallNext.Location = new System.Drawing.Point(20, 100);
            this.btnCallNext.Name = "btnCallNext";
            this.btnCallNext.Size = new System.Drawing.Size(215, 40);
            this.btnCallNext.TabIndex = 4;
            this.btnCallNext.Text = "Викликати наступного";
            this.btnCallNext.UseVisualStyleBackColor = true;
            this.btnCallNext.Click += new System.EventHandler(this.btnCallNext_Click);
            //
            // btnComplete
            //
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnComplete.Location = new System.Drawing.Point(250, 100);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(215, 40);
            this.btnComplete.TabIndex = 5;
            this.btnComplete.Text = "Завершити обслуговування";
            this.btnComplete.UseVisualStyleBackColor = true;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            //
            // lblCurrent
            //
            this.lblCurrent.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCurrent.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCurrent.Location = new System.Drawing.Point(20, 155);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(445, 40);
            this.lblCurrent.TabIndex = 6;
            this.lblCurrent.Text = "Вікно вільне";
            this.lblCurrent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSingletons
            //
            this.lblSingletons.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSingletons.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSingletons.Location = new System.Drawing.Point(20, 205);
            this.lblSingletons.Name = "lblSingletons";
            this.lblSingletons.Size = new System.Drawing.Size(445, 35);
            this.lblSingletons.TabIndex = 7;
            this.lblSingletons.Text = "Екземпляри:";
            //
            // OperatorForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 250);
            this.Controls.Add(this.lblWindow);
            this.Controls.Add(this.nudWindow);
            this.Controls.Add(this.lblService);
            this.Controls.Add(this.cmbService);
            this.Controls.Add(this.btnCallNext);
            this.Controls.Add(this.btnComplete);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.lblSingletons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OperatorForm";
            this.Text = "Вікно оператора";
            ((System.ComponentModel.ISupportInitialize)(this.nudWindow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWindow;
        private System.Windows.Forms.NumericUpDown nudWindow;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.Button btnCallNext;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.Label lblSingletons;
    }
}
