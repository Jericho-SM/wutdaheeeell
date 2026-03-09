using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace hhyy
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string course = cmbCourse.SelectedItem.ToString();
            string section = cmbCourse.SelectedItem.ToString();
            int age;

            //Validate input age
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(course))
            {
                MessageBox.Show("Please fill all fields.");
            }
            //Validate input age
            if (int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age.");
            }
            //Call db connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                //Create query to insert record to the database
                string query = "INSERT INTO students (firstname, lastname, course, section, age)" +
                    "VALUES (@firstname, @lastname, @course, @section, @age)";
                //Create MYSQL command
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                //Execute the command
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student registered successfully");
                //Clear fields after save
                txtFirstName.Clear();
                txtLastName.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();

            }
            catch (Exception ex)
            {
                //Show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                //Close Databasse Connection
                db.Close();
            }
        }
    }
}
