using System;
using System.Windows.Forms;
using TransformerGame.Library;

namespace TransformerGame.App
{
    public partial class MainForm : Form
    {
        private const double StepKm = 0.125;      // відстань одного руху
        private const double TimeScale = 30;      // у скільки разів швидше реального часу

        private Transformer transformer;
        private double positionKm;

        public MainForm()
        {
            InitializeComponent();
            ResetTrip();
        }

        private void ResetTrip()
        {
            timerMove.Stop();
            transformer = new Transformer("Трансформер");
            positionKm = 0;
            lstLog.Items.Clear();
            AddLog(transformer.ChangeRoad(TrackPanel.RoadAt(0)));
            UpdateView();
        }

        // Один рух трансформера на StepKm кілометрів
        private void DoStep()
        {
            if (positionKm >= TrackPanel.TotalKm)
            {
                timerMove.Stop();
                return;
            }

            // Якщо почалась інша ділянка - трансформер змінює вигляд (підставляється інший адаптер)
            RoadType road = TrackPanel.RoadAt(positionKm);
            if (road != transformer.Road)
                AddLog(transformer.ChangeRoad(road));

            double step = Math.Min(StepKm, TrackPanel.TotalKm - positionKm);
            string adapterName = transformer.Transport.GetType().Name;
            string result = transformer.Move(step);
            positionKm += step;
            AddLog($"   {adapterName}.Move({step:F3} км)  →  {result}");

            // Час між кроками залежить від швидкості поточного транспорту
            double hours = StepKm / transformer.Transport.GetSpeed();
            timerMove.Interval = Math.Max(30, (int)(hours * 3600 * 1000 / TimeScale));

            if (positionKm >= TrackPanel.TotalKm)
            {
                timerMove.Stop();
                AddLog("Фініш! Трансформер пройшов усі 8 км траси.");
            }
            UpdateView();
        }

        private void UpdateView()
        {
            track.PositionKm = positionKm;
            track.Road = transformer.Road;
            track.Invalidate();

            lblRoad.Text = "Дорога: " + Transformer.RoadName(transformer.Road);
            lblLook.Text = "Вигляд: " + transformer.Transport.GetLook();
            lblSpeed.Text = $"Швидкість: {transformer.Transport.GetSpeed():F1} км/год  ({transformer.Transport.GetType().Name})";
            lblDistance.Text = $"Пройдено: {positionKm:F2} з {TrackPanel.TotalKm} км";
            progressTrip.Value = (int)(positionKm / TrackPanel.TotalKm * 100);
        }

        private void AddLog(string text)
        {
            lstLog.Items.Add(text);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            if (positionKm >= TrackPanel.TotalKm)
                ResetTrip();
            timerMove.Start();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            timerMove.Stop();
        }

        private void btnStep_Click(object sender, EventArgs e)
        {
            timerMove.Stop();
            DoStep();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetTrip();
        }

        private void timerMove_Tick(object sender, EventArgs e)
        {
            DoStep();
        }
    }
}
