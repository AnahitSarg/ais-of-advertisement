using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace AIS
{
    public partial class Services : Form
    {
        DataBase database = new DataBase();
        public Services()
        {
            InitializeComponent();
            database.openConnection();
            //отображение на datagridview
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = database.getConnection();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
            NpgsqlDataReader dr = comm.ExecuteReader();
            
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                Columnrename(dt);
                dataGridView1.DataSource = dt;
            }
            comm.Dispose();

            // добавление организаций в combobox
            NpgsqlCommand comm1 = new NpgsqlCommand();
            comm1.Connection = database.getConnection();
            comm1.CommandType = CommandType.Text;
            comm1.CommandText = "select name from organization";
            NpgsqlDataReader dr1 = comm1.ExecuteReader();
            if (dr1.HasRows)
            {
                DataTable dt1 = new DataTable();
                dt1.Load(dr1);
                foreach (DataRow row in dt1.Rows)
                {
                    comboBox1.Items.Add(row["name"].ToString());
                }
            }
            comm1.Dispose();
            database.closeConnection();
        }
        public void Columnrename(DataTable dt)
        {
            // Изменить имя столбца
            string oldColumnName = "name1";
            string newColumnName = "организация";

            // существует ли столбец
            if (dt.Columns.Contains(oldColumnName))
            {
                // новый столбец с тем же типом данных, что и старый
                DataColumn newColumn = new DataColumn(newColumnName, dt.Columns[oldColumnName].DataType);

                // новый столбец в DataTable
                dt.Columns.Add(newColumn);

                // данные из старого столбца в новый
                foreach (DataRow row in dt.Rows)
                {
                    row[newColumnName] = row[oldColumnName];
                }

                // Удалит старый столбец
                dt.Columns.Remove(oldColumnName);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            database.openConnection();
            if(comboBox1.Text != "")
            {
                NpgsqlCommand comm1 = new NpgsqlCommand();
                comm1.Connection = database.getConnection();
                comm1.CommandType = CommandType.Text;
                string a = comboBox1.Text;
                comm1.CommandText = $"select id_organization from organization where name ='{a}'";
                NpgsqlDataReader dr = comm1.ExecuteReader();

                if (dr.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    string id_org = dt.Rows[0]["id_organization"].ToString();
                    string sql = $"insert into services(name, price, id_organization) values ('{textBox1.Text}', '{textBox2.Text}', '{id_org}');";
                    NpgsqlCommand comm2 = new NpgsqlCommand(sql, database.getConnection());
                    comm2.ExecuteNonQuery();
                    comm2.CommandType = CommandType.Text;
                    comm2.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
                    NpgsqlDataReader dr2 = comm2.ExecuteReader();
                    if (dr.HasRows)
                    {
                        DataTable dt2 = new DataTable();
                        dt2.Load(dr2);
                        Columnrename(dt2);

                        dataGridView1.DataSource = dt2;
                    }
                    comm2.Dispose();
                }
                comm1.Dispose();

            }
            else
            {
                string sql = $"insert into services(name, price) values ('{textBox1.Text}', '{textBox2.Text}');";
                NpgsqlCommand comm2 = new NpgsqlCommand(sql, database.getConnection());
                comm2.ExecuteNonQuery();
                comm2.CommandType = CommandType.Text;
                comm2.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
                NpgsqlDataReader dr2 = comm2.ExecuteReader();
                if (dr2.HasRows)
                {
                    DataTable dt2 = new DataTable();
                    dt2.Load(dr2);
                    Columnrename(dt2);

                    dataGridView1.DataSource = dt2;
                }
                comm2.Dispose();
            }
            database.closeConnection();
        }

     
        string id_serv;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedrow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedrow];
                id_serv = row.Cells[0].Value.ToString();
                textBox1.Text = row.Cells[1].Value.ToString();
                textBox2.Text = row.Cells[2].Value.ToString();
                comboBox1.Text = row.Cells[3].Value.ToString();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            database.openConnection();
            string sql = $"DELETE FROM services where id_service={id_serv};";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                Columnrename(dt);

                dataGridView1.DataSource = dt;
            }
            comm.Dispose();
            database.closeConnection();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            database.openConnection();
            if (comboBox1.Text != "")
            {
                NpgsqlCommand comm1 = new NpgsqlCommand();
                comm1.Connection = database.getConnection();
                comm1.CommandType = CommandType.Text;
                string a = comboBox1.Text;
                comm1.CommandText = $"select id_organization from organization where name ='{a}'";
                NpgsqlDataReader dr = comm1.ExecuteReader();

                if (dr.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    string id_org = dt.Rows[0]["id_organization"].ToString();
                    string sql = $"update services set name='{textBox1.Text}', price='{textBox2.Text}', id_organization='{id_org}' where id_service={id_serv};";
                    NpgsqlCommand comm2 = new NpgsqlCommand(sql, database.getConnection());
                    comm2.ExecuteNonQuery();
                    comm2.CommandType = CommandType.Text;
                    comm2.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
                    NpgsqlDataReader dr2 = comm2.ExecuteReader();
                    if (dr.HasRows)
                    {
                        DataTable dt2 = new DataTable();
                        dt2.Load(dr2);
                        Columnrename(dt2);

                        dataGridView1.DataSource = dt2;
                    }
                    comm2.Dispose();
                }
                comm1.Dispose();

            }
            else
            {
                string sql = $"update services set name='{textBox1.Text}', price='{textBox2.Text}' where id_service={id_serv};";
                NpgsqlCommand comm2 = new NpgsqlCommand(sql, database.getConnection());
                comm2.ExecuteNonQuery();
                comm2.CommandType = CommandType.Text;
                comm2.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
                NpgsqlDataReader dr2 = comm2.ExecuteReader();
                if (dr2.HasRows)
                {
                    DataTable dt2 = new DataTable();
                    dt2.Load(dr2);
                    Columnrename(dt2);

                    dataGridView1.DataSource = dt2;
                }
                comm2.Dispose();
            }
            database.closeConnection();


        }
    }
}
