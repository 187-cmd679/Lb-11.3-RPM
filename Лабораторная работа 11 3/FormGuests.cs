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
    public partial class FormGuests : Form
    {
        public FormGuests()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FormGuests_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "otelDataSet.Guests". При необходимости она может быть перемещена или удалена.
            this.guestsTableAdapter.Fill(this.otelDataSet.Guests);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
