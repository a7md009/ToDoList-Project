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

namespace ToDoList
{
    public partial class frmTaskInfo : Form
    {
        private int _TaskID = -1;
        private clsTask _Task;

        public frmTaskInfo(int TaskID)
        {
            InitializeComponent();

            _TaskID = TaskID;
        }

        public void LoadTaskInfo(int TaskID)
        {

            _Task = clsTask.Find(_TaskID);

            if(_Task == null)
            {
               // ResetTaskInfo();

                MessageBox.Show("No Task with TaskID = " + TaskID.ToString(), "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillTaskInfo();
        }

        private void _FillTaskInfo()
        {
            _TaskID = _Task.TaskID;

            lblTaskID.Text = _Task.TaskID.ToString();
            lblTaskName.Text = _Task.TaskName;
            lblCategoty.Text = clsCategory.GetCategoryName(_TaskID);
            lblStartDate.Text = _Task.StartDate.ToString();
            lblDeadline.Text = _Task.DeadLine.ToString();
            lblDescription.Text = string.IsNullOrWhiteSpace(_Task?.Description)
                                   ? "No Description was Added"
                                   : _Task.Description;
            lblIsCompleted.Text = _Task.IsCompleted ? "Completed" : "Not Completed";

        }

        private void frmTaskInfo_Load(object sender, EventArgs e)
        {
            LoadTaskInfo(_TaskID);
        }

        private void llUpdateTask_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdateTask frm = new frmAddUpdateTask(_TaskID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
