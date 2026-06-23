using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HostelManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string[] department = new string[5];

            department[0] = "Select Department";
            department[1] = "CSE";
            department[2] = "EEE";
            department[3] = "BBA";
            department[4] = "English";

            cmbDepartmentBox.DataSource = department;
            SqlConnection con = new SqlConnection();

            con.ConnectionString = "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                "database = MyDatabase1;" +
                "integrated security = SSPI";

            var query = "select * from StudentInfo";
            SqlCommand cmd = new SqlCommand(query, con);

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

       

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            //    SqlConnection con = new SqlConnection();

            //    con.ConnectionString =
            //        "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
            //        "database = MyDatabase1;" +
            //        "integrated security = SSPI";
            //    string sql = "INSERT INTO StudentInfo(StudentID,Name,Department,Phone,RoomNo)" +
            //   " VALUES(@param1,@param2,@param3,@param4,@param5)";
            //    using (SqlCommand cmd = new SqlCommand(sql, con))
            //    {
            //        con.Open();

            //        cmd.Parameters.Add("@param1",SqlDbType.NVarChar,50).Value =mskStudentIdBox.Text;

            //        cmd.Parameters.Add("@param2",SqlDbType.NVarChar, 100).Value =txtNameBox.Text;

            //        cmd.Parameters.Add("@param3",SqlDbType.NVarChar, 50).Value =cmbDepartmentBox.SelectedItem.ToString();

            //        cmd.Parameters.Add("@param4",SqlDbType.NVarChar, 20).Value =txtPhoneBox.Text;

            //        cmd.Parameters.Add("@param5",SqlDbType.Int).Value = Convert.ToInt32(txtRoomNoBox.Text);

            //        cmd.CommandType = CommandType.Text;

            //        cmd.ExecuteNonQuery();


            //        MessageBox.Show("Student Added Successfully!!");
            //    }

            //    con.Close();


        }
        

        private void ViewBtn_Click(object sender, EventArgs e)
        {
            //Form2 form2 = new Form2();
            //form2.Show();
            //this.Hide();
        }

        private void txtClearBtn_Click(object sender, EventArgs e)
        {   
           
        }

       
        private void Form1_Load(object sender, EventArgs e)
        {
            mskStudentIdBox.Visible = true;
            mskStudentIdBox.Enabled = true;
            mskStudentIdBox.BringToFront();
        }

        private void AddBtn_Click_1(object sender, EventArgs e)
        {


        }

        private void ViewBtn_Click_1(object sender, EventArgs e)
        {
        }

        private void AddBtn_Click_2(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();

            con.ConnectionString =
                "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                "database = MyDatabase1;" +
                "integrated security = SSPI";
            string sql = "INSERT INTO StudentInfo(StudentID,Name,Department,Phone,RoomNo)" +
           " VALUES(@param1,@param2,@param3,@param4,@param5)";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                cmd.Parameters.Add("@param1", SqlDbType.NVarChar, 50).Value = mskStudentIdBox.Text;

                cmd.Parameters.Add("@param2", SqlDbType.NVarChar, 100).Value = txtNameBox.Text;

                cmd.Parameters.Add("@param3", SqlDbType.NVarChar, 50).Value = cmbDepartmentBox.SelectedItem.ToString();

                cmd.Parameters.Add("@param4", SqlDbType.NVarChar, 20).Value = txtPhoneBox.Text;

                cmd.Parameters.Add("@param5", SqlDbType.Int).Value = Convert.ToInt32(txtRoomNoBox.Text);

                cmd.CommandType = CommandType.Text;

                cmd.ExecuteNonQuery();


                MessageBox.Show("Student Added Successfully!!");
            }

            con.Close();
        }

        private void ViewBtn_Click_2(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();

        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            mskStudentIdBox.Clear();
            txtNameBox.Clear();
            txtPhoneBox.Clear();
            txtRoomNoBox.Clear();

            cmbDepartmentBox.SelectedIndex = 0;
        }
    }
    
}
