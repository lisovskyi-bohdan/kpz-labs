using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LaptopStore.Library;

namespace LaptopStore.App
{
    public partial class MainForm : Form
    {
        private LaptopShop shop = new LaptopShop();
        private DeviceCatalog catalog = new DeviceCatalog();

        public MainForm()
        {
            InitializeComponent();
            cmbType.Items.AddRange(LaptopShop.Types);
            cmbType.SelectedIndex = 0;
            cmbRam.Items.AddRange(new object[] { "8 ГБ DDR4", "16 ГБ DDR5", "32 ГБ DDR5", "64 ГБ DDR5" });
            cmbRam.SelectedIndex = 2;
            UpdateButtons();
        }

        // 1. Будівельник збирає новий ноутбук-прототип
        private void btnBuild_Click(object sender, EventArgs e)
        {
            Laptop laptop = shop.OrderLaptop(cmbType.SelectedItem.ToString(), rbFull.Checked);
            catalog.Add(laptop);
            RefreshList(catalog.Count - 1);
            lblStatus.Text = $"Будівельник зібрав прототип {laptop.SerialNumber}";
        }

        // 2. Прототип: створити потрібну кількість копій обраного об'єкта
        private void btnClone_Click(object sender, EventArgs e)
        {
            int index = lstDevices.SelectedIndex;
            if (index < 0)
                return;

            int count = (int)nudCount.Value;
            List<Device> copies = catalog.CloneItem(index, count);
            RefreshList(index);
            lblStatus.Text = $"Створено копій: {copies.Count} з об'єкта {catalog.Get(index).SerialNumber}";
        }

        // 3. Зміни в одному об'єкті не впливають на інші (копії незалежні)
        private void btnSetRam_Click(object sender, EventArgs e)
        {
            Laptop laptop = GetSelectedLaptop();
            if (laptop == null)
                return;
            laptop.Ram = cmbRam.SelectedItem.ToString();
            ShowSelected();
            lblStatus.Text = $"У {laptop.SerialNumber} змінено ОЗП. Інші об'єкти не змінились";
        }

        private void btnAddAccessory_Click(object sender, EventArgs e)
        {
            Laptop laptop = GetSelectedLaptop();
            string text = txtAccessory.Text.Trim();
            if (laptop == null || text == "")
                return;
            laptop.Accessories.Add(text);
            txtAccessory.Clear();
            ShowSelected();
            lblStatus.Text = $"До {laptop.SerialNumber} додано аксесуар. Інші об'єкти не змінились";
        }

        private void lstDevices_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelected();
            UpdateButtons();
        }

        private Laptop GetSelectedLaptop()
        {
            int index = lstDevices.SelectedIndex;
            if (index < 0)
                return null;
            return catalog.Get(index) as Laptop;
        }

        private void ShowSelected()
        {
            int index = lstDevices.SelectedIndex;
            txtInfo.Text = index < 0 ? "" : catalog.Get(index).ShowInfo();
        }

        private void RefreshList(int selectIndex)
        {
            lstDevices.Items.Clear();
            foreach (Device d in catalog.GetAll())
            {
                string origin = d.ClonedFrom == "-" ? "прототип" : "копія " + d.ClonedFrom;
                lstDevices.Items.Add($"{d.SerialNumber}   {d.Type}   ({origin})");
            }
            lblCount.Text = $"Усього об'єктів: {catalog.Count}";
            if (selectIndex >= 0 && selectIndex < lstDevices.Items.Count)
                lstDevices.SelectedIndex = selectIndex;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool selected = lstDevices.SelectedIndex >= 0;
            btnClone.Enabled = selected;
            btnSetRam.Enabled = selected;
            btnAddAccessory.Enabled = selected;
        }
    }
}
