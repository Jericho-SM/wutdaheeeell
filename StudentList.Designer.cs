namespace hhyy
{
    partial class StudentList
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
            label5 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbSection = new ComboBox();
            cmbCourse = new ComboBox();
            txtAge = new TextBox();
            btnSaveRecord = new Button();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnDeleteRecord = new Button();
            dataGridView1 = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            label6 = new Label();
            brnRefresh = new Button();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(773, 282);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 27;
            label5.Text = "Age:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(753, 253);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 26;
            label3.Text = "Section:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(757, 224);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 25;
            label4.Text = "Course:";
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(807, 250);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(243, 23);
            cmbSection.TabIndex = 24;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(807, 221);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(243, 23);
            cmbCourse.TabIndex = 23;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(807, 279);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(242, 23);
            txtAge.TabIndex = 22;
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.Location = new Point(808, 308);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(242, 40);
            btnSaveRecord.TabIndex = 21;
            btnSaveRecord.Text = "Save Record";
            btnSaveRecord.UseVisualStyleBackColor = true;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(808, 192);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(242, 23);
            txtLastName.TabIndex = 20;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(808, 163);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(242, 23);
            txtFirstName.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(737, 195);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 18;
            label2.Text = "Last Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(735, 166);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 17;
            label1.Text = "First Name:";
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.Location = new Point(808, 354);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(242, 40);
            btnDeleteRecord.TabIndex = 28;
            btnDeleteRecord.Text = "Delete Record";
            btnDeleteRecord.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(45, 182);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(636, 401);
            dataGridView1.TabIndex = 29;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(45, 150);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(283, 23);
            txtSearch.TabIndex = 30;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(334, 145);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(135, 31);
            btnSearch.TabIndex = 31;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label6.Location = new Point(808, 87);
            label6.Name = "label6";
            label6.Size = new Size(190, 25);
            label6.TabIndex = 32;
            label6.Text = "Update Information";
            // 
            // brnRefresh
            // 
            brnRefresh.Location = new Point(546, 87);
            brnRefresh.Name = "brnRefresh";
            brnRefresh.Size = new Size(135, 31);
            brnRefresh.TabIndex = 33;
            brnRefresh.Text = "Refresh";
            brnRefresh.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label7.Location = new Point(45, 81);
            label7.Name = "label7";
            label7.Size = new Size(184, 25);
            label7.TabIndex = 34;
            label7.Text = "Student Master List";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1114, 629);
            Controls.Add(label7);
            Controls.Add(brnRefresh);
            Controls.Add(label6);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dataGridView1);
            Controls.Add(btnDeleteRecord);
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
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label3;
        private Label label4;
        private ComboBox cmbSection;
        private ComboBox cmbCourse;
        private TextBox txtAge;
        private Button btnSaveRecord;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label2;
        private Label label1;
        private Button btnDeleteRecord;
        private DataGridView dataGridView1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label6;
        private Button brnRefresh;
        private Label label7;
    }
}