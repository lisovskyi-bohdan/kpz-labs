using System;
using System.IO;
using System.Windows.Forms;
using QueueSystem.Library;

namespace QueueSystem.App
{
    // Перегляд журналу дій. Файл читається через той самий DocumentSaver,
    // через який Logger записує журнал
    public partial class LogForm : Form
    {
        private DocumentSaver saver;
        private Logger logger;

        public LogForm()
        {
            InitializeComponent();
            saver = DocumentSaver.GetInstance();
            logger = Logger.GetInstance();
            lblPath.Text = "Файл: " + Path.Combine(saver.RepositoryPath, logger.LogFileName);
            lblSingletons.Text = SingletonInfo.Describe();
            LoadLog();
        }

        private void LoadLog()
        {
            string text = saver.Load(logger.LogFileName);
            if (text != txtLog.Text)
            {
                txtLog.Text = text;
                txtLog.SelectionStart = txtLog.TextLength;
                txtLog.ScrollToCaret();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLog();
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            LoadLog();
        }
    }
}
