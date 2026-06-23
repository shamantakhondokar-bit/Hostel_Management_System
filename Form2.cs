using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HostelManagementSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();


            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                                   "database = MyDatabase1;" +
                                   "integrated security = SSPI";

            var query = "select * from StudentInfo";
            SqlCommand command = new SqlCommand(query, con);

            con.Open();

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataSet ds = new DataSet();

            adapter.SelectCommand = command;
            adapter.Fill(ds);

            con.Close();
            dgvStudentList.DataSource = ds.Tables[0];

            string[] department = new string[5];

            department[0] = "Select Department";
            department[1] = "CSE";
            department[2] = "EEE";
            department[3] = "BBA";
            department[4] = "English";

            cmbDepartmentBox.DataSource = department;

        }

        private void Form2_Load(object sender, EventArgs e)
        {


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            
        }

    


        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void ShowAllBtn_Click(object sender, EventArgs e)
        {

            
            
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
           
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvStudentList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            mskStudentIdBox.Text =  dgvStudentList.Rows[e.RowIndex].Cells[0].Value.ToString();

            txtIdBox.Text = dgvStudentList.Rows[e.RowIndex]
                .Cells[1].Value.ToString();

            txtNameBox.Text = dgvStudentList.Rows[e.RowIndex]
                .Cells[2].Value.ToString();

            cmbDepartmentBox.Text =
                dgvStudentList.Rows[e.RowIndex]
                .Cells[3].Value.ToString();

            txtPhoneBox.Text =
                dgvStudentList.Rows[e.RowIndex]
                .Cells[4].Value.ToString();

            txtRoomNoBox.Text =
                dgvStudentList.Rows[e.RowIndex]
                .Cells[5].Value.ToString();

        }

        private void UpdateBtn_Click_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();

            con.ConnectionString = "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                                   "database = MyDatabase1;" +
                                   "integrated security = SSPI";
            con.Open();

            SqlDataAdapter adapter = new SqlDataAdapter();

            string sql = null;

            sql = "update StudentInfo set " +
                  "StudentId= '" +
                  txtIdBox.Text + "'," +

                  "Name = '" +
                  txtNameBox.Text + "'," +

                  "Department = '" +
                  cmbDepartmentBox.Text + "'," +

                  "Phone = '" +
                  txtPhoneBox.Text + "'," +

                  "RoomNo = " +
                  txtRoomNoBox.Text +

                  " where ID = '" +
                  mskStudentIdBox.Text + "'";

            adapter.UpdateCommand = new SqlCommand(sql, con);

            adapter.UpdateCommand.CommandText = sql;
            adapter.UpdateCommand.ExecuteNonQuery();

            MessageBox.Show("Student Updated Successfully");

            con.Close();


            string query = "select * from StudentInfo";

            SqlCommand command = new SqlCommand(query, con);

            con.Open();

            SqlDataAdapter adapter2 = new SqlDataAdapter();

            DataSet ds = new DataSet();

            adapter2.SelectCommand = command;

            adapter2.Fill(ds);

            con.Close();

            dgvStudentList.DataSource = ds.Tables[0];
        }

        private void DeleteBtn_Click_1(object sender, EventArgs e)
        {
            SqlConnection con =
                   new SqlConnection();

            con.ConnectionString = "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                                   "database = MyDatabase1;" +
                                   "integrated security = SSPI";

            con.Open();

            SqlDataAdapter adapter =
                new SqlDataAdapter();

            string sql = null;

            sql = "delete from StudentInfo " +
          "where ID = '" +
          mskStudentIdBox.Text.Trim() + "'";

            adapter.DeleteCommand = new SqlCommand(sql, con);
            adapter.DeleteCommand.CommandText = sql;
            adapter.DeleteCommand.ExecuteNonQuery();

            MessageBox.Show("Student Deleted Successfully");

            con.Close();


            string query =
                "select * from StudentInfo";

            SqlCommand command =
                new SqlCommand(query, con);


            con.Open();

            SqlDataAdapter adapter2 =
                new SqlDataAdapter();

            DataSet ds =
                new DataSet();

            adapter2.SelectCommand = command;

            adapter2.Fill(ds);

            con.Close();

            dgvStudentList.DataSource =
                ds.Tables[0];

        }

        private void ShowAllBtn_Click_1(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                                    "database = MyDatabase1;" +
                                    "integrated security = SSPI";


            var query = "select * from StudentInfo";
            SqlCommand command = new SqlCommand(query, con);

            con.Open();
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataSet ds = new DataSet();

            adapter.SelectCommand = command;
            adapter.Fill(ds);


            con.Close();

            dgvStudentList.DataSource = ds.Tables[0];
        }

        private void SreachBtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = SUMAIYA-KHONDOK\\SQLEXPRESS;" +
                                    "database = MyDatabase1;" +
                                    "integrated security = SSPI";

            var searchText = txtSrchBox.Text;
            txtSrchBox.Clear();

            var query = "select * from StudentInfo where Name like '%" + searchText + "%' or StudentID like '%" + searchText + "%'";
            SqlCommand command = new SqlCommand(query, con);

            con.Open();

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataSet ds = new DataSet();

            adapter.SelectCommand = command;
            adapter.Fill(ds);

            con.Close();

            dgvStudentList.DataSource = ds.Tables[0];
        }

        private void BackBtn_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();

        }
    }
}
