namespace ToDoList
{
    partial class frmToDoList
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
            this.btnClose = new System.Windows.Forms.Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAllTasks = new System.Windows.Forms.Button();
            this.btnCompletedTask = new System.Windows.Forms.Button();
            this.btnPendingTasks = new System.Windows.Forms.Button();
            this.btnTimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnClose.BackgroundImage = global::ToDoList.Properties.Resources.green_cancel_close_button_png_6;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.Location = new System.Drawing.Point(3, 268);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 55);
            this.btnClose.TabIndex = 4;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::ToDoList.Properties.Resources.download;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(3, 3);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(126, 91);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 1;
            this.guna2PictureBox1.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.guna2PictureBox1);
            this.flowLayoutPanel1.Controls.Add(this.btnAllTasks);
            this.flowLayoutPanel1.Controls.Add(this.btnCompletedTask);
            this.flowLayoutPanel1.Controls.Add(this.btnPendingTasks);
            this.flowLayoutPanel1.Controls.Add(this.btnTimer);
            this.flowLayoutPanel1.Controls.Add(this.btnClose);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(126, 546);
            this.flowLayoutPanel1.TabIndex = 5;
            // 
            // btnAllTasks
            // 
            this.btnAllTasks.Location = new System.Drawing.Point(3, 100);
            this.btnAllTasks.Name = "btnAllTasks";
            this.btnAllTasks.Size = new System.Drawing.Size(118, 36);
            this.btnAllTasks.TabIndex = 7;
            this.btnAllTasks.Text = "All Tasks";
            this.btnAllTasks.UseVisualStyleBackColor = true;
            this.btnAllTasks.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCompletedTask
            // 
            this.btnCompletedTask.Location = new System.Drawing.Point(3, 142);
            this.btnCompletedTask.Name = "btnCompletedTask";
            this.btnCompletedTask.Size = new System.Drawing.Size(118, 36);
            this.btnCompletedTask.TabIndex = 8;
            this.btnCompletedTask.Text = "Completed Tasks";
            this.btnCompletedTask.UseVisualStyleBackColor = true;
            this.btnCompletedTask.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnPendingTasks
            // 
            this.btnPendingTasks.Location = new System.Drawing.Point(3, 184);
            this.btnPendingTasks.Name = "btnPendingTasks";
            this.btnPendingTasks.Size = new System.Drawing.Size(118, 36);
            this.btnPendingTasks.TabIndex = 9;
            this.btnPendingTasks.Text = "Pending Tasks";
            this.btnPendingTasks.UseVisualStyleBackColor = true;
            this.btnPendingTasks.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnTimer
            // 
            this.btnTimer.Location = new System.Drawing.Point(3, 226);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.Size = new System.Drawing.Size(118, 36);
            this.btnTimer.TabIndex = 10;
            this.btnTimer.Text = "Timer";
            this.btnTimer.UseVisualStyleBackColor = true;
            this.btnTimer.Click += new System.EventHandler(this.button4_Click);
            // 
            // frmToDoList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1161, 546);
            this.Controls.Add(this.flowLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "frmToDoList";
            this.Text = "To Do List";
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnAllTasks;
        private System.Windows.Forms.Button btnCompletedTask;
        private System.Windows.Forms.Button btnPendingTasks;
        private System.Windows.Forms.Button btnTimer;
    }
}

