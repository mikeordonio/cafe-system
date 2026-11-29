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
using System.Reflection;
namespace cafe
{
    public partial class UserOrder : Form
    {
        public UserOrder()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\ADMIN PC\Desktop\systems\cafesystem\cafe\CafeCafe1.mdf"";Integrated Security=True");
        void populate()
        {
            con.Open();
            string query = "select*from Itemtbl";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            var ds = new DataSet();
            adapter.Fill(ds);
            ItemsDB.DataSource = ds.Tables[0];
            con.Close();
        }
        void filterbycategory()
        {
            con.Open();
            string query = "select*from Itemtbl where Category='"+Categorycb.SelectedItem.ToString()+"'";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            var ds = new DataSet();
            adapter.Fill(ds);
            ItemsDB.DataSource = ds.Tables[0];
            con.Close();
        }
        int num = 0;
        int price, total;
        string item,cat;

        DataTable table=new DataTable();
        int flag = 0;
        int sum = 0;
   
        private void UserOrder_Load(object sender, EventArgs e)
        {
            populate();
            table.Columns.Add("Num",typeof(int));
            table.Columns.Add("Item", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("UnitPrice",typeof(int));
            table.Columns.Add("Total",typeof(int));
            OrdersGV.DataSource = table;
            Datee();
            SellerNametb.Text = Form1.user;
            
        }
        void Datee()
        {
            Datelbl.Text = DateTime.Now.Date.ToString();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Items item=new Items();
            item.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Users user=new Users();
            user.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            DialogResult DR= MessageBox.Show("Are you sure you want to logout?","Logout",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2);
            if (DR==DialogResult.Yes)
            {

                this.Hide();
                Form1 login = new Form1();
                login.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Quantitytb.Text == "")
            {
                MessageBox.Show("What is Quantity of Item");
            }
            else if (flag == 0)
            {
                MessageBox.Show("Select Product to be Ordered");
            }
            else
            {
                
                total=price*Convert.ToInt32(Quantitytb.Text);
                table.Rows.Add(num,item,cat,price,total);
                OrdersGV.DataSource=table;
                flag = 0;

            }
            sum = sum+total;
            lblamt.Text =  sum+"";
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            filterbycategory();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            populate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (OrderNumtb.Text == "")
            {
                MessageBox.Show("Please Fill OrderNum");
            }
            else
            {
                con.Open();
                string query = "insert into Ordertbl values('" + OrderNumtb.Text + "','" + Datelbl.Text + "','" + SellerNametb.Text + "','" + lblamt.Text + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order Succesfully Created");
                con.Close();
                populate();
                OrderNumtb.Text = "";
                Quantitytb.Text = "";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewOrders vo = new ViewOrders();
            vo.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ItemsDB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            num = Convert.ToInt32(ItemsDB.SelectedRows[0].Cells[0].Value.ToString());
            item = ItemsDB.SelectedRows[0].Cells[1].Value.ToString();
            cat = ItemsDB.SelectedRows[0].Cells[2].Value.ToString();
            price = Convert.ToInt32(ItemsDB.SelectedRows[0].Cells[3].Value.ToString());
            flag = 1;
        }

        private void OrdersGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblamt_Click(object sender, EventArgs e)
        {

        }

        private void ItemsDB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            num=Convert.ToInt32(ItemsDB.SelectedRows[0].Cells[0].Value.ToString());
            item = ItemsDB.SelectedRows[0].Cells[1].Value.ToString();
            cat= ItemsDB.SelectedRows[0].Cells[2].Value.ToString();
            price= Convert.ToInt32(ItemsDB.SelectedRows[0].Cells[3].Value.ToString());
            flag = 1;

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
