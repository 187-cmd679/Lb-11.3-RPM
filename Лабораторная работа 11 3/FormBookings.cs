using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лабораторная_работа_11_3
{
    public partial class FormBookings : Form
    {
        public FormBookings()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FormBookings_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "otelDataSet.Bookings". При необходимости она может быть перемещена или удалена.
            this.bookingsTableAdapter.Fill(this.otelDataSet.Bookings);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
