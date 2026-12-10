namespace Autobahn.App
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
            this.highwayPanel = new Autobahn.App.HighwayPanel();
            this.grpModels = new System.Windows.Forms.GroupBox();
            this.chkModels = new System.Windows.Forms.CheckedListBox();
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblCars = new System.Windows.Forms.Label();
            this.lblTypes = new System.Windows.Forms.Label();
            this.lblMemFly = new System.Windows.Forms.Label();
            this.lblMemNoFly = new System.Windows.Forms.Label();
            this.lstUsage = new System.Windows.Forms.ListBox();
            this.timerMove = new System.Windows.Forms.Timer(this.components);
            this.grpModels.SuspendLayout();
            this.grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.grpStats.SuspendLayout();
            this.SuspendLayout();
            //
            // highwayPanel
            //
            this.highwayPanel.Location = new System.Drawing.Point(15, 15);
            this.highwayPanel.Name = "highwayPanel";
            this.highwayPanel.Size = new System.Drawing.Size(1050, 360);
            this.highwayPanel.TabIndex = 0;
            //
            // grpModels
            //
            this.grpModels.Controls.Add(this.chkModels);
            this.grpModels.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpModels.Location = new System.Drawing.Point(15, 385);
            this.grpModels.Name = "grpModels";
            this.grpModels.Size = new System.Drawing.Size(200, 215);
            this.grpModels.TabIndex = 1;
            this.grpModels.TabStop = false;
            this.grpModels.Text = "Набір моделей машин";
            //
            // chkModels
            //
            this.chkModels.CheckOnClick = true;
            this.chkModels.Location = new System.Drawing.Point(10, 25);
            this.chkModels.Name = "chkModels";
            this.chkModels.Size = new System.Drawing.Size(180, 180);
            this.chkModels.TabIndex = 0;
            //
            // grpControl
            //
            this.grpControl.Controls.Add(this.lblCount);
            this.grpControl.Controls.Add(this.nudCount);
            this.grpControl.Controls.Add(this.btnAdd);
            this.grpControl.Controls.Add(this.btnClear);
            this.grpControl.Controls.Add(this.btnPause);
            this.grpControl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpControl.Location = new System.Drawing.Point(225, 385);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(230, 215);
            this.grpControl.TabIndex = 2;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "Керування";
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(10, 30);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(115, 19);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "Кількість машин:";
            //
            // nudCount
            //
            this.nudCount.Location = new System.Drawing.Point(140, 28);
            this.nudCount.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.nudCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(75, 25);
            this.nudCount.TabIndex = 1;
            this.nudCount.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // btnAdd
            //
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAdd.Location = new System.Drawing.Point(10, 65);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(205, 40);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Додати машини";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(10, 113);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(205, 40);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Очистити автобан";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(10, 161);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(205, 40);
            this.btnPause.TabIndex = 4;
            this.btnPause.Text = "Пауза";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // grpStats
            //
            this.grpStats.Controls.Add(this.lblCars);
            this.grpStats.Controls.Add(this.lblTypes);
            this.grpStats.Controls.Add(this.lblMemFly);
            this.grpStats.Controls.Add(this.lblMemNoFly);
            this.grpStats.Controls.Add(this.lstUsage);
            this.grpStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpStats.Location = new System.Drawing.Point(465, 385);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(600, 215);
            this.grpStats.TabIndex = 3;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Легковаговик у цифрах";
            //
            // lblCars
            //
            this.lblCars.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCars.Location = new System.Drawing.Point(10, 25);
            this.lblCars.Name = "lblCars";
            this.lblCars.Size = new System.Drawing.Size(580, 22);
            this.lblCars.TabIndex = 0;
            this.lblCars.Text = "Машин:";
            //
            // lblTypes
            //
            this.lblTypes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTypes.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTypes.Location = new System.Drawing.Point(10, 48);
            this.lblTypes.Name = "lblTypes";
            this.lblTypes.Size = new System.Drawing.Size(580, 22);
            this.lblTypes.TabIndex = 1;
            this.lblTypes.Text = "Об\'єктів CarType:";
            //
            // lblMemFly
            //
            this.lblMemFly.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblMemFly.Location = new System.Drawing.Point(10, 71);
            this.lblMemFly.Name = "lblMemFly";
            this.lblMemFly.Size = new System.Drawing.Size(580, 22);
            this.lblMemFly.TabIndex = 2;
            this.lblMemFly.Text = "Пам\'ять з легковаговиком:";
            //
            // lblMemNoFly
            //
            this.lblMemNoFly.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMemNoFly.Location = new System.Drawing.Point(10, 94);
            this.lblMemNoFly.Name = "lblMemNoFly";
            this.lblMemNoFly.Size = new System.Drawing.Size(580, 22);
            this.lblMemNoFly.TabIndex = 3;
            this.lblMemNoFly.Text = "Пам\'ять без патерну:";
            //
            // lstUsage
            //
            this.lstUsage.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstUsage.ItemHeight = 15;
            this.lstUsage.Location = new System.Drawing.Point(10, 120);
            this.lstUsage.Name = "lstUsage";
            this.lstUsage.Size = new System.Drawing.Size(580, 87);
            this.lstUsage.TabIndex = 4;
            //
            // timerMove
            //
            this.timerMove.Interval = 30;
            this.timerMove.Tick += new System.EventHandler(this.timerMove_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 612);
            this.Controls.Add(this.highwayPanel);
            this.Controls.Add(this.grpModels);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpStats);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Рух машин автобаном (патерн Легковаговик)";
            this.grpModels.ResumeLayout(false);
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.grpStats.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Autobahn.App.HighwayPanel highwayPanel;
        private System.Windows.Forms.GroupBox grpModels;
        private System.Windows.Forms.CheckedListBox chkModels;
        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblCars;
        private System.Windows.Forms.Label lblTypes;
        private System.Windows.Forms.Label lblMemFly;
        private System.Windows.Forms.Label lblMemNoFly;
        private System.Windows.Forms.ListBox lstUsage;
        private System.Windows.Forms.Timer timerMove;
    }
}
