using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace proyecto_navidad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtcosto.TextChanged += CalcularTotal;
            txtcantidad.TextChanged += CalcularTotal;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'navidadDBDataSet1.compra' Puede moverla o quitarla según sea necesario.
            this.compraTableAdapter.Fill(this.navidadDBDataSet1.compra);
            try
            {
                NavidadDBDataSetTableAdapters.compraTableAdapter adaptador =
                    new NavidadDBDataSetTableAdapters.compraTableAdapter();
                adaptador.Fill(navidadDBDataSet1.compra);
                navidadDBDataSet1BindingSource.DataMember = "compra";
                navidadDBDataSet1BindingSource.DataSource = navidadDBDataSet1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el registro de compra.\n\n" + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularTotal(object sender, EventArgs e)
        {
            decimal costo;
            decimal cantidad;

            if (decimal.TryParse(txtcosto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out costo) &&
                decimal.TryParse(this.txtcantidad.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out cantidad))
            {
                lbtotal.Text = (costo * cantidad).ToString("N2", CultureInfo.CurrentCulture);
            }
            else
            {
                lbtotal.Clear();
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {

        }
    }
}
