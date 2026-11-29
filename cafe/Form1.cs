using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace cafe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\ADMIN PC\Desktop\systems\cafesystem\cafe\CafeCafe1.mdf"";Integrated Security=True");

        public static string user;

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Label4_Click(object sender, EventArgs e)
        {
            
                this.Hide();
                GuestOrder GO = new GuestOrder();
               
                GO.Show();
                

            
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            {
                /*UserOrder user = new UserOrder();
                user.Show();
                this.Hide();*/
                user = UserNametb.Text;
                if (UserNametb.Text == "" || Passwordtb.Text == "")
                {
                    MessageBox.Show("Enter a Username or Password");
                }
                else
                {
                    con.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("select count(*)from Usertbl where UserName='" + UserNametb.Text + "'and Password='" + Passwordtb.Text + "'", con);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    if (dt.Rows[0][0].ToString() == "1")
                    {
                        UserOrder user = new UserOrder();
                        user.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong User or Password");
                    }
                    con.Close();
                }
            }

        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
