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
    public partial class frmCompletedTasks : Form
    {
        public frmCompletedTasks()
        {
            InitializeComponent();
        }

        private static DataTable _dtAllCompletedTaskInfo = clsTask.GetAllCompletedTask();

        private DataTable _dtPendingTaskInfo = _dtAllCompletedTaskInfo.DefaultView.ToTable(false, "TaskID", "TaskName",
            "CategoryName", "StartDate", "DeadLine", "Description", "IsCompleted");

        clsTask _Task;

        private void _RefreshTasklList()
        {
            _dtAllCompletedTaskInfo = clsTask.GetAllPendingTask();
            _dtPendingTaskInfo = _dtAllCompletedTaskInfo.DefaultView.ToTable(false, "TaskID", "TaskName",
            "CategoryName", "StartDate", "DeadLine", "Description", "IsCompleted");
            dgvCompletedTasks.DataSource = _dtPendingTaskInfo;

        }

        private void _LoadTaskInfoTable()
        {
            dgvCompletedTasks.DataSource = _dtPendingTaskInfo;

            if (dgvCompletedTasks.Rows.Count > 0)
            {
                dgvCompletedTasks.Columns[0].HeaderText = "TaskID";
                dgvCompletedTasks.Columns[0].Width = 110;

                dgvCompletedTasks.Columns[1].HeaderText = "Task Name";
                dgvCompletedTasks.Columns[1].Width = 110;

                dgvCompletedTasks.Columns[2].HeaderText = "Category Name";
                dgvCompletedTasks.Columns[2].Width = 110;

                dgvCompletedTasks.Columns[3].HeaderText = "StartDate";
                dgvCompletedTasks.Columns[3].Width = 110;

                dgvCompletedTasks.Columns[3].HeaderText = "DeadLine";
                dgvCompletedTasks.Columns[3].Width = 110;

                dgvCompletedTasks.Columns[3].HeaderText = "Description";
                dgvCompletedTasks.Columns[3].Width = 110;

                dgvCompletedTasks.Columns[3].HeaderText = "IsCompleted";
                dgvCompletedTasks.Columns[3].Width = 110;

            }
        }
        private void frmCompletedTasks_Load(object sender, EventArgs e)
        {
            _LoadTaskInfoTable();
        }
    }
}
