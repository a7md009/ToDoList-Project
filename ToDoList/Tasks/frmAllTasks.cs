using System;
using System.Collections;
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
    public partial class frmAllTasks : Form
    {
        private static DataTable _dtAllTaskInfo = clsTask.GetAllTask();

        private DataTable _dtTaskInfo = _dtAllTaskInfo.DefaultView.ToTable(false, "TaskID", "TaskName",
            "CategoryName", "StartDate", "DeadLine", "Description", "IsCompleted");

        public frmAllTasks()
        {
            InitializeComponent();
        }

        clsTask _Task;

        private void _RefreshTasklList()
        {
            _dtAllTaskInfo = clsTask.GetAllTask();
            _dtTaskInfo = _dtAllTaskInfo.DefaultView.ToTable(false, "TaskID", "TaskName",
             "CategoryName", "StartDate", "DeadLine", "Description", "IsCompleted");
            dgvAllTasks.DataSource = _dtTaskInfo;
            lblRecordsCount.Text = dgvAllTasks.Rows.Count.ToString();

        }

        private void _LoadStudentInfoTable()
        {
            dgvAllTasks.DataSource = _dtTaskInfo;
            lblRecordsCount.Text = dgvAllTasks.Rows.Count.ToString();

            if (dgvAllTasks.Rows.Count > 0)
            {
                dgvAllTasks.Columns[0].HeaderText = "TaskID";
                dgvAllTasks.Columns[0].Width = 110;

                dgvAllTasks.Columns[1].HeaderText = "Task Name";
                dgvAllTasks.Columns[1].Width = 110;

                dgvAllTasks.Columns[2].HeaderText = "Category Name";
                dgvAllTasks.Columns[2].Width = 110;

                dgvAllTasks.Columns[3].HeaderText = "StartDate";
                dgvAllTasks.Columns[3].Width = 110;

                dgvAllTasks.Columns[4].HeaderText = "DeadLine";
                dgvAllTasks.Columns[4].Width = 110;

                dgvAllTasks.Columns[5].HeaderText = "Description";
                dgvAllTasks.Columns[5].Width = 110;

                dgvAllTasks.Columns[6].HeaderText = "IsCompleted";
                dgvAllTasks.Columns[6].Width = 110;

            }
        }


        private void frmAllTasks_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }

        private void btnAddNewTask_Click(object sender, EventArgs e)
        {
            frmAddUpdateTask frm = new frmAddUpdateTask();
            frm.ShowDialog();

            _RefreshTasklList();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TaskID = (int)dgvAllTasks.CurrentRow.Cells[0].Value;

            frmAddUpdateTask frm = new frmAddUpdateTask(TaskID);
            frm.ShowDialog();

            _RefreshTasklList();
        }

        private void completeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TaskID = (int)dgvAllTasks.CurrentRow.Cells[0].Value;

            _Task = clsTask.Find(TaskID);

            if (_Task.IsCompleted)
            {
                MessageBox.Show("Task Have already Been Checked Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else if (clsTask.SetIsCompleted(TaskID))
            {
                MessageBox.Show("Task Have Been Done Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Some Error Has Occured.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            _RefreshTasklList();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TaskID = (int)dgvAllTasks.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete Task [" +
                dgvAllTasks.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsTask.DeleteTask(TaskID))
                {
                    MessageBox.Show("Task Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Some Error Has Occured.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            _RefreshTasklList();

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TaskID = (int)dgvAllTasks.CurrentRow.Cells[0].Value;

            frmTaskInfo frm = new frmTaskInfo(TaskID);
            frm.ShowDialog();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "TaskName";
            string searchText = txtSearch.Text.Trim().Replace("'", "''"); // تجنب الأخطاء الناتجة عن الفاصلة المفردة

            if (_dtTaskInfo != null)
                _dtTaskInfo.DefaultView.RowFilter = $"[{FilterColumn}] LIKE '%{searchText}%'";

            // تحديث العد الصحيح لكل جدول
            lblRecordsCount.Text = dgvAllTasks.Rows.Count.ToString();

        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            txtSearch.Text = "Task Name"; 
            txtSearch.ForeColor = Color.Gray; 
        }
    }
}
