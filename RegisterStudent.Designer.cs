namespace hhyy
{
    partial class RegisterStudent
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
            btnSaveRecord = new Button();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtAge = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.Location = new Point(283, 271);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(242, 40);
            btnSaveRecord.TabIndex = 9;
            btnSaveRecord.Text = "Save Record";
            btnSaveRecord.UseVisualStyleBackColor = true;
            btnSaveRecord.Click += btnSaveRecord_Click;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(283, 155);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(242, 23);
            txtLastName.TabIndex = 8;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(283, 126);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(242, 23);
            txtFirstName.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(212, 158);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 6;
            label2.Text = "Last Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(210, 129);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 5;
            label1.Text = "First Name:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(282, 242);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(242, 23);
            txtAge.TabIndex = 11;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cmbCourse.Location = new Point(282, 184);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(243, 23);
            cmbCourse.TabIndex = 12;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cmbSection.Location = new Point(282, 213);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(243, 23);
            cmbSection.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(228, 216);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 15;
            label3.Text = "Section:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(232, 187);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 14;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(248, 245);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 16;
            label5.Text = "Age:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(248, 78);
            label6.Name = "label6";
            label6.Size = new Size(215, 20);
            label6.TabIndex = 17;
            label6.Text = "Register Student Information";
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtAge);
            Controls.Add(btnSaveRecord);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSaveRecord;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label2;
        private Label label1;
        private TextBox txtAge;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}