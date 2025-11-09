using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AIS
{
    public partial class Registration : Form
    {
        DataBase database = new DataBase();

        public Registration()
        {
            InitializeComponent();
            // добавление должностей в combobox
            database.openConnection();
            NpgsqlCommand comm1 = new NpgsqlCommand();
            comm1.Connection = database.getConnection();
            comm1.CommandType = CommandType.Text;
            comm1.CommandText = "select name from position";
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

        private void button2_Click(object sender, EventArgs e)
        {

            if (password_textBox.Text != "" && rewritepassword.Text != "" && name_textBox.Text != "" && dateofbirth_textBox.Text != "" &&
                  spassport_textBox.Text != "" && numpassport_textBox.Text != "" && comboBox1.Text != "" && issued_by_textBox.Text != "" &&
                date_of_issued_textBox.Text != "" && email_textBox.Text != "" )
            {
                if (password_textBox.Text == rewritepassword_textBox.Text)
                {
                    database.openConnection();
                    NpgsqlCommand comm1 = new NpgsqlCommand();
                    comm1.Connection = database.getConnection();
                    comm1.CommandType = CommandType.Text;
                    string a = comboBox1.Text;
                    comm1.CommandText = $"select id_position from position where name ='{a}'";
                    NpgsqlDataReader dr = comm1.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    string id_position = dt.Rows[0]["id_position"].ToString();

                    string sql = $"insert into employees(name, birthday, passport_series, passport_number, passport_issued_by," +
                        $" passport_date_of_issued, password, email, id_position) values ('{name_textBox.Text}', '{dateofbirth_textBox.Text}'," +
                        $" '{spassport_textBox.Text}', '{numpassport_textBox.Text}',  '{issued_by_textBox.Text}'," +
                        $"'{date_of_issued_textBox.Text}', '{password_textBox.Text}', '{email_textBox.Text}', '{id_position}');";
                    NpgsqlCommand comm = new NpgsqlCommand(sql, database.getConnection());
                    comm.ExecuteNonQuery();
                    comm.Dispose();
                    database.closeConnection();
                    this.Hide();
                    Authorization auth = new Authorization();
                    auth.Show();
                }
                else
                {
                    MessageBox.Show("Ваш пароль и пароль подтверждения не совпадают");
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
           
            
        }
    }
}
//повторяющееся значение не показывает предупреждения