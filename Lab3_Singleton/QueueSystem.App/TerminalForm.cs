using System;
using System.Windows.Forms;
using QueueSystem.Library;

namespace QueueSystem.App
{
    // Термінал, на якому клієнт обирає послугу та отримує талон
    public partial class TerminalForm : Form
    {
        private QueueManager queue;

        public TerminalForm()
        {
            InitializeComponent();
            queue = new QueueManager();
            cmbService.Items.AddRange(QueueManager.ServiceTypes);
            cmbService.SelectedIndex = 0;
            lblSingletons.Text = SingletonInfo.Describe();
            RefreshWaiting();
        }

        private void btnGetTicket_Click(object sender, EventArgs e)
        {
            Ticket ticket = queue.CreateTicket(cmbService.SelectedItem.ToString());
            lblTicket.Text = $"Ваш талон: {ticket.Number}";
            RefreshWaiting();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshWaiting();
        }

        private void RefreshWaiting()
        {
            lstWaiting.Items.Clear();
            foreach (Ticket t in queue.GetWaiting())
                lstWaiting.Items.Add($"{t.Number}   {t.ServiceType}   {t.CreatedAt:HH:mm:ss}");
        }
    }
}
