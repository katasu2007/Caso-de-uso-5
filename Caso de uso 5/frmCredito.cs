using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso_de_uso_5
{
    public partial class frmCredito : Form
    {
        public frmCredito()
        {
            InitializeComponent();
           
            cboLetras.DataSource = aLetras;
            cboProducto.DataSource = aProductos;
            mostrarFecha();
            mostrarHora();
        }
        static int[] letras = { 3, 6, 9, 12 };
        static string[] productos = { "Lavadora", "Refrigeradora", "Licuadora",
        "Extractora", "Radiograbadora", "DVD", "BluRay" };
        // Declaración de los ArrayList
        ArrayList aProductos = new ArrayList(productos);
        ArrayList aLetras = new ArrayList(letras);

        double tSubtotal = 0;

        private void frmCredito_Load(object sender, EventArgs e)
        {
            cboLetras.DataSource = aLetras;
            cboProducto.DataSource = aProductos;
            mostrarFecha();
            mostrarHora();
        }

        void mostrarFecha()
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }

        void mostrarHora()
        {
            lblHora.Text = DateTime.Now.ToShortTimeString();
        }

        void montoLetras(int le)
        {
            // Usar el valor numérico acumulado en tSubtotal en lugar de parsear una Label
            double montoMensual = (le > 0) ? tSubtotal / le : 0.0;

            lvDetalle.Items.Clear();
            for (int i = 1; i <= le; i++)
            {
                ListViewItem fila = new ListViewItem(i.ToString());
                fila.SubItems.Add(montoMensual.ToString("C", CultureInfo.CurrentCulture));
                lvDetalle.Items.Add(fila);
            }
        }

        private void btnAdquirir_Click(object sender, EventArgs e)
        {

            // Objeto de la clase Crédito
            Crédito objCr = new Crédito();

            // Datos del cliente
            objCr.cliente = txtCliente.Text;
            objCr.ruc = txtRuc.Text;
            objCr.fecha = DateTime.Parse(lblFecha.Text);
            objCr.hora = DateTime.Parse(lblHora.Text);

            // Datos del producto
            objCr.producto = cboProducto.Text;
            objCr.cantidad = int.Parse(txtCantidad.Text);
            /* objCr.letras = int.Parse(cboLetras.Text);*/

            // Imprimiendo en la lista
            ListViewItem fila = new ListViewItem(objCr.getX().ToString());
            fila.SubItems.Add(objCr.producto);
            fila.SubItems.Add(objCr.cantidad.ToString());
            fila.SubItems.Add(objCr.asignaPrecio().ToString("C"));
            fila.SubItems.Add(objCr.calculaSubtotal().ToString("C"));
            lvDetalle.Items.Add(fila);

            lvDetalle.View = View.Details;
            lvDetalle.FullRowSelect = true;
            lvDetalle.Columns.Clear();
            lvDetalle.Columns.Add("N° Factura", 200);
            lvDetalle.Columns.Add("Descripción", 250);
            lvDetalle.Columns.Add("Cantidad", 200);
            lvDetalle.Columns.Add("Precio", 200);

            // Asegurar que las columnas se ajusten al contenido y que el último item sea visible
            lvDetalle.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            if (lvDetalle.Items.Count > 0)
            {
                lvDetalle.EnsureVisible(lvDetalle.Items.Count - 1);
            }

            // Acumular subtotal
            tSubtotal += objCr.calculaSubtotal();
            lblMonto.Text = tSubtotal.ToString("0.00");
        }

        private void btnMostar_Click(object sender, EventArgs e)
        {
            lvResumen.Items.Clear(); // Limpia el cuadro de abajo
            lvResumen.Items.Add("        * RESUMEN DE VENTA *");
            lvResumen.Items.Add("--------------------------------------------------");
            lvResumen.Items.Add("CLIENTE: " + txtCliente.Text);
            lvResumen.Items.Add("RUC: " + txtRuc.Text);
            lvResumen.Items.Add("FECHA: " + lblFecha.Text);
            lvResumen.Items.Add("HORA: " + lblHora.Text);
            lvResumen.Items.Add("--------------------------------------------------");

            // Usar el acumulador numérico en vez de parsear texto con formato
            double total = tSubtotal;

            lvResumen.Items.Add("TOTAL A PAGAR: " + total.ToString("C", CultureInfo.CurrentCulture));
        }
    }
}
