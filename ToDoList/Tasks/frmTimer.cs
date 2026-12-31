using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoListBussinessLayer;

namespace ToDoList.Tasks
{
    public partial class frmTimer : Form
    {
        private int TotalSeconds;

        public frmTimer()
        {
            InitializeComponent();
        }

        private void frmTimer_Load(object sender, EventArgs e)
        {
            _FillTaskNamesInComboBox();

            btnStop.Enabled = false;

            for (int i = 0; i <= 60; i++)
            {
                this.cbMinutes.Items.Add(i.ToString());
                this.cbSeconds.Items.Add(i.ToString());
            }


            this.cbMinutes.SelectedIndex = 60;
            this.cbSeconds.SelectedIndex = 60;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnStop.Enabled = true;

            int Minutes = int.Parse(this.cbMinutes.SelectedItem.ToString());
            int Seconds = int.Parse(this.cbSeconds.SelectedItem.ToString());

            TotalSeconds = (Minutes * 60) + Seconds;

            tbTimer.Enabled = true;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = true;
            btnStop.Enabled = false;

            this.tbTimer.Stop();
        }

        private void tbTimer_Tick(object sender, EventArgs e)
        {
            if (TotalSeconds > 0)
            {
                TotalSeconds--;

                int minutes = TotalSeconds / 60;
                int seconds = TotalSeconds - (minutes * 60);

                lblClock.Text = minutes.ToString() + ":" + seconds.ToString();
            }
            else
            {
                this.tbTimer.Stop();
                MessageBox.Show("Time's up!");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.cbMinutes.SelectedIndex = 60;
            this.cbSeconds.SelectedIndex = 60;
        }

        private void _FillTaskNamesInComboBox()
        {

            DataTable dtTaskNames = clsTask.GetAllTaskNames();

            foreach (DataRow row in dtTaskNames.Rows)
            {
                cbTaskNames.Items.Add(row["TaskName"].ToString());
            }

        }
    }
}
