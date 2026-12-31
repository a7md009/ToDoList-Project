namespace ToDoList.Tasks
{
    partial class frmCompletedTasks
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvCompletedTasks = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompletedTasks)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCompletedTasks
            // 
            this.dgvCompletedTasks.AllowUserToAddRows = false;
            this.dgvCompletedTasks.AllowUserToDeleteRows = false;
            this.dgvCompletedTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompletedTasks.Location = new System.Drawing.Point(4, 74);
            this.dgvCompletedTasks.Name = "dgvCompletedTasks";
            this.dgvCompletedTasks.Size = new System.Drawing.Size(793, 303);
            this.dgvCompletedTasks.TabIndex = 8;
            // 
            // frmCompletedTasks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvCompletedTasks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCompletedTasks";
            this.Text = "frmCompletedTasks";
            this.Load += new System.EventHandler(this.frmCompletedTasks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompletedTasks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCompletedTasks;
    }
}