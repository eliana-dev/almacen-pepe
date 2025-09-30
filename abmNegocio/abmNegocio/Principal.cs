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
    public partial class formPrincipal : Form
    {
        public formPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //AbrirFormularios(new FormInicio());
            AbrirForms(new Inicio());
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
         
             AbrirForms(new Ventas());
        }


        public void AbrirForms(Form Interno)
        {
            PanelContenedor.Controls.Clear();

            Interno.TopLevel = false;
            Interno.FormBorderStyle = FormBorderStyle.None;
            Interno.Dock = DockStyle.Fill;
            PanelContenedor.Controls.Add(Interno);
            PanelContenedor.Tag = Interno;
            Interno.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirForms(new Inicio());
        }

        private void btnEstadoCont_Click(object sender, EventArgs e)
        {
            AbrirForms(new Cuenta());
        }

        private void PanelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            AbrirForms(new Compras());
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirForms(new Productos());
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            AbrirForms(new Proveedores());
        }

        private void btnManejoCuenta_Click(object sender, EventArgs e)
        {
            AbrirForms(new Modificaciones());
        }
    }
    //llAMAR:
     //FormPrincipal principal = (FormPrincipal)this.ParentForm;
     //       principal.AbrirFormularios(new FormAsistenciaAutomo());
}
