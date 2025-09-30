using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace abmNegocio
{
    public partial class Ventas : Form
    {
        public Ventas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

    
        private void Ventas_Load(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Now.ToString("yyyy/MM/dd");
        }
    }
}
