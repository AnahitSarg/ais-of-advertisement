using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AIS
{
    public partial class Clients : Form
    {
        DataBase database = new DataBase();
        public Clients()
        {
            InitializeComponent();
            database.openConnection();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = database.getConnection();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select * from clients";
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
            comm.Dispose();
            database.closeConnection();
        }

     
        string id_client;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedrow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedrow];
                id_client = row.Cells[0].Value.ToString();
                textBox1.Text = row.Cells[1].Value.ToString();
                textBox2.Text = row.Cells[2].Value.ToString();
                textBox3.Text = row.Cells[3].Value.ToString();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            database.openConnection();
            string sql = $"insert into clients(name, telephon, email) values ('{textBox1.Text}', '{textBox2.Text}', '{textBox3.Text}');";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select * from clients";
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
            comm.Dispose();
            database.closeConnection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            database.openConnection();
            string sql = $"DELETE FROM clients where id_client={id_client};";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select * from clients";
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
            comm.Dispose();
            database.closeConnection();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            database.openConnection();
            string sql = $"update clients set name='{textBox1.Text}', telephon='{textBox2.Text}', email='{textBox3.Text}' where id_client={id_client};";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select * from clients";
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
            comm.Dispose();
            database.closeConnection();
        }
    }
}
