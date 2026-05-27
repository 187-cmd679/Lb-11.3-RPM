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
    public partial class FormReport2 : Form
    {
        public FormReport2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FormReport2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "otelDataSet.Bookings". При необходимости она может быть перемещена или удалена.
            this.bookingsTableAdapter.Fill(this.otelDataSet.Bookings);

            this.reportViewer1.RefreshReport();
        }
    }
}
