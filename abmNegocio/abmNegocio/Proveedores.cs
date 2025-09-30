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
    public partial class Proveedores : Form
    {
        public Proveedores()
        {
            InitializeComponent();
        }
   
        private void rbEliminar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEliminar.Checked) {
                btnAgregar.Visible = false;
                btnModificar.Visible = false;
                btnBuscar.Visible = false;
                btnEliminar.Visible = true;
            }
        }

        private void rbAgregar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAgregar.Checked) {
                btnAgregar.Visible = true;
                btnEliminar.Visible = false;
                btnModificar.Visible = false;
                btnBuscar.Visible = false;
            }
        }

        private void rbModificar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbModificar.Checked) {
                btnModificar.Visible = true;
                btnEliminar.Visible = false;
                btnAgregar.Visible = false;
                btnBuscar.Visible = false;
            }
        }

        private void rbBuscar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBuscar.Checked) {
                btnModificar.Visible = false;
                btnEliminar.Visible = false;
                btnAgregar.Visible = false;
                btnBuscar.Visible = true;
            }
        }

    }
}
