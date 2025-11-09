using System;
using System.Windows.Forms;

namespace AIS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        Form activeForm;
        bool k = false;

        public void OpenChildForm(Form child_form)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            child_form.TopLevel = false;
            child_form.FormBorderStyle = FormBorderStyle.None;
            child_form.Dock = DockStyle.Bottom;

            activeForm = child_form;

            this.Controls.Add(child_form);
            this.Tag = child_form;
            child_form.BringToFront();
            child_form.Show();
        }
        public void OpenChildFormleft(Form child_form)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            child_form.TopLevel = false;
            child_form.FormBorderStyle = FormBorderStyle.None;
            child_form.Dock = DockStyle.Left;

            activeForm = child_form;

            this.Controls.Add(child_form);
            this.Tag = child_form;
            child_form.BringToFront();
            child_form.Show();
        }
        private void заказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var self_data = new Orders();
            OpenChildForm(self_data);
            k = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void сервисыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var self_data = new Services();
            OpenChildForm(self_data);
            k = true;
        }

        private void организацииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var self_data = new Organizations();
            OpenChildForm(self_data);
            k = true;
        }

        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var self_data = new Clients();
            OpenChildForm(self_data);
            k = true;
        }

        private void статистикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var self_data = new Statistic();
            OpenChildForm(self_data);
            k = true;
        }
    }
}
