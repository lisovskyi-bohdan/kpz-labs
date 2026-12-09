using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LaptopBuilder.Library;

namespace LaptopBuilder.App
{
    public partial class MainForm : Form
    {
        private LaptopShop shop = new LaptopShop();
        private LaptopDirector director = new LaptopDirector(new OfficeLaptopBuilder());
        private ILaptopBuilder builder;
        private List<BuildStep> steps;
        private int stepIndex;

        public MainForm()
        {
            InitializeComponent();
            cmbType.Items.AddRange(LaptopShop.Types);
            cmbType.SelectedIndex = 0;
            SetButtons(false);
        }

        // Почати нове збирання: обрати будівельника і отримати від розпорядника список кроків
        private void btnStart_Click(object sender, EventArgs e)
        {
            StartBuild();
        }

        private void StartBuild()
        {
            timerAuto.Stop();
            builder = LaptopShop.CreateBuilder(cmbType.SelectedItem.ToString());
            director.SetBuilder(builder);
            steps = director.GetSteps(rbFull.Checked);
            stepIndex = 0;

            lstSteps.Items.Clear();
            foreach (BuildStep step in steps)
                lstSteps.Items.Add("      " + step.Name);

            progressBar.Maximum = steps.Count;
            progressBar.Value = 0;
            txtLaptop.Text = "";
            lblStatus.Text = $"Будівельник: {builder.GetType().Name}. Кроків: {steps.Count}";
            SetButtons(true);
        }

        // Виконати один крок збирання
        private void btnNext_Click(object sender, EventArgs e)
        {
            DoNextStep();
        }

        private void DoNextStep()
        {
            if (steps == null || stepIndex >= steps.Count)
                return;

            BuildStep step = steps[stepIndex];
            step.Execute();

            lstSteps.Items[stepIndex] = "✔   " + step.Name;
            lstSteps.SelectedIndex = stepIndex;
            stepIndex++;
            progressBar.Value = stepIndex;
            txtLaptop.Text = builder.GetResult().ShowInfo();
            lblStatus.Text = $"Виконано крок {stepIndex} з {steps.Count}: {step.Name}";

            if (stepIndex == steps.Count)
            {
                timerAuto.Stop();
                SetButtons(false);
                lblStatus.Text = $"Ноутбук зібрано! Ціна: {builder.GetResult().Price:N0} грн";
            }
        }

        // Автоматичне виконання кроків з паузою в 1 секунду
        private void btnAuto_Click(object sender, EventArgs e)
        {
            if (steps == null || stepIndex >= steps.Count)
                StartBuild();
            btnNext.Enabled = false;
            btnAuto.Enabled = false;
            timerAuto.Start();
        }

        private void timerAuto_Tick(object sender, EventArgs e)
        {
            DoNextStep();
        }

        // Збирання одразу через клієнта LaptopShop (розпорядник виконує всі кроки за один виклик)
        private void btnInstant_Click(object sender, EventArgs e)
        {
            timerAuto.Stop();
            string type = cmbType.SelectedItem.ToString();
            Laptop laptop = shop.OrderLaptop(type, rbFull.Checked);

            steps = null;
            lstSteps.Items.Clear();
            lstSteps.Items.Add(rbFull.Checked
                ? "Розпорядник виконав BuildFull() - усі 8 кроків за один виклик"
                : "Розпорядник виконав BuildWithoutOs() - 7 кроків за один виклик");
            progressBar.Value = 0;
            txtLaptop.Text = laptop.ShowInfo();
            lblStatus.Text = $"Ноутбук зібрано одразу! Ціна: {laptop.Price:N0} грн";
            SetButtons(false);
        }

        private void SetButtons(bool building)
        {
            btnNext.Enabled = building;
            btnAuto.Enabled = true;
        }
    }
}
