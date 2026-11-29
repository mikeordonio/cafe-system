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
    public partial class ViewOrders : Form
    {
        public ViewOrders()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\ADMIN PC\Desktop\systems\cafesystem\cafe\CafeCafe1.mdf"";Integrated Security=True");
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        void populate()
        {
            con.Open();
            string query = "select*from Ordertbl";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            var ds = new DataSet();
            adapter.Fill(ds);
            OrdersDB.DataSource = ds.Tables[0];
            con.Close();
        }
        private void ViewOrders_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void OrdersDB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(printPreviewDialog1.ShowDialog () == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("============Moon Cafe============", new Font("Abeezee", 20, FontStyle.Bold), Brushes.Red, new
                Point(200, 40));
            e.Graphics.DrawString("==========Order Summary==========", new Font("Abeezee", 20, FontStyle.Bold),Brushes.Red,new
                Point(208,70));
            e.Graphics.DrawString("Number:" + OrdersDB.SelectedRows[0].Cells[0].Value.ToString(), new Font("Abeezee", 15, FontStyle.Regular), Brushes.Black, new
                Point(120, 105));
            e.Graphics.DrawString("Order Date:" + OrdersDB.SelectedRows[0].Cells[1].Value.ToString(), new Font("Abeezee", 15, FontStyle.Regular), Brushes.Black, new
                Point(120, 125));
            e.Graphics.DrawString("Seller:" + OrdersDB.SelectedRows[0].Cells[2].Value.ToString(), new Font("Abeezee", 15, FontStyle.Regular), Brushes.Black, new
                Point(120, 145));
            e.Graphics.DrawString("Amount:" + OrdersDB.SelectedRows[0].Cells[3].Value.ToString(), new Font("Abeezee", 15, FontStyle.Regular), Brushes.Black, new
                Point(120, 165));
            e.Graphics.DrawString("============Thank You and Order Again==========", new Font("Abeezee", 20, FontStyle.Bold), Brushes.Red, new
               Point(208, 340));
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Label6_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserOrder order = new UserOrder();
            order.Show();

        }
    }
}
