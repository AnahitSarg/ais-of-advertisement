using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using System.IO;

namespace AIS
{
    public partial class Orders : Form
    {
        DataBase database = new DataBase();
        public Orders()
        {
            InitializeComponent();
            database.openConnection();
            //Клиенты в datagridview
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

            //Материалы в datagridview
            NpgsqlCommand comm1 = new NpgsqlCommand();
            comm1.Connection = database.getConnection();
            comm1.CommandType = CommandType.Text;
            comm1.CommandText = "select * from materials";
            NpgsqlDataReader dr1 = comm1.ExecuteReader();
            if (dr1.HasRows)
            {
                DataTable dt1 = new DataTable();
                dt1.Load(dr);
                dataGridView4.DataSource = dt1;
            }
            comm1.Dispose();

            //Доступные сервисы
            NpgsqlCommand comm2 = new NpgsqlCommand();
            comm2.Connection = database.getConnection();
            comm2.CommandType = CommandType.Text;
            comm2.CommandText = "select id_service, services.name, price, organization.name from services " +
                "left join organization on organization.id_organization = services.id_organization";
            NpgsqlDataReader dr2 = comm2.ExecuteReader();

            if (dr2.HasRows)
            {
                DataTable dt2 = new DataTable();
                dt2.Load(dr2);
                // Изменить имя столбца
                string oldColumnName = "name1";
                string newColumnName = "организация";

                // существует ли столбец
                if (dt2.Columns.Contains(oldColumnName))
                {
                    // новый столбец с тем же типом данных, что и старый
                    DataColumn newColumn = new DataColumn(newColumnName, dt2.Columns[oldColumnName].DataType);

                    // новый столбец в DataTable
                    dt2.Columns.Add(newColumn);

                    // данные из старого столбца в новый
                    foreach (DataRow row in dt2.Rows)
                    {
                        row[newColumnName] = row[oldColumnName];
                    }

                    // Удалит старый столбец
                    dt2.Columns.Remove(oldColumnName);
                }
                dataGridView2.DataSource = dt2;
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
                //textBox1.Text = row.Cells[1].Value.ToString();
                //textBox2.Text = row.Cells[2].Value.ToString();
                //comboBox1.Text = row.Cells[3].Value.ToString();
            }
        }
        string id_order;
        private void button1_Click(object sender, EventArgs e)
        {
            database.openConnection();
            string sql = $"insert into orders(id_client, order_date, id_employees) values ('{id_client}', '{textBox1.Text}', '{DataStorage.id_employees}');";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            comm.Dispose();

            string get_id_order = $"select id_order from orders where id_client = '{id_client}' and order_date = '{textBox1.Text}' and id_employees = '{DataStorage.id_employees}';";
            NpgsqlCommand comm2 = new NpgsqlCommand(get_id_order, database.getConnection());
            comm2.ExecuteNonQuery();
            NpgsqlDataReader dr = comm2.ExecuteReader();

            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                id_order = dt.Rows[0]["id_order"].ToString();
            }
            comm2.Dispose();
            //удаляем прошлые записи
            dataGridView3.Rows.Clear();
            MessageBox.Show("Заказ открыт");
            database.closeConnection();

        }
        string id_serv;

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedrow = e.RowIndex;
            if (e.RowIndex >= 0)
            {

                    DataGridViewRow row = dataGridView2.Rows[selectedrow];
                    id_serv = row.Cells[0].Value.ToString();

                
                // DataGridViewRow row = dataGridView1.Rows[selectedrow];
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            database.openConnection();
            //удаляем прошлые записи
            dataGridView3.Rows.Clear();
            string sql = $"insert into order_services(id_order, id_services, quantity) values ('{id_order}', '{id_serv}', '{textBox2.Text}');";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            //comm.CommandText = "select id_service, services.name, price, organization.name from services " +
            //    "left join organization on organization.id_organization = services.id_organization " +
            //    "where id_service = (select id_services from order_services where id_order = '{id_order}')";
            string sql2 = $"select id_order_services from order_services where id_order = '{id_order}'";
            NpgsqlCommand comm2 = new NpgsqlCommand(sql2, database.getConnection());
            NpgsqlDataReader dr = comm2.ExecuteReader();
            comm2.Dispose();
            
            string sql3;
            DataTable dt = new DataTable(); ;
            if (dr.HasRows)
            {
                dt.Load(dr);
            }
            dataGridView3.Columns.Add("id_service", "id_service");
            dataGridView3.Columns.Add( "name", "name");
            dataGridView3.Columns.Add( "price", "price");
            dataGridView3.Columns.Add("organization", "organization");

            foreach (DataRow row in dt.Rows)
            {
                
                //обработка когда organization.name=null
                string id_order_services = Convert.ToString(row["id_order_services"]);
                sql3 = $"select id_service, services.name, price, organization.name from services " +
               $"left join organization on organization.id_organization = services.id_organization " +
               $"where id_service = (select id_services from order_services where id_order_services='{id_order_services}');";
                using (NpgsqlCommand comm3 = new NpgsqlCommand(sql3, database.getConnection()))
                {
                    NpgsqlDataReader dr2 = comm3.ExecuteReader();
                    if (dr2.Read())
                    {
                        //добавляем строки
                        dataGridView3.Rows.Add(Convert.ToString(dr2.GetInt32(0)), dr2.GetString(1), Convert.ToString(dr2.GetInt32(2)), dr2.GetString(3));

                    }
                    dr2.Close();
                    comm3.Dispose();
                }
            }
            //id_order = dt.Rows[0]["id_order"].ToString();
           
            comm.Dispose();
            database.closeConnection();
        }
        private void Orders_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string client_name ="";
            string employee_name ="";
            string date = "";

            database.openConnection();
            //имя заказчика
            string sql = $"select name from clients where id_client = '{id_client}'";
            NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
            comm.ExecuteNonQuery();
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                client_name = dt.Rows[0]["name"].ToString();
            }
            comm.Dispose();

            //имя сотрудника
            string sql1 = $"select name from employees where id_employees = '{DataStorage.id_employees}'";
            NpgsqlCommand comm1 = new NpgsqlCommand(sql1, database.getConnection());
            comm1.ExecuteNonQuery();
            NpgsqlDataReader dr1 = comm1.ExecuteReader();
            if (dr1.HasRows)
            {
                DataTable dt1 = new DataTable();
                dt1.Load(dr1);
                employee_name = dt1.Rows[0]["name"].ToString();
            }
            comm1.Dispose();

            // дата заказа
            string sql2 = $"select order_date from orders where id_order = '{id_order}';";
            NpgsqlCommand comm2 = new NpgsqlCommand(sql2, database.getConnection());
            comm2.ExecuteNonQuery();
            NpgsqlDataReader dr2 = comm2.ExecuteReader();
            if (dr2.HasRows)
            {
                DataTable dt2 = new DataTable();
                dt2.Load(dr2);
                date = dt2.Rows[0]["order_date"].ToString();
            }
            dr2.Close();
            comm2.Dispose();

            //табличная часть
            string sql3 = $"select id_order_services, quantity from order_services where id_order = '{id_order}'";
            NpgsqlCommand comm3 = new NpgsqlCommand(sql3, database.getConnection());
            NpgsqlDataReader dr3 = comm3.ExecuteReader();

            string sql_;
            DataTable dt3 = new DataTable(); 
            if (dr3.HasRows)
            {
                dt3.Load(dr3);
            }
            comm3.Dispose();

            DataTable dt3_ = new DataTable();
            DataColumn newColumn = new DataColumn("quantity", dt3.Columns["quantity"].DataType);
            
            foreach (DataRow row in dt3.Rows)
            {

                //обработка когда organization.name=null
                string id_order_services = Convert.ToString(row["id_order_services"]);
                sql_ = $"select id_service, services.name, price, organization.name from services " +
               $"left join organization on organization.id_organization = services.id_organization " +
               $"where id_service = (select id_services from order_services where id_order_services='{id_order_services}');";
                using (NpgsqlCommand comm3_ = new NpgsqlCommand(sql_, database.getConnection()))
                {
                    NpgsqlDataReader dr3_ = comm3_.ExecuteReader();
                    if (dr3_.HasRows)
                    {
                        //добавляем строки
                        dt3_.Load(dr3_);
                    }
                    dr3_.Close();
                    comm3_.Dispose();

                }
            }
            dt3_.Columns.Add(newColumn);
            foreach (DataRow row1 in dt3_.Rows)
            {
                foreach (DataRow row in dt3.Rows)
                {

                    row1["quantity"] = row["quantity"];

                }
            }
            //сумма
            int sum = 0;
            foreach (DataRow row in dt3_.Rows)
            {
                    string get_price = $"select price from services where id_service = {Convert.ToInt32(row["id_service"])} ;";
                    NpgsqlCommand comm4 = new NpgsqlCommand(get_price, database.getConnection());
                    NpgsqlDataReader dr4 = comm4.ExecuteReader();
                    while (dr4.Read())
                    {
                        sum += dr3.GetInt32(0) * Convert.ToInt32(row["quantity"]);
                    }
                    dr4.Close();
            }

            using (StreamWriter writer = new StreamWriter("check.txt"))
            {
                writer.WriteLine(client_name);
                writer.WriteLine(employee_name);
                writer.WriteLine(date);
                writer.WriteLine(" ");
                writer.WriteLine("Услуга" +"    "+ "Организация" + "  "+"Цена  "+ "Кол.");

                foreach (DataRow row in dt3_.Rows)
                {
                    writer.WriteLine(Convert.ToString(row["name"])+ "  " + Convert.ToString(row["name1"])  + "  " +
                       Convert.ToString(row["price"]+ "  "+Convert.ToString(row["quantity"])));
                }
                writer.WriteLine(" ");
                writer.WriteLine("Сумма:    "+ Convert.ToString(sum));

            }
            comm3.Dispose();
            database.closeConnection();
        }
    }
}
