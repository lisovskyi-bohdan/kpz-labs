using System;
using System.Windows.Forms;
using QueueSystem.Library;

namespace QueueSystem.App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Logger.GetInstance().Log("Програму запущено");
            DbManager.GetInstance().Connect();
            lblSingletons.Text = SingletonInfo.Describe();
        }

        private void btnTerminal_Click(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Головне меню: відкрито термінал видачі талонів");
            new TerminalForm().Show();
        }

        private void btnOperator_Click(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Головне меню: відкрито вікно оператора");
            new OperatorForm().Show();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Головне меню: відкрито журнал дій");
            new LogForm().Show();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DbManager.GetInstance().Disconnect();
            Logger.GetInstance().Log("Програму закрито");
        }
    }
}
