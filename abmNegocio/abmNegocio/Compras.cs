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
    public partial class Compras : Form
    {
        public Compras()
        {
            InitializeComponent();
        }


        private void Compras_Load(object sender, EventArgs e)
        {
            lblFechaCompra.Text = DateTime.Now.ToString("yyyy/mm/dd");
        }
    }
}
