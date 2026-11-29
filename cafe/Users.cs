using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace cafe
{
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\ADMIN PC\Desktop\systems\cafesystem\cafe\CafeCafe1.mdf"";Integrated Security=True");
        void populate()
        {
            con.Open();
            string query = "select*from Usertbl";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            var ds = new DataSet();
            adapter.Fill(ds);
            usersDB.DataSource = ds.Tables[0];

            con.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            UserOrder useror = new UserOrder();
            useror.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Items item = new Items();
            item.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            DialogResult DR = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (DR == DialogResult.Yes)
            {
                this.Hide();
                Form1 login = new Form1();
                login.Show();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            string query = "insert into Usertbl values('" + Usernametb.Text + "','" + Phonetb.Text + "','" + Passtb.Text + "')";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("User Succesfully Created");
            con.Close();
            populate();
            Usernametb.Text = "";
            Phonetb.Text = "";
            Passtb.Text="";

        }

        private void Users_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void usersDB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Usernametb.Text = usersDB.SelectedRows[0].Cells[0].Value.ToString();
            Phonetb.Text = usersDB.SelectedRows[0].Cells[1].Value.ToString();
            Passtb.Text = usersDB.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (Phonetb.Text == "")
            {
                MessageBox.Show("Select The User to be Deleted");
            }
            else
            {
                con.Open();
                string query = "delete from Usertbl where Phone = '" + Phonetb.Text + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User Successfully Deleted");
                con.Close();
                populate();
                Usernametb.Text = "";
                Phonetb.Text = "";
                Passtb.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Phonetb.Text == "" || Passtb.Text == "" || Usernametb.Text == "")
            {
                MessageBox.Show("Fill All The fields");
            }
            else
            {
                con.Open();
                string query = "UPDATE Usertbl SET UserName='" + Usernametb.Text + "',Phone='" + Phonetb.Text + "'where Password='" + Passtb.Text + "'";
                SqlCommand Cmd = new SqlCommand(query, con);
                Cmd.ExecuteNonQuery();
                MessageBox.Show("User Successfully Updated");
                con.Close();
                populate();
                Usernametb.Text = "";
                Phonetb.Text = "";
                Passtb.Text = "";
            }
        }

        private void Usernametb_TextChanged(object sender, EventArgs e)
        {

        }

        private void usersDB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Usernametb.Text = usersDB.SelectedRows[0].Cells[0].Value.ToString();
            Phonetb.Text = usersDB.SelectedRows[0].Cells[1].Value.ToString();
            Passtb.Text = usersDB.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}


