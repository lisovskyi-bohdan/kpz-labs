using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using FileProxy.Library;

namespace FileProxy.App
{
    // Клієнт: працює з файлами лише через інтерфейс IFileStorage
    // і не знає, звертається він до замісника чи до реального сховища
    public partial class MainForm : Form
    {
        private readonly string folder = Path.Combine(AppContext.BaseDirectory, "Files");
        private readonly FileStorageProxy proxy;
        private FileStorage direct;
        private IFileStorage storage;
        private bool suppressOpen;

        public MainForm()
        {
            InitializeComponent();

            proxy = new FileStorageProxy(folder, UserRole.Guest, AddLog);
            storage = proxy;

            cmbRole.Items.AddRange(new object[] { "Гість", "Користувач", "Адміністратор" });
            cmbRole.SelectedIndex = 0;
            UpdateStats();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            proxy.Role = (UserRole)cmbRole.SelectedIndex;
            UpdateStats();
        }

        private void rbMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDirect.Checked)
            {
                if (direct == null)
                    direct = new FileStorage(folder, AddLog);
                storage = direct;
                AddLog("Режим: робота напряму з FileStorage (без перевірок і кешу)");
            }
            else
            {
                storage = proxy;
                AddLog("Режим: робота через FileStorageProxy");
            }
            cmbRole.Enabled = rbProxy.Checked;
            UpdateStats();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Execute(() => RefreshFiles(null));
        }

        private void lstFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressOpen || lstFiles.SelectedItem == null)
                return;

            string name = lstFiles.SelectedItem.ToString();
            Execute(() =>
            {
                txtContent.Text = storage.ReadFile(name);
                txtName.Text = name;
            });
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            suppressOpen = true;
            lstFiles.ClearSelected();
            suppressOpen = false;
            txtName.Text = "новий файл.txt";
            txtContent.Clear();
            txtName.Focus();
            txtName.SelectAll();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            Execute(() =>
            {
                storage.WriteFile(name, txtContent.Text);
                RefreshFiles(name);
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string name = lstFiles.SelectedItem != null ? lstFiles.SelectedItem.ToString() : txtName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Оберіть файл у списку.", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Видалити файл «" + name + "»?", "Видалення",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Execute(() =>
            {
                storage.DeleteFile(name);
                txtName.Clear();
                txtContent.Clear();
                RefreshFiles(null);
            });
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(folder))
            {
                MessageBox.Show("Папку ще не створено: реальний об'єкт FileStorage створюється при першому зверненні. " +
                                "Натисніть «Оновити список».", "Папка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Process.Start("explorer.exe", folder);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
        }

        private void RefreshFiles(string selectName)
        {
            suppressOpen = true;
            try
            {
                lstFiles.Items.Clear();
                foreach (string name in storage.GetFiles())
                    lstFiles.Items.Add(name);
                if (selectName != null && lstFiles.Items.Contains(selectName))
                    lstFiles.SelectedItem = selectName;
            }
            finally
            {
                suppressOpen = false;
            }
        }

        // Виконання операції з обробкою відмов, які формує проксі
        private void Execute(Action action)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                action();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Доступ заборонено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка перевірки даних", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                UpdateStats();
            }
        }

        private void UpdateStats()
        {
            lblRealCreated.Text = "Реальний об'єкт створено: " + (proxy.IsRealCreated ? "так" : "ні");
            lblDiskReads.Text = "Читань з диска: " + proxy.DiskReads;
            lblCacheHits.Text = "Читань з кешу: " + proxy.CacheHits;
            lblDenied.Text = "Заблоковано замісником: " + proxy.DeniedCount;
        }

        private void AddLog(string message)
        {
            lstLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }
    }
}
