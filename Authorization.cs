using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AIS
{
    public partial class Authorization : Form
    {
        DataBase database = new DataBase();

        public Authorization()
        {
            InitializeComponent();
            password_textBox.PasswordChar = '*';

        }

        private void button2_Click(object sender, EventArgs e)
        {
            database.openConnection();
            NpgsqlCommand comm1 = new NpgsqlCommand();
            comm1.Connection = database.getConnection();
            comm1.CommandType = CommandType.Text;

            comm1.CommandText = $"select id_employees from employees where password ='{password_textBox.Text}' and email ='{email_textBox.Text}'";
            NpgsqlDataReader dr = comm1.ExecuteReader();

            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                DataStorage.id_employees = dt.Rows[0]["id_employees"].ToString();
                Form1 main = new Form1();
                main.Show();
                main.FormClosed += (osender, EventArgs) => { this.Close(); };
                this.Hide();
            }
            else
            {
                    MessageBox.Show("Такой пользователь не существует");
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {
            Registration reg = new Registration();
            this.Hide();
            reg.ShowDialog();
        }

        private void Showpassword_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (Showpassword_checkBox.Checked)
            {
                password_textBox.UseSystemPasswordChar = true;
            }
            else
            { password_textBox.UseSystemPasswordChar = false; }
        }
    }
}
