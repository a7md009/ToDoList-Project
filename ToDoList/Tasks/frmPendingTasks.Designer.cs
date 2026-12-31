namespace ToDoList.Tasks
{
    partial class frmPendingTasks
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
            this.dgvPendingTasks = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingTasks)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPendingTasks
            // 
            this.dgvPendingTasks.AllowUserToAddRows = false;
            this.dgvPendingTasks.AllowUserToDeleteRows = false;
            this.dgvPendingTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingTasks.Location = new System.Drawing.Point(4, 74);
            this.dgvPendingTasks.Name = "dgvPendingTasks";
            this.dgvPendingTasks.Size = new System.Drawing.Size(793, 303);
            this.dgvPendingTasks.TabIndex = 7;
            // 
            // frmPendingTasks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvPendingTasks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmPendingTasks";
            this.Text = "frmPendingTasks";
            this.Load += new System.EventHandler(this.frmPendingTasks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingTasks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPendingTasks;
    }
}