using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Autobahn.Library;

namespace Autobahn.App
{
    public partial class MainForm : Form
    {
        private Highway highway = new Highway();
        private int ticks;

        public MainForm()
        {
            InitializeComponent();
            foreach (string model in CarTypeFactory.Models)
                chkModels.Items.Add(model, true);
            highwayPanel.Highway = highway;
            highway.RoadWidth = highwayPanel.Width;
            UpdateStats();
            timerMove.Start();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            List<string> models = new List<string>();
            foreach (object item in chkModels.CheckedItems)
                models.Add(item.ToString());
            if (models.Count == 0)
            {
                MessageBox.Show("Оберіть хоча б одну модель машини.", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            highway.AddCars((int)nudCount.Value, models);
            UpdateStats();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            highway.Clear();
            highwayPanel.Invalidate();
            UpdateStats();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (timerMove.Enabled)
            {
                timerMove.Stop();
                btnPause.Text = "Продовжити";
            }
            else
            {
                timerMove.Start();
                btnPause.Text = "Пауза";
            }
        }

        private void timerMove_Tick(object sender, EventArgs e)
        {
            highway.RoadWidth = highwayPanel.Width;
            highway.Update(timerMove.Interval / 1000f);
            highwayPanel.Invalidate();
            ticks++;
            if (ticks % 10 == 0)
                UpdateStats();
        }

        private void UpdateStats()
        {
            long with = highway.MemoryWithFlyweight();
            long without = highway.MemoryWithoutFlyweight();

            lblCars.Text = $"Машин на автобані (об'єктів Car): {highway.CarCount}";
            lblTypes.Text = $"Об'єктів CarType (легковаговиків): {highway.Factory.Count}";
            lblMemFly.Text = $"Пам'ять з легковаговиком: {with / 1024.0:N1} КБ";
            lblMemNoFly.Text = $"Пам'ять без патерну: {without / 1024.0:N1} КБ";

            lstUsage.Items.Clear();
            foreach (CarType t in highway.Factory.GetAll())
                lstUsage.Items.Add($"{t.Name,-11} {t.MaxSpeedKmh,3} км/год   спільний об'єкт для {highway.CountUsage(t)} машин");
        }
    }
}
