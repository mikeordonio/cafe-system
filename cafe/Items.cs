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
namespace cafe
{
    public partial class Items : Form
    {
        public Items()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\ADMIN PC\Desktop\systems\cafesystem\cafe\CafeCafe1.mdf"";Integrated Security=True");
        void Populate()
        {
            con.Open();
            string query = "select*from Itemtbl";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            var ds = new DataSet();
            adapter.Fill(ds);
            ItemsDB.DataSource = ds.Tables[0];
            con.Close();
        }
        private void ItemsDB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ItemNumtb .Text = ItemsDB.SelectedRows[0].Cells[0].Value.ToString();
            ItemNametb.Text = ItemsDB.SelectedRows[0].Cells[1].Value.ToString();
            Category.SelectedItem = ItemsDB.SelectedRows[0].Cells[2].Value.ToString();
            ItemPricetb.Text = ItemsDB.SelectedRows[0].Cells[3].Value.ToString();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 login = new Form1();
            login.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Users user = new Users();
            user.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ItemNametb.Text == "" || ItemNumtb.Text == "" || ItemPricetb.Text == "")
            {
                MessageBox.Show("Fill All the Data");
            }
            else
            {
                con.Open();
                string query = "insert into Itemtbl values('" + ItemNumtb.Text + "','" + ItemNametb.Text + "','" + Category.SelectedItem.ToString() + "','"+ItemPricetb.Text+"')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Item Succesfully Created");
                con.Close();
                Populate();
                ItemNumtb.Text = "";
                ItemNametb.Text = "";
                Category.Text = "";
                ItemPricetb.Text = "";
            }
        }

        private void Items_Load(object sender, EventArgs e)
        {
            Populate();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (ItemNumtb.Text == "")
            {
                MessageBox.Show("Select The User to be Deleted");
            }
            else
            {
                con.Open();
                string query = "delete from Itemtbl where ItemNum = '" + ItemNumtb.Text + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Item Successfully Deleted");
                con.Close();
                Populate();
                ItemNumtb.Text = "";
                ItemNametb.Text = "";
                Category.Text = "";
                ItemPricetb.Text = "";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ItemNumtb.Text == "" || ItemNametb.Text == "" || ItemPricetb.Text == "" || Category.SelectedItem.ToString() == "")
            {
                MessageBox.Show("Fill All The fields");
            }
            else
            {
                con.Open();
                string query = "UPDATE Itemtbl SET ItemNum='" + ItemNumtb.Text+"',ItemName='"+ItemNametb.Text+"',Category='" + Category.SelectedItem.ToString() + "'where ItemPrice='" + ItemPricetb.Text + "'";
                SqlCommand Cmd = new SqlCommand(query, con);
                Cmd.ExecuteNonQuery();
                MessageBox.Show("Item Successfully Updated");
                con.Close();
                Populate();
                ItemNumtb.Text = "";
                ItemNametb.Text = "";
                Category.Text = "";
                ItemPricetb.Text = "";
            }
        }

        private void ItemsDB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ItemNumtb.Text = ItemsDB.SelectedRows[0].Cells[0].Value.ToString();
            ItemNametb.Text = ItemsDB.SelectedRows[0].Cells[1].Value.ToString();
            Category.SelectedItem = ItemsDB.SelectedRows[0].Cells[2].Value.ToString();
            ItemPricetb.Text = ItemsDB.SelectedRows[0].Cells[3].Value.ToString();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserOrder useror = new UserOrder();
            useror.Show();
        }
    }
}
