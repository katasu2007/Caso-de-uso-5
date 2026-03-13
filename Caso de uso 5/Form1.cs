using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso_de_uso_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            try
            {
                frmCredito frmCre = new frmCredito();
                frmCre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error al abrir formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnContado_Click(object sender, EventArgs e)
        {
            try
            {
                frmContado frmC = new frmContado();
                frmC.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error al abrir formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            btnCredito_Click(sender, EventArgs.Empty);
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            btnContado_Click(sender, EventArgs.Empty);
        }
    }
}
