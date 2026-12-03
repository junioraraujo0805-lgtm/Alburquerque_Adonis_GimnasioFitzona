using System.Drawing;
using System.Windows.Forms;

namespace FitZona___Inscripción
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            label10 = new Label();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudEdad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            grpPlan = new GroupBox();
            rbPremium = new RadioButton();
            rbEstandar = new RadioButton();
            rbBasico = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            grpPago = new GroupBox();
            rbTransferencia = new RadioButton();
            rbTarjeta = new RadioButton();
            rbEfectivo = new RadioButton();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Blue;
            pnlEncabezado.Controls.Add(label10);
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Location = new Point(-2, 2);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(802, 100);
            pnlEncabezado.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(14, 70);
            label10.Name = "label10";
            label10.Size = new Size(240, 21);
            label10.TabIndex = 2;
            label10.Text = "Adonis Alburquerque 2025-3296";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(291, 55);
            label2.Name = "label2";
            label2.Size = new Size(250, 21);
            label2.TabIndex = 1;
            label2.Text = "Formulario de inscripción mensual";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(291, 7);
            label1.Name = "label1";
            label1.Size = new Size(281, 48);
            label1.TabIndex = 0;
            label1.Text = "GIMNASIO FITZONA";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(label3);
            grpCliente.Location = new Point(12, 108);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(677, 100);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(375, 68);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(120, 23);
            nudEdad.TabIndex = 5;
            nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(120, 62);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(120, 23);
            txtTelefono.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(120, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(438, 23);
            txtNombre.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(305, 70);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 2;
            label5.Text = "Edad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 65);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 1;
            label4.Text = "Teléfono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 35);
            label3.Name = "label3";
            label3.Size = new Size(112, 15);
            label3.TabIndex = 0;
            label3.Text = "Nombre completo:";
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPlan.Location = new Point(18, 214);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(232, 109);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbPremium.Location = new Point(14, 82);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(74, 19);
            rbPremium.TabIndex = 2;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premium";
            rbPremium.UseVisualStyleBackColor = true;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbEstandar.Location = new Point(14, 57);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(70, 19);
            rbEstandar.TabIndex = 1;
            rbEstandar.TabStop = true;
            rbEstandar.Text = "Estándar";
            rbEstandar.UseVisualStyleBackColor = true;
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbBasico.Location = new Point(14, 32);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(63, 19);
            rbBasico.TabIndex = 0;
            rbBasico.TabStop = true;
            rbBasico.Text = "Básico";
            rbBasico.UseVisualStyleBackColor = true;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpServicios.Location = new Point(256, 214);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(218, 109);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkSpinning.Location = new Point(15, 82);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(124, 19);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkCasillero.Location = new Point(15, 57);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(71, 19);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkEntrenador.Location = new Point(15, 32);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(132, 19);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPago.Location = new Point(480, 214);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(209, 109);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTransferencia.Location = new Point(16, 82);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(95, 19);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTarjeta.Location = new Point(16, 57);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(60, 19);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbEfectivo.Location = new Point(16, 32);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(67, 19);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(label6);
            pnlResumen.Location = new Point(-2, 365);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(802, 128);
            pnlResumen.TabIndex = 5;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Blue;
            lblTotal.Location = new Point(55, 81);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(96, 30);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "RD$ 0.00";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecargo.Location = new Point(208, 63);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(74, 21);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescuento.Location = new Point(208, 40);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(74, 21);
            lblDescuento.TabIndex = 4;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(208, 17);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(74, 21);
            lblSubtotal.TabIndex = 3;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(55, 60);
            label8.Name = "label8";
            label8.Size = new Size(76, 21);
            label8.TabIndex = 2;
            label8.Text = "Recargo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(54, 38);
            label7.Name = "label7";
            label7.Size = new Size(95, 21);
            label7.TabIndex = 1;
            label7.Text = "Descuento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(54, 17);
            label6.Name = "label6";
            label6.Size = new Size(79, 21);
            label6.TabIndex = 0;
            label6.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.Blue;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(-2, 499);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(802, 86);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(520, 30);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(151, 40);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(303, 30);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(173, 40);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(68, 30);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(167, 40);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 581);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpPago);
            Controls.Add(grpServicios);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "FitZona - Inscripción";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label label1;
        private Label label2;
        private GroupBox grpCliente;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private NumericUpDown nudEdad;
        private GroupBox grpPlan;
        private GroupBox grpServicios;
        private GroupBox grpPago;
        private RadioButton rbPremium;
        private RadioButton rbEstandar;
        private RadioButton rbBasico;
        private CheckBox chkSpinning;
        private CheckBox chkCasillero;
        private CheckBox chkEntrenador;
        private RadioButton rbTransferencia;
        private RadioButton rbTarjeta;
        private RadioButton rbEfectivo;
        private Panel pnlResumen;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblTotal;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
        private Label label10;
    }
}