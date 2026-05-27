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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRoom f = new FormRoom();
            f.Show();
        }

        private void guestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGuests f = new FormGuests();
            f.Show();
        }

        private void bookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBookings f = new FormBookings();
            f.Show();
        }

        private void отчетПоНомерамToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormReport1 f = new FormReport1();
            f.Show();
        }

        private void отчетПоБронированиямToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormReport2 f = new FormReport2();
            f.Show();
        }

        private void выходToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}

    

