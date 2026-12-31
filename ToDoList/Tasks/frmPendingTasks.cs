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
    public partial class frmPendingTasks : Form
    {
        public frmPendingTasks()
        {
            InitializeComponent();
        }

        private static DataTable _dtAllPendingTaskInfo = clsTask.GetAllPendingTask();

        private DataTable _dtPendingTaskInfo = _dtAllPendingTaskInfo.DefaultView.ToTable(false, "TaskID", "TaskName",
            "CategoryName", "StartDate", "DeadLine", "Description", "IsCompleted");

        clsTask _Task;

        private void _RefreshTasklList()
        {
            _dtAllPendingTaskInfo = clsTask.GetAllPendingTask();
            _dtPendingTaskInfo = _dtAllPendingTaskInfo.DefaultView.ToTable(false, "TaskID", "TaskName",
            "CategoryName", "StartDate", "DeadLine", "Description", "IsCompleted");
            dgvPendingTasks.DataSource = _dtPendingTaskInfo;

        }

        private void _LoadTaskInfoTable()
        {
            dgvPendingTasks.DataSource = _dtPendingTaskInfo;

            if (dgvPendingTasks.Rows.Count > 0)
            {
                dgvPendingTasks.Columns[0].HeaderText = "TaskID";
                dgvPendingTasks.Columns[0].Width = 110;

                dgvPendingTasks.Columns[1].HeaderText = "Task Name";
                dgvPendingTasks.Columns[1].Width = 110;

                dgvPendingTasks.Columns[2].HeaderText = "Category Name";
                dgvPendingTasks.Columns[2].Width = 110;

                dgvPendingTasks.Columns[3].HeaderText = "StartDate";
                dgvPendingTasks.Columns[3].Width = 110;

                dgvPendingTasks.Columns[3].HeaderText = "DeadLine";
                dgvPendingTasks.Columns[3].Width = 110;

                dgvPendingTasks.Columns[3].HeaderText = "Description";
                dgvPendingTasks.Columns[3].Width = 110;

                dgvPendingTasks.Columns[3].HeaderText = "IsCompleted";
                dgvPendingTasks.Columns[3].Width = 110;

            }
        }

        private void frmPendingTasks_Load(object sender, EventArgs e)
        {
            _LoadTaskInfoTable();
        }
    }
}
