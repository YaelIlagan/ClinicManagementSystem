using ClinicManagementSystem.Queries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ClinicManagementSystem
{
    public partial class ucDashboard : UserControl
    {
        public ucDashboard()
        {
            InitializeComponent();

            dataGridViewDashboardActivityList.AutoGenerateColumns = false;
        }

        private Panel? barGraphHost;

        private void ucDashboard_Load(object? sender, EventArgs e)
        {
            LoadDashboard();
        }

        // The page is created again every time you open it, so the numbers are always fresh.
        private void LoadDashboard()
        {
            try
            {
                lblTotalPatients.Text = DashboardQuery.GetTotalPatients().ToString("D2");
                lblTotalDoctors.Text = DashboardQuery.GetTotalDoctors().ToString("D2");
                lblTodayAppointments.Text = DashboardQuery.GetTodayAppointmentCount().ToString("D2");
                lblTotalMedicalRecords.Text = DashboardQuery.GetTotalMedicalRecords().ToString("D2");

                ShowRecentActivities(DashboardQuery.GetRecentActivities(10));

                ShowPatientsPerDoctor(DashboardQuery.GetPatientsPerDoctor());
                ShowDoctorsPerSpecialization(DashboardQuery.GetDoctorsPerSpecialization());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Dashboard",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // One row per action: activity ("Patient record added"), subject ("Maria Santos"), time_ago ("5 min ago")
        private void ShowRecentActivities(DataTable table)
        {
            table.Columns.Add("time_ago", typeof(string));
            foreach (DataRow row in table.Rows)
                row["time_ago"] = TimeAgo(Convert.ToInt32(row["minutes_ago"]));

            dataGridViewDashboardActivityList.AutoGenerateColumns = false;
            dataGridViewDashboardActivityList.DataSource = table;
            dataGridViewDashboardActivityList.ClearSelection();
        }

        private static string TimeAgo(int minutes)
        {
            if (minutes < 1) return "just now";
            if (minutes < 60) return minutes + " min ago";

            int hours = minutes / 60;
            if (hours < 24) return hours + (hours == 1 ? " hr ago" : " hrs ago");

            int days = hours / 24;
            return days + (days == 1 ? " day ago" : " days ago");
        }

        // Bar graph: patients per doctor
        private void ShowPatientsPerDoctor(DataTable table)
        {
            Series series = ucDashboardBarGraph.Series["Patient"];
            series.Points.Clear();
            series.IsValueShownAsLabel = true;
            series.LegendText = "Patients";
            series.IsXValueIndexed = true;

            // A bar chart draws the first point at the bottom,
            // so add them backwards to get the doctor with the most patients on top.
            int max = 0;
            for (int i = table.Rows.Count - 1; i >= 0; i--)
            {
                int total = Convert.ToInt32(table.Rows[i]["total"]);

                // Give every bar its own number (1, 2, 3...) as its position,
                // then show the doctor's name as the label. Without a position of
                // its own, every bar is drawn on top of the others.
                int index = series.Points.AddXY(series.Points.Count + 1, total);
                series.Points[index].AxisLabel = table.Rows[i]["doctor_name"].ToString();

                if (total > max) max = total;
            }

            // Give every doctor about 28 pixels; scroll if they do not all fit.
            if (barGraphHost != null)
            {
                int needed = table.Rows.Count * 28 + 90; // + title, legend, axis
                bool scrolls = needed > barGraphHost.Height;
                int width = barGraphHost.Width - (scrolls ? SystemInformation.VerticalScrollBarWidth : 0);
                ucDashboardBarGraph.Size = new Size(width, Math.Max(barGraphHost.Height, needed));
            }

            ChartArea area = ucDashboardBarGraph.ChartAreas[0];
            area.AxisX.Interval = 1;                // show every doctor name
            area.AxisY.Minimum = 0;
            area.AxisY.Interval = max <= 5 ? 1 : 0; // whole numbers for small counts (0 = automatic)

            if (ucDashboardBarGraph.Titles.Count == 0)
                ucDashboardBarGraph.Titles.Add("Patients per Doctor");
        }

        // Pie chart: doctors per specialization
        private void ShowDoctorsPerSpecialization(DataTable table)
        {
            Series series = ucDashboardPieChart.Series[0];
            series.Points.Clear();
            series.IsValueShownAsLabel = true;
            series.LegendText = "#VALX";

            foreach (DataRow row in table.Rows)
                series.Points.AddXY(row["specialization"].ToString(), Convert.ToInt32(row["total"]));

            if (ucDashboardPieChart.Titles.Count == 0)
                ucDashboardPieChart.Titles.Add("Doctors per Specialization");
        }
    }
}
