namespace QueueSystem.App
{
    partial class TerminalForm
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
            this.lblService = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.btnGetTicket = new System.Windows.Forms.Button();
            this.lblTicket = new System.Windows.Forms.Label();
            this.lblWaiting = new System.Windows.Forms.Label();
            this.lstWaiting = new System.Windows.Forms.ListBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSingletons = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblService
            //
            this.lblService.AutoSize = true;
            this.lblService.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblService.Location = new System.Drawing.Point(20, 20);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(120, 19);
            this.lblService.TabIndex = 0;
            this.lblService.Text = "Оберіть послугу:";
            //
            // cmbService
            //
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbService.Location = new System.Drawing.Point(160, 17);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(200, 25);
            this.cmbService.TabIndex = 1;
            //
            // btnGetTicket
            //
            this.btnGetTicket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGetTicket.Location = new System.Drawing.Point(375, 12);
            this.btnGetTicket.Name = "btnGetTicket";
            this.btnGetTicket.Size = new System.Drawing.Size(165, 35);
            this.btnGetTicket.TabIndex = 2;
            this.btnGetTicket.Text = "Отримати талон";
            this.btnGetTicket.UseVisualStyleBackColor = true;
            this.btnGetTicket.Click += new System.EventHandler(this.btnGetTicket_Click);
            //
            // lblTicket
            //
            this.lblTicket.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTicket.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTicket.Location = new System.Drawing.Point(20, 60);
            this.lblTicket.Name = "lblTicket";
            this.lblTicket.Size = new System.Drawing.Size(520, 45);
            this.lblTicket.TabIndex = 3;
            this.lblTicket.Text = "Ваш талон: -";
            this.lblTicket.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblWaiting
            //
            this.lblWaiting.AutoSize = true;
            this.lblWaiting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWaiting.Location = new System.Drawing.Point(20, 115);
            this.lblWaiting.Name = "lblWaiting";
            this.lblWaiting.Size = new System.Drawing.Size(120, 19);
            this.lblWaiting.TabIndex = 4;
            this.lblWaiting.Text = "Талони в черзі:";
            //
            // lstWaiting
            //
            this.lstWaiting.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstWaiting.ItemHeight = 15;
            this.lstWaiting.Location = new System.Drawing.Point(20, 140);
            this.lstWaiting.Name = "lstWaiting";
            this.lstWaiting.Size = new System.Drawing.Size(520, 184);
            this.lstWaiting.TabIndex = 5;
            //
            // btnRefresh
            //
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRefresh.Location = new System.Drawing.Point(420, 332);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblSingletons
            //
            this.lblSingletons.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSingletons.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSingletons.Location = new System.Drawing.Point(20, 372);
            this.lblSingletons.Name = "lblSingletons";
            this.lblSingletons.Size = new System.Drawing.Size(520, 25);
            this.lblSingletons.TabIndex = 7;
            this.lblSingletons.Text = "Екземпляри:";
            //
            // TerminalForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 405);
            this.Controls.Add(this.lblService);
            this.Controls.Add(this.cmbService);
            this.Controls.Add(this.btnGetTicket);
            this.Controls.Add(this.lblTicket);
            this.Controls.Add(this.lblWaiting);
            this.Controls.Add(this.lstWaiting);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblSingletons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "TerminalForm";
            this.Text = "Термінал видачі талонів";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.Button btnGetTicket;
        private System.Windows.Forms.Label lblTicket;
        private System.Windows.Forms.Label lblWaiting;
        private System.Windows.Forms.ListBox lstWaiting;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSingletons;
    }
}
