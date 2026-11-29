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
    public partial class GuestOrder : Form
    {
        public GuestOrder()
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
        void Filterbycategory()
        {
            con.Open();
            string query = "select*from Itemtbl where Category='" + Categorycb.SelectedItem.ToString() + "'";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            var ds = new DataSet();
            adapter.Fill(ds);
            ItemsDB.DataSource = ds.Tables[0];
            con.Close();
        }
        private void ItemsDB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            item = ItemsDB.SelectedRows[0].Cells[1].Value.ToString();
            cat = ItemsDB.SelectedRows[0].Cells[2].Value.ToString();
            price = Convert.ToInt32(ItemsDB.SelectedRows[0].Cells[3].Value.ToString());
            flag = 1;

        }

        private void Items_Load(object sender, EventArgs e)
        {

        }

        private void GuestOrder_Load(object sender, EventArgs e)
        {
            Populate();
            table.Columns.Add("Num", typeof(int));
            table.Columns.Add("Item", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("UnitPrice", typeof(int));
            table.Columns.Add("Total", typeof(int));
            GuestDB.DataSource = table;
            Datelbl.Text = DateTime.Today.Date.ToString();
                }

        private void Categorycb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        int num = 0;
        int price, total;
        string item, cat;
        DataTable table = new DataTable();
        int flag = 0;
       
        private void ItemsDB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            item = ItemsDB.SelectedRows[0].Cells[1].Value.ToString();
            cat = ItemsDB.SelectedRows[0].Cells[2].Value.ToString();
            price = Convert.ToInt32(ItemsDB.SelectedRows[0].Cells[3].Value.ToString());
            flag = 1;
        }
        private void Label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 login = new Form1();
            login.Show();
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        int sum = 0;

        private void Button1_Click(object sender, EventArgs e)
        {
            {
                if (OrderNumtb.Text == "")
                {
                    MessageBox.Show("Please Fill OrderNum");
                }
                else
                {
                    con.Open();
                    string query = "insert into Ordertbl values('" + OrderNumtb.Text + "','" + Datelbl.Text + "','" + Sellertb.Text + "','" + Amtlbl.Text + "')";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Succesfully Created");
                    con.Close();
                    Populate();
                    OrderNumtb.Text = "";
                    Quantitytb.Text = "";
           
                }
            }
        }

        private void OrderNumtb_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button5_Click(object sender, EventArgs e)
        {
            Populate();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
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

                    num++;
                    total = price * Convert.ToInt32(Quantitytb.Text);
                    table.Rows.Add(num, item, cat, price, total);
                    GuestDB.DataSource = table;
                    flag = 0;

                }
                sum = sum + total;
                Amtlbl.Text =  sum + "";
            }

        }
        private void Categorycb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Filterbycategory();
        }
    }
}
