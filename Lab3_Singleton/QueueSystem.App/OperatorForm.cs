using System;
using System.Windows.Forms;
using QueueSystem.Library;

namespace QueueSystem.App
{
    // Робоче місце оператора: виклик наступного клієнта та завершення обслуговування
    public partial class OperatorForm : Form
    {
        private static int nextWindow = 1;   // кожна нова форма отримує наступний номер вікна

        private QueueManager queue;
        private Ticket current;

        public OperatorForm()
        {
            InitializeComponent();
            queue = new QueueManager();
            cmbService.Items.AddRange(QueueManager.ServiceTypes);
            cmbService.SelectedIndex = 0;
            nudWindow.Value = Math.Min(nextWindow, (int)nudWindow.Maximum);
            nextWindow++;
            Text = $"Вікно оператора № {nudWindow.Value}";
            lblSingletons.Text = SingletonInfo.Describe();
        }

        private void btnCallNext_Click(object sender, EventArgs e)
        {
            if (current != null)
            {
                MessageBox.Show("Спочатку завершіть обслуговування поточного клієнта.", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            current = queue.CallNext((int)nudWindow.Value, cmbService.SelectedItem.ToString());
            if (current == null)
                lblCurrent.Text = "Черга порожня";
            else
                lblCurrent.Text = $"Обслуговується: {current.Number}";
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (current == null)
                return;
            queue.CompleteService(current);
            lblCurrent.Text = $"Талон {current.Number} обслуговано. Вікно вільне";
            current = null;
        }

        private void nudWindow_ValueChanged(object sender, EventArgs e)
        {
            Text = $"Вікно оператора № {nudWindow.Value}";
        }
    }
}
