using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace MyProject
{

    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=RAMYADASARI\\SQLEXPRESS;Initial Catalog=StudentPage;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        private void Form1_Load(object sender, EventArgs e)
        {
            Load_Data();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        public void clear()
        {
            tb_ID.Clear();
            tb_Name.Clear();
           
            tb_Marks.Clear();
            tb_Age.Clear();
        }
        public void Load_Data()
        {
            //con.Open();
            //SqlCommand cmd = new SqlCommand("Select * from StudentPage", con);
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            //DataTable dt = new DataTable();
            //sda.Fill(dt);
            ////DataGridView1.DataSource = dt;
            //con.Close();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("insert_studentPage", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID", tb_ID.Text);
            cmd.Parameters.AddWithValue("@Name", tb_Name.Text);
            cmd.Parameters.AddWithValue("@Marks", tb_Marks.Text);
            cmd.Parameters.AddWithValue("@age", tb_Age.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Saved successfully");

            Load_Data();
            clear();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE StudentPage SET Age=@Age, Marks=@Marks WHERE ID=@ID", con);

          
            cmd.Parameters.AddWithValue("@Marks", tb_Marks.Text);
            cmd.Parameters.AddWithValue("@Age", tb_Age.Text);
            cmd.Parameters.AddWithValue("@ID", tb_ID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully");

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {


            con.Open();
            SqlCommand cmd = new SqlCommand("Select Name,Marks,Age from StudentPage where ID= '" + tb_ID.Text + "' ", con);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();//====Dataset
            //DataTable dt = new DataTable();==========DataTable
            //sda.Fill(dt);
            sda.Fill(ds);
            //foreach(DataRow row in dt.Rows)
            foreach (DataRow row in ds.Tables[0].Rows)

            {

                tb_Name.Text = row[0].ToString();
                tb_Marks.Text = row[1].ToString();
                tb_Age.Text = row[2].ToString();

            }

            con.Close();







            //SqlDataReader dr = cmd.ExecuteReader();==============DataReader
            //while (dr.Read())
            //{
            //    tb_Name.Text = dr[0].ToString();
            //    tb_Marks.Text = dr[1].ToString();
            //    tb_Age.Text = dr[2].ToString();




            //}
            //dr.Close();
            //con.Close();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Find_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand cmd = new SqlCommand("Select Max(ID) from StudentPage", con);
            int maxID=Convert.ToInt32(cmd.ExecuteScalar());
            tb_ID.Text = maxID.ToString();
            con.Close();
        }
    }
}
