using System;
using System.Globalization;
using System.Windows.Forms;

namespace FitZona___Inscripción
{
    public partial class Form1 : Form
    {
        private const decimal TarifaBasico = 1200m;
        private const decimal TarifaEstandar = 1800m;
        private const decimal TarifaPremium = 2500m;

        private const decimal CostoEntrenador = 1000m;
        private const decimal CostoCasillero = 300m;
        private const decimal CostoSpinning = 500m;

        private const decimal DescuentoEfectivo = 0.05m;
        private const decimal RecargoTarjeta = 0.03m;

        private readonly CultureInfo formatoRD = new CultureInfo("es-DO");

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;

            rbBasico.CheckedChanged += CambioPlan;
            rbEstandar.CheckedChanged += CambioPlan;
            rbPremium.CheckedChanged += CambioPlan;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // Configura valores iniciales al abrir la ventana
        private void Form1_Load(object sender, EventArgs e)
        {
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            EstadoInicial();
        }

        // Habilita servicios solo cuando hay un plan elegido
        private void CambioPlan(object sender, EventArgs e)
        {
            bool tienePlan = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
            grpServicios.Enabled = tienePlan;

            if (!tienePlan)
            {
                chkEntrenador.Checked = false;
                chkCasillero.Checked = false;
                chkSpinning.Checked = false;
            }
        }

        // Valida entradas y calcula subtotal, descuento, recargo y total
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe el nombre completo del cliente.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Escribe el teléfono del cliente.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            decimal plan = 0m;
            if (rbBasico.Checked)
                plan = TarifaBasico;
            else if (rbEstandar.Checked)
                plan = TarifaEstandar;
            else if (rbPremium.Checked)
                plan = TarifaPremium;
            else
            {
                MessageBox.Show("Selecciona un plan.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Selecciona una forma de pago.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal extras = 0m;
            if (chkEntrenador.Checked) extras += CostoEntrenador;
            if (chkCasillero.Checked) extras += CostoCasillero;
            if (chkSpinning.Checked) extras += CostoSpinning;

            decimal subtotal = plan + extras;
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbEfectivo.Checked)
                descuento = subtotal * DescuentoEfectivo;
            else if (rbTarjeta.Checked)
                recargo = subtotal * RecargoTarjeta;

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2", formatoRD);
            lblDescuento.Text = "RD$ " + descuento.ToString("N2", formatoRD);
            lblRecargo.Text = "RD$ " + recargo.ToString("N2", formatoRD);
            lblTotal.Text = "TOTAL A PAGAR: RD$ " + total.ToString("N2", formatoRD);

            pnlResumen.Visible = true;
        }

        // Vuelve el formulario al estado inicial
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        // Pide confirmación antes de cerrar
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Deseas salir del programa?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                Close();
            }
        }

        private void EstadoInicial()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 14;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            pnlResumen.Visible = false;
            txtNombre.Focus();
        }
    }
}