using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kollok
{
    public partial class Form1 : Form
    {
        List<RentalPoint> points = new List<RentalPoint>();
        string fileName = "data.txt";
        public Form1()
        {
            InitializeComponent();
            dgvPoints.AutoGenerateColumns = true;
            dgvScooters.AutoGenerateColumns = true;
            dgvResult.AutoGenerateColumns = true;
            LoadTestData();
            RefreshPoints();
        }
        private void LoadTestData()
        {
            RentalPoint p1 = new RentalPoint("Центральный парк");
            p1.AddScooter(new Scooter("Xiaomi Pro", "75%", ScooterType.Electric, 5));
            p1.AddScooter(new Scooter("Razor A5", "100%", ScooterType.Mechanical, 3));

            RentalPoint p2 = new RentalPoint("Набережная");
            p2.AddScooter(new Scooter("Ninebot Max", "50%", ScooterType.Electric, 8));
            p2.AddScooter(new Scooter("Micro Mini", "100%", ScooterType.Kids, 4));
            p2.AddScooter(new Scooter("Tech Team", "75%", ScooterType.Sport, 2));

            points.Add(p1);
            points.Add(p2);
        }

        private void RefreshPoints()
        {
            dgvPoints.DataSource = null;
            dgvPoints.DataSource = points;
        }

        private void dgvScooters_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvResult_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void txtCharge_Click(object sender, EventArgs e)
        {

        }

        private void btnQuery1_Click(object sender, EventArgs e)
        {

        }

        private void btnQuerty2_Click(object sender, EventArgs e)
        {

        }

        private void btnQuery3_Click(object sender, EventArgs e)
        {

        }

        private void dgvPoints_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPoints.CurrentRow != null)
            {
                RentalPoint selected = (RentalPoint)dgvPoints.CurrentRow.DataBoundItem;
                if (selected != null)
                {
                    dgvScooters.DataSource = null;
                    dgvScooters.DataSource = selected.Scooters;
                }
            }
        }
    }
}
