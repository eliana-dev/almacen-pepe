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
    public partial class CuentaCorriente : Form
    {
        public CuentaCorriente()
        {
            InitializeComponent();
        }

        private void CuentaCorriente_Load(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Now.ToString("yyyy/MM/dd");
        }

     
    }
}
