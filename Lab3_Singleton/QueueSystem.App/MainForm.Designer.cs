namespace QueueSystem.App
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnTerminal = new System.Windows.Forms.Button();
            this.btnOperator = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblSingletons = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(540, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Електронна черга";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnTerminal
            //
            this.btnTerminal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnTerminal.Location = new System.Drawing.Point(140, 70);
            this.btnTerminal.Name = "btnTerminal";
            this.btnTerminal.Size = new System.Drawing.Size(300, 45);
            this.btnTerminal.TabIndex = 1;
            this.btnTerminal.Text = "Термінал видачі талонів";
            this.btnTerminal.UseVisualStyleBackColor = true;
            this.btnTerminal.Click += new System.EventHandler(this.btnTerminal_Click);
            //
            // btnOperator
            //
            this.btnOperator.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnOperator.Location = new System.Drawing.Point(140, 125);
            this.btnOperator.Name = "btnOperator";
            this.btnOperator.Size = new System.Drawing.Size(300, 45);
            this.btnOperator.TabIndex = 2;
            this.btnOperator.Text = "Вікно оператора";
            this.btnOperator.UseVisualStyleBackColor = true;
            this.btnOperator.Click += new System.EventHandler(this.btnOperator_Click);
            //
            // btnLog
            //
            this.btnLog.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLog.Location = new System.Drawing.Point(140, 180);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(300, 45);
            this.btnLog.TabIndex = 3;
            this.btnLog.Text = "Журнал дій";
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHint.Location = new System.Drawing.Point(20, 240);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(540, 40);
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "Кожну форму можна відкрити кілька разів. Внизу кожної форми показано ідентифікатори об\'єктів-одинаків: вони однакові в усіх формах.";
            //
            // lblSingletons
            //
            this.lblSingletons.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSingletons.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSingletons.Location = new System.Drawing.Point(20, 285);
            this.lblSingletons.Name = "lblSingletons";
            this.lblSingletons.Size = new System.Drawing.Size(540, 25);
            this.lblSingletons.TabIndex = 5;
            this.lblSingletons.Text = "Екземпляри:";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 325);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnTerminal);
            this.Controls.Add(this.btnOperator);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblSingletons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Електронна черга - головне меню";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTerminal;
        private System.Windows.Forms.Button btnOperator;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblSingletons;
    }
}
