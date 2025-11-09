using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AIS
{
    public partial class Statistic : Form
    {
        DataBase database = new DataBase();
        public Statistic()
        {
            InitializeComponent();
        }

        private void Statistic_Load(object sender, EventArgs e)
        {
            database.openConnection();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = database.getConnection();
            comm.CommandType = CommandType.Text;
            comm.CommandText = "select count(id_order) from orders where order_date>'01.09.2023' and order_date<'30.09.2023'";
            NpgsqlDataReader dr = comm.ExecuteReader();
            int sept = 0;
            while(dr.Read())
            {
                sept = dr.GetInt32(0);
            }
            dr.Close();
            comm.CommandText = "select count(id_order) from orders where order_date>'01.10.2023' and order_date<'30.10.2023'";
            NpgsqlDataReader dr1 = comm.ExecuteReader();
            int oct = 0;
            while (dr1.Read())
            {
                oct = dr1.GetInt32(0);
            }
            dr1.Close();

            comm.CommandText = "select count(id_order) from orders where order_date>'01.11.2023' and order_date<'30.11.2023'";
            NpgsqlDataReader dr2 = comm.ExecuteReader();
            int nov = 0;
            while (dr2.Read())
            {
                nov = dr2.GetInt32(0);
            }
            dr2.Close();

            comm.CommandText = "select count(id_order) from orders where order_date>'01.12.2023' and order_date<'30.12.2023'";
            NpgsqlDataReader dr3 = comm.ExecuteReader();
            int dec = 0;
            while (dr3.Read())
            {
                dec = dr3.GetInt32(0);
            }
            dr3.Close();

            comm.Dispose();
            database.closeConnection();

            chart1.Series["Series1"].Points.AddXY("09", sept);
            chart1.Series["Series1"].Points.AddXY("10", oct);
            chart1.Series["Series1"].Points.AddXY("11", nov);
            chart1.Series["Series1"].Points.AddXY("12", dec);


        }
    }
}
