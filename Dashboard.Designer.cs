namespace hhyy
{
    partial class Dashboard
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
            btnRegisterStudent = new Button();
            btnStudentList = new Button();
            SuspendLayout();
            // 
            // btnRegisterStudent
            // 
            btnRegisterStudent.Location = new Point(155, 202);
            btnRegisterStudent.Name = "btnRegisterStudent";
            btnRegisterStudent.Size = new Size(244, 54);
            btnRegisterStudent.TabIndex = 0;
            btnRegisterStudent.Text = "Register Student";
            btnRegisterStudent.UseVisualStyleBackColor = true;
            btnRegisterStudent.Click += btnRegisterStudent_Click;
            // 
            // btnStudentList
            // 
            btnStudentList.Location = new Point(405, 202);
            btnStudentList.Name = "btnStudentList";
            btnStudentList.Size = new Size(244, 54);
            btnStudentList.TabIndex = 1;
            btnStudentList.Text = "Student List";
            btnStudentList.UseVisualStyleBackColor = true;
            btnStudentList.Click += btnStudentList_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudentList);
            Controls.Add(btnRegisterStudent);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegisterStudent;
        private Button btnStudentList;
    }
}