using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoList.Tasks;
using ToDoListBussinessLayer;

namespace ToDoList
{
    public partial class frmToDoList : Form
    {
        public frmToDoList()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenFormInMDIMaximized(Form form)
        {
            // إغلاق كل الفورمات المفتوحة داخل الـ MDI
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        frmAllTasks AllTasks;
        private void button1_Click(object sender, EventArgs e)
        {
            AllTasks = new frmAllTasks();
            OpenFormInMDIMaximized(AllTasks);
        }       

        frmCompletedTasks completedTasks;
        private void button2_Click(object sender, EventArgs e)
        {
            completedTasks = new frmCompletedTasks();
            OpenFormInMDIMaximized(completedTasks);
        }

        frmPendingTasks pendingTasks;
        private void button3_Click(object sender, EventArgs e)
        {
            pendingTasks = new frmPendingTasks();
            OpenFormInMDIMaximized(pendingTasks);
        }

        frmTimer timer;
        private void button4_Click(object sender, EventArgs e)
        {
            timer = new frmTimer();
            OpenFormInMDIMaximized(timer);
        }
    }
}
