using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Hospital_Appointment_System
{
    public partial class Form1 : Form
    {
        public SqlConnection con;
        public SqlCommand cmd;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\DILLI GHANESH A\\Desktop\\visual c#\\Hospital Appointment System\\Hospital Appointment System\\Database1.mdf;Integrated Security=True;User Instance=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO HMS (Name, Age, Dieseses, Address) VALUES ('"+textBox1.Text+ "','"+textBox2.Text+ "','"+textBox3.Text+ "','"+textBox4.Text+ "')",con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Your Appointment Successfully Submited");
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\DILLI GHANESH A\\Desktop\\visual c#\\Hospital Appointment System\\Hospital Appointment System\\Database1.mdf;Integrated Security=True;User Instance=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand(@"DELETE FROM HMS WHERE (Name = '" +textBox1.Text+"')", con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Your Appointment Delete Successfully Submited");
            con.Close();
        }
    }
}
