using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Simple__1_
{
    public partial class Form1 : Form
    {
        Lista l = new Lista();
        public Form1()
        {
            InitializeComponent();
        }

        private void Insetarbtn_Click(object sender, EventArgs e)
        {

            ListBox.Items.Clear();
            l.Insertar(int.Parse(numerotxt.Text));
            l.mostrar(ListBox);
            numerotxt.Clear();
        }
    }
}
