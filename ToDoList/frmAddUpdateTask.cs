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
    public partial class frmAddUpdateTask : Form
    {
        public enum enMode { AddNew = 0, Update = 1};
        private enMode _Mode;

        clsTask _Task;

        private int _TaskID;

        public frmAddUpdateTask()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateTask(int TaskID)
        {
            InitializeComponent();

            _TaskID = TaskID;
            _Mode = enMode.Update;
        }

        private void _FillCategoriesInComboBox()
        {

            DataTable dtCategories = clsCategory.GetAllCategories();

            foreach (DataRow row in dtCategories.Rows)
            {
                cbCategories.Items.Add(row["CategoryName"].ToString());
            }

        }

        private void _ResetDefaultValues()
        {
            //this will initialize the reset the defaule values 
            _FillCategoriesInComboBox();

            if(_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Task";
                _Task = new clsTask();
            }
            else
            {
                lblTitle.Text = "Update Task";
            }

            txtTaskName.Text = "";
            txtDescription.Text = "";
            lblTaskID.Text = "[????]";

            dtpStartDate.MinDate = DateTime.Today;
            dtpDeadLine.MinDate = DateTime.Today;


            cbCategories.SelectedIndex = cbCategories.FindString("Work");

            cbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private bool _ValidateDate()
        {
            DateTime startDate = dtpStartDate.Value;
            DateTime deadLine = dtpDeadLine.Value;

            if (startDate > deadLine)
            {
                MessageBox.Show("Start Date Cannot exceed DeadLine !", "Check Again", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpStartDate.Focus();

                return false; // منع الحفظ
            }

            return true;
        }
        private void _LoadData()
        {
            _Task = clsTask.Find(_TaskID);

            if(_Task == null)
            {
                MessageBox.Show("No Task With ID = " + _TaskID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            //the following code will not be executed if the Task was not found 
            lblTaskID.Text= _TaskID.ToString();
            txtTaskName.Text = _Task.TaskName;
            txtDescription.Text = _Task.Description;


            if (_Task.StartDate < dtpStartDate.MinDate)
            {
                dtpStartDate.MinDate = _Task.StartDate; 
            }
            dtpStartDate.Value = _Task.StartDate; 

            if (_Task.DeadLine < dtpDeadLine.MinDate)
            {
                dtpDeadLine.MinDate = _Task.DeadLine;  
            }
            dtpDeadLine.Value = _Task.DeadLine; 

        
            cbCategories.SelectedIndex = cbCategories.FindString(_Task.Category.CategoryName);


        }

        private void frmAddUpdateTask_Load(object sender, EventArgs e)
        {

            _ResetDefaultValues();

            if(_Mode == enMode.Update)
            {
                _LoadData();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {   
                //Here we dont continue becuase the form is not valid
                  
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error",MessageBoxButtons.OK,MessageBoxIcon.Error);  
                
                return;
            }

            if (!_ValidateDate())
            {
                return; 
            }

            int CategoryID = clsCategory.Find(cbCategories.Text).CategoryID;

            _Task.TaskName = txtTaskName.Text;
            _Task.Description=txtDescription.Text;

            _Task.StartDate = dtpStartDate.Value;
            _Task.DeadLine = dtpDeadLine.Value;

            _Task.CategoryID = CategoryID;

            //Any New Added Task will Always Be UnCompleted 
            _Task.IsCompleted = false;


            if (_Task.Save())
            {
                lblTaskID.Text = _Task.TaskID.ToString();

                //change form mode to update
                _Mode = enMode.Update;
                lblTitle.Text = "Update Task";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            
        }

       

        private void txtTaskName_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtTaskName.Text))
            {
                e.Cancel = true; 
                errorProvider1.SetError(txtTaskName, "You Must enter a Name!"); 
            }
            else if(clsTask.IsTaskExist(txtTaskName.Text.Trim()))
            {
                if(_Mode == enMode.AddNew || (_Mode == enMode.Update && txtTaskName.Text.Trim() != _Task.TaskName.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtTaskName, "There is already a task with this name.");
                    return;
                }
            }
            else
            {
                e.Cancel = false; 
                errorProvider1.SetError(txtTaskName, ""); 
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
