namespace TransformerGame.App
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
            this.track = new TransformerGame.App.TrackPanel();
            this.btnGo = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStep = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.progressTrip = new System.Windows.Forms.ProgressBar();
            this.lblRoad = new System.Windows.Forms.Label();
            this.lblLook = new System.Windows.Forms.Label();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblLog = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.timerMove = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // track
            //
            this.track.Location = new System.Drawing.Point(15, 15);
            this.track.Name = "track";
            this.track.Size = new System.Drawing.Size(950, 150);
            this.track.TabIndex = 0;
            //
            // btnGo
            //
            this.btnGo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGo.Location = new System.Drawing.Point(15, 180);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(150, 38);
            this.btnGo.TabIndex = 1;
            this.btnGo.Text = "▶ Поїхали";
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            //
            // btnPause
            //
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPause.Location = new System.Drawing.Point(175, 180);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(130, 38);
            this.btnPause.TabIndex = 2;
            this.btnPause.Text = "Пауза";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // btnStep
            //
            this.btnStep.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnStep.Location = new System.Drawing.Point(315, 180);
            this.btnStep.Name = "btnStep";
            this.btnStep.Size = new System.Drawing.Size(150, 38);
            this.btnStep.TabIndex = 3;
            this.btnStep.Text = "Один крок";
            this.btnStep.UseVisualStyleBackColor = true;
            this.btnStep.Click += new System.EventHandler(this.btnStep_Click);
            //
            // btnReset
            //
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnReset.Location = new System.Drawing.Point(475, 180);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(150, 38);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "На старт";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // progressTrip
            //
            this.progressTrip.Location = new System.Drawing.Point(640, 186);
            this.progressTrip.Name = "progressTrip";
            this.progressTrip.Size = new System.Drawing.Size(325, 26);
            this.progressTrip.TabIndex = 5;
            //
            // lblRoad
            //
            this.lblRoad.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRoad.Location = new System.Drawing.Point(15, 230);
            this.lblRoad.Name = "lblRoad";
            this.lblRoad.Size = new System.Drawing.Size(300, 25);
            this.lblRoad.TabIndex = 6;
            this.lblRoad.Text = "Дорога:";
            //
            // lblLook
            //
            this.lblLook.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLook.Location = new System.Drawing.Point(15, 258);
            this.lblLook.Name = "lblLook";
            this.lblLook.Size = new System.Drawing.Size(950, 25);
            this.lblLook.TabIndex = 7;
            this.lblLook.Text = "Вигляд:";
            //
            // lblSpeed
            //
            this.lblSpeed.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSpeed.Location = new System.Drawing.Point(15, 286);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(600, 25);
            this.lblSpeed.TabIndex = 8;
            this.lblSpeed.Text = "Швидкість:";
            //
            // lblDistance
            //
            this.lblDistance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDistance.Location = new System.Drawing.Point(640, 230);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(325, 25);
            this.lblDistance.TabIndex = 9;
            this.lblDistance.Text = "Пройдено:";
            //
            // lblLog
            //
            this.lblLog.AutoSize = true;
            this.lblLog.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLog.Location = new System.Drawing.Point(15, 320);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(300, 19);
            this.lblLog.TabIndex = 10;
            this.lblLog.Text = "Журнал викликів (адаптер → адаптований клас):";
            //
            // lstLog
            //
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.ItemHeight = 15;
            this.lstLog.Location = new System.Drawing.Point(15, 343);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(950, 214);
            this.lstLog.TabIndex = 11;
            //
            // timerMove
            //
            this.timerMove.Interval = 125;
            this.timerMove.Tick += new System.EventHandler(this.timerMove_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 572);
            this.Controls.Add(this.track);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStep);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.progressTrip);
            this.Controls.Add(this.lblRoad);
            this.Controls.Add(this.lblLook);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.lblDistance);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.lstLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Транспорт-трансформер (патерн Адаптер)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private TransformerGame.App.TrackPanel track;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStep;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ProgressBar progressTrip;
        private System.Windows.Forms.Label lblRoad;
        private System.Windows.Forms.Label lblLook;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Timer timerMove;
    }
}
