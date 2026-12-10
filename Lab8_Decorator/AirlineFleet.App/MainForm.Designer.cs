namespace AirlineFleet.App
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
            this.airplanePanel = new AirlineFleet.App.AirplanePanel();
            this.grpModel = new System.Windows.Forms.GroupBox();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.lstOptions = new System.Windows.Forms.ListBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.lblApplied = new System.Windows.Forms.Label();
            this.lstApplied = new System.Windows.Forms.ListBox();
            this.btnRemoveLast = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblSeats = new System.Windows.Forms.Label();
            this.lblRange = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.grpChain = new System.Windows.Forms.GroupBox();
            this.txtChain = new System.Windows.Forms.TextBox();
            this.grpFleet = new System.Windows.Forms.GroupBox();
            this.lvFleet = new System.Windows.Forms.ListView();
            this.colNum = new System.Windows.Forms.ColumnHeader();
            this.colDescription = new System.Windows.Forms.ColumnHeader();
            this.colSeats = new System.Windows.Forms.ColumnHeader();
            this.colRange = new System.Windows.Forms.ColumnHeader();
            this.colPrice = new System.Windows.Forms.ColumnHeader();
            this.btnAddToFleet = new System.Windows.Forms.Button();
            this.btnClearFleet = new System.Windows.Forms.Button();
            this.lblFleetTotal = new System.Windows.Forms.Label();
            this.grpModel.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.grpChain.SuspendLayout();
            this.grpFleet.SuspendLayout();
            this.SuspendLayout();
            //
            // airplanePanel
            //
            this.airplanePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.airplanePanel.Location = new System.Drawing.Point(15, 15);
            this.airplanePanel.Name = "airplanePanel";
            this.airplanePanel.Size = new System.Drawing.Size(760, 300);
            this.airplanePanel.TabIndex = 0;
            //
            // grpModel
            //
            this.grpModel.Controls.Add(this.cmbModel);
            this.grpModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpModel.Location = new System.Drawing.Point(790, 15);
            this.grpModel.Name = "grpModel";
            this.grpModel.Size = new System.Drawing.Size(375, 70);
            this.grpModel.TabIndex = 1;
            this.grpModel.TabStop = false;
            this.grpModel.Text = "Базова модель літака";
            //
            // cmbModel
            //
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.Location = new System.Drawing.Point(15, 28);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(345, 25);
            this.cmbModel.TabIndex = 0;
            this.cmbModel.SelectedIndexChanged += new System.EventHandler(this.cmbModel_SelectedIndexChanged);
            //
            // grpOptions
            //
            this.grpOptions.Controls.Add(this.lblAvailable);
            this.grpOptions.Controls.Add(this.lstOptions);
            this.grpOptions.Controls.Add(this.btnApply);
            this.grpOptions.Controls.Add(this.lblApplied);
            this.grpOptions.Controls.Add(this.lstApplied);
            this.grpOptions.Controls.Add(this.btnRemoveLast);
            this.grpOptions.Controls.Add(this.btnReset);
            this.grpOptions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpOptions.Location = new System.Drawing.Point(790, 95);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(375, 220);
            this.grpOptions.TabIndex = 2;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = "Опції (декоратори)";
            //
            // lblAvailable
            //
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Location = new System.Drawing.Point(15, 25);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Text = "Доступні:";
            //
            // lstOptions
            //
            this.lstOptions.Location = new System.Drawing.Point(15, 47);
            this.lstOptions.Name = "lstOptions";
            this.lstOptions.Size = new System.Drawing.Size(165, 120);
            this.lstOptions.TabIndex = 0;
            this.lstOptions.DoubleClick += new System.EventHandler(this.lstOptions_DoubleClick);
            //
            // btnApply
            //
            this.btnApply.Location = new System.Drawing.Point(15, 172);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(165, 36);
            this.btnApply.TabIndex = 1;
            this.btnApply.Text = "Додати опцію →";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            //
            // lblApplied
            //
            this.lblApplied.AutoSize = true;
            this.lblApplied.Location = new System.Drawing.Point(195, 25);
            this.lblApplied.Name = "lblApplied";
            this.lblApplied.Text = "Застосовані (за порядком):";
            //
            // lstApplied
            //
            this.lstApplied.Location = new System.Drawing.Point(195, 47);
            this.lstApplied.Name = "lstApplied";
            this.lstApplied.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstApplied.Size = new System.Drawing.Size(165, 120);
            this.lstApplied.TabIndex = 2;
            //
            // btnRemoveLast
            //
            this.btnRemoveLast.Location = new System.Drawing.Point(195, 172);
            this.btnRemoveLast.Name = "btnRemoveLast";
            this.btnRemoveLast.Size = new System.Drawing.Size(80, 36);
            this.btnRemoveLast.TabIndex = 3;
            this.btnRemoveLast.Text = "Прибрати";
            this.btnRemoveLast.UseVisualStyleBackColor = true;
            this.btnRemoveLast.Click += new System.EventHandler(this.btnRemoveLast_Click);
            //
            // btnReset
            //
            this.btnReset.Location = new System.Drawing.Point(280, 172);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(80, 36);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Скинути";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // grpInfo
            //
            this.grpInfo.Controls.Add(this.lblDescription);
            this.grpInfo.Controls.Add(this.lblSeats);
            this.grpInfo.Controls.Add(this.lblRange);
            this.grpInfo.Controls.Add(this.lblPrice);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpInfo.Location = new System.Drawing.Point(15, 325);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(760, 150);
            this.grpInfo.TabIndex = 3;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Характеристики (результат виклику методів декоратора)";
            //
            // lblDescription
            //
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDescription.Location = new System.Drawing.Point(15, 28);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(730, 55);
            //
            // lblSeats
            //
            this.lblSeats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSeats.Location = new System.Drawing.Point(15, 95);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.Size = new System.Drawing.Size(220, 30);
            //
            // lblRange
            //
            this.lblRange.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblRange.Location = new System.Drawing.Point(250, 95);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(240, 30);
            //
            // lblPrice
            //
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblPrice.Location = new System.Drawing.Point(505, 95);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(240, 30);
            //
            // grpChain
            //
            this.grpChain.Controls.Add(this.txtChain);
            this.grpChain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpChain.Location = new System.Drawing.Point(790, 325);
            this.grpChain.Name = "grpChain";
            this.grpChain.Size = new System.Drawing.Size(375, 150);
            this.grpChain.TabIndex = 4;
            this.grpChain.TabStop = false;
            this.grpChain.Text = "Вкладеність об'єктів";
            //
            // txtChain
            //
            this.txtChain.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtChain.Location = new System.Drawing.Point(15, 28);
            this.txtChain.Multiline = true;
            this.txtChain.Name = "txtChain";
            this.txtChain.ReadOnly = true;
            this.txtChain.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtChain.Size = new System.Drawing.Size(345, 110);
            this.txtChain.TabIndex = 0;
            //
            // grpFleet
            //
            this.grpFleet.Controls.Add(this.lvFleet);
            this.grpFleet.Controls.Add(this.btnAddToFleet);
            this.grpFleet.Controls.Add(this.btnClearFleet);
            this.grpFleet.Controls.Add(this.lblFleetTotal);
            this.grpFleet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpFleet.Location = new System.Drawing.Point(15, 485);
            this.grpFleet.Name = "grpFleet";
            this.grpFleet.Size = new System.Drawing.Size(1150, 240);
            this.grpFleet.TabIndex = 5;
            this.grpFleet.TabStop = false;
            this.grpFleet.Text = "Флот авіакомпанії";
            //
            // lvFleet
            //
            this.lvFleet.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNum,
            this.colDescription,
            this.colSeats,
            this.colRange,
            this.colPrice});
            this.lvFleet.FullRowSelect = true;
            this.lvFleet.GridLines = true;
            this.lvFleet.Location = new System.Drawing.Point(15, 28);
            this.lvFleet.Name = "lvFleet";
            this.lvFleet.Size = new System.Drawing.Size(930, 195);
            this.lvFleet.TabIndex = 0;
            this.lvFleet.UseCompatibleStateImageBehavior = false;
            this.lvFleet.View = System.Windows.Forms.View.Details;
            //
            // colNum
            //
            this.colNum.Text = "№";
            this.colNum.Width = 40;
            //
            // colDescription
            //
            this.colDescription.Text = "Конфігурація";
            this.colDescription.Width = 540;
            //
            // colSeats
            //
            this.colSeats.Text = "Місць";
            this.colSeats.Width = 90;
            //
            // colRange
            //
            this.colRange.Text = "Дальність, км";
            this.colRange.Width = 120;
            //
            // colPrice
            //
            this.colPrice.Text = "Ціна, млн $";
            this.colPrice.Width = 110;
            //
            // btnAddToFleet
            //
            this.btnAddToFleet.Location = new System.Drawing.Point(960, 28);
            this.btnAddToFleet.Name = "btnAddToFleet";
            this.btnAddToFleet.Size = new System.Drawing.Size(175, 50);
            this.btnAddToFleet.TabIndex = 1;
            this.btnAddToFleet.Text = "Додати літак до флоту";
            this.btnAddToFleet.UseVisualStyleBackColor = true;
            this.btnAddToFleet.Click += new System.EventHandler(this.btnAddToFleet_Click);
            //
            // btnClearFleet
            //
            this.btnClearFleet.Location = new System.Drawing.Point(960, 85);
            this.btnClearFleet.Name = "btnClearFleet";
            this.btnClearFleet.Size = new System.Drawing.Size(175, 36);
            this.btnClearFleet.TabIndex = 2;
            this.btnClearFleet.Text = "Очистити флот";
            this.btnClearFleet.UseVisualStyleBackColor = true;
            this.btnClearFleet.Click += new System.EventHandler(this.btnClearFleet_Click);
            //
            // lblFleetTotal
            //
            this.lblFleetTotal.Location = new System.Drawing.Point(960, 132);
            this.lblFleetTotal.Name = "lblFleetTotal";
            this.lblFleetTotal.Size = new System.Drawing.Size(180, 90);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 740);
            this.Controls.Add(this.airplanePanel);
            this.Controls.Add(this.grpModel);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.grpChain);
            this.Controls.Add(this.grpFleet);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Конфігуратор літаків авіакомпанії (патерн Декоратор)";
            this.grpModel.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpChain.ResumeLayout(false);
            this.grpChain.PerformLayout();
            this.grpFleet.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private AirlineFleet.App.AirplanePanel airplanePanel;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.ListBox lstOptions;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label lblApplied;
        private System.Windows.Forms.ListBox lstApplied;
        private System.Windows.Forms.Button btnRemoveLast;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.GroupBox grpChain;
        private System.Windows.Forms.TextBox txtChain;
        private System.Windows.Forms.GroupBox grpFleet;
        private System.Windows.Forms.ListView lvFleet;
        private System.Windows.Forms.ColumnHeader colNum;
        private System.Windows.Forms.ColumnHeader colDescription;
        private System.Windows.Forms.ColumnHeader colSeats;
        private System.Windows.Forms.ColumnHeader colRange;
        private System.Windows.Forms.ColumnHeader colPrice;
        private System.Windows.Forms.Button btnAddToFleet;
        private System.Windows.Forms.Button btnClearFleet;
        private System.Windows.Forms.Label lblFleetTotal;
    }
}
