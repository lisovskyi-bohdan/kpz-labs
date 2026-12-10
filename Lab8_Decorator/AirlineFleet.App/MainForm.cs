using System;
using System.Windows.Forms;
using AirlineFleet.Library;

namespace AirlineFleet.App
{
    public partial class MainForm : Form
    {
        private readonly PlaneConfigurator configurator = new PlaneConfigurator();
        private readonly Airline airline = new Airline();
        private Airplane currentPlane;

        public MainForm()
        {
            InitializeComponent();
            cmbModel.Items.AddRange(PlaneConfigurator.Models);
            cmbModel.SelectedIndex = 0;
            RefreshOptionLists();
            UpdateFleetTotal();
        }

        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            configurator.SetModel(cmbModel.SelectedItem.ToString());
            UpdateView();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (lstOptions.SelectedItem == null)
            {
                MessageBox.Show("Оберіть опцію у списку доступних.", "Декоратор",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            configurator.AddOption(lstOptions.SelectedItem.ToString());
            RefreshOptionLists();
        }

        private void lstOptions_DoubleClick(object sender, EventArgs e)
        {
            btnApply_Click(sender, e);
        }

        private void btnRemoveLast_Click(object sender, EventArgs e)
        {
            configurator.RemoveLast();
            RefreshOptionLists();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            configurator.Reset();
            RefreshOptionLists();
        }

        private void btnAddToFleet_Click(object sender, EventArgs e)
        {
            Airplane plane = configurator.Build();
            airline.AddToFleet(plane);

            ListViewItem item = new ListViewItem(airline.Fleet.Count.ToString());
            item.SubItems.Add(plane.GetDescription());
            item.SubItems.Add(plane.GetSeats().ToString());
            item.SubItems.Add(plane.GetRangeKm().ToString("N0"));
            item.SubItems.Add(plane.GetPrice().ToString("0.00"));
            lvFleet.Items.Add(item);
            UpdateFleetTotal();
        }

        private void btnClearFleet_Click(object sender, EventArgs e)
        {
            airline.Clear();
            lvFleet.Items.Clear();
            UpdateFleetTotal();
        }

        // Список доступних опцій містить лише ті, що ще не застосовані
        private void RefreshOptionLists()
        {
            lstOptions.Items.Clear();
            foreach (string option in PlaneConfigurator.Options)
            {
                if (!Contains(configurator.Applied, option))
                    lstOptions.Items.Add(option);
            }

            lstApplied.Items.Clear();
            for (int i = 0; i < configurator.Applied.Count; i++)
            {
                lstApplied.Items.Add((i + 1) + ". " + configurator.Applied[i]);
            }

            btnApply.Enabled = lstOptions.Items.Count > 0;
            btnRemoveLast.Enabled = btnReset.Enabled = configurator.Applied.Count > 0;
            UpdateView();
        }

        private void UpdateView()
        {
            currentPlane = configurator.Build();
            airplanePanel.Plane = currentPlane;
            airplanePanel.Invalidate();

            lblDescription.Text = currentPlane.GetDescription();
            lblSeats.Text = "Місць: " + currentPlane.GetSeats();
            lblRange.Text = "Дальність: " + currentPlane.GetRangeKm().ToString("N0") + " км";
            lblPrice.Text = "Ціна: " + currentPlane.GetPrice().ToString("0.00") + " млн $";
            txtChain.Text = configurator.GetChain();
        }

        private void UpdateFleetTotal()
        {
            lblFleetTotal.Text = "Літаків у флоті: " + airline.Fleet.Count + Environment.NewLine +
                                 "Усього місць: " + airline.TotalSeats() + Environment.NewLine +
                                 "Вартість: " + airline.TotalPrice().ToString("0.00") + " млн $";
        }

        private static bool Contains(System.Collections.Generic.IReadOnlyList<string> list, string value)
        {
            foreach (string s in list)
            {
                if (s == value)
                    return true;
            }
            return false;
        }
    }
}
