using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventarioMunicipal.Forms
{
    public partial class DevolverProductoForm : Form
    {
        public decimal CantidadDevuelta { get; private set; }
        
        private NumericUpDown nudCantidad;
        private Label lblProducto, lblCantidadActual;
        private Button btnAceptar, btnCancelar;
        private readonly string _productoNombre;
        private readonly decimal _cantidadActual;

        public DevolverProductoForm(string productoNombre, decimal cantidadActual)
        {
            _productoNombre = productoNombre;
            _cantidadActual = cantidadActual;
            
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.Text = $"Devolver Producto - {_productoNombre}";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 10F);

            int labelWidth = 150;
            int controlWidth = 200;
            int controlHeight = 25;
            int spacing = 15;
            int currentY = 30;

            // Producto
            var lblProductoTitulo = new Label
            {
                Text = "Producto:",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            lblProducto = new Label
            {
                Text = _productoNombre,
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
            };
            currentY += controlHeight + spacing;

            // Cantidad actual
            var lblCantidadTitulo = new Label
            {
                Text = "Cantidad Actual:",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            lblCantidadActual = new Label
            {
                Text = $"{_cantidadActual:N2}",
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
            };
            currentY += controlHeight + spacing + 10;

            // Cantidad a devolver
            var lblCantidadDevolver = new Label
            {
                Text = "Cantidad a Devolver:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            nudCantidad = new NumericUpDown
            {
                Location = new Point(180, currentY),
                Width = 120,
                Height = controlHeight,
                Minimum = 0,
                Maximum = _cantidadActual,
                DecimalPlaces = 2,
                Increment = 1
            };
            currentY += controlHeight + spacing + 20;

            // Botones
            btnAceptar = new Button
            {
                Text = "&Aceptar",
                Location = new Point(180, currentY),
                Width = 100,
                Height = 30,
                BackColor = SystemColors.Control
            };
            btnAceptar.Click += BtnAceptar_Click;

            btnCancelar = new Button
            {
                Text = "&Cancelar",
                Location = new Point(300, currentY),
                Width = 100,
                Height = 30,
                BackColor = SystemColors.Control
            };
            btnCancelar.Click += BtnCancelar_Click;

            // Agregar controles al formulario
            this.Controls.AddRange(new Control[] {
                lblProductoTitulo, lblProducto,
                lblCantidadTitulo, lblCantidadActual,
                lblCantidadDevolver, nudCantidad,
                btnAceptar, btnCancelar
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private bool ValidarCampos()
        {
            if (nudCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad a devolver debe ser mayor a 0.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidad.Focus();
                return false;
            }

            if (nudCantidad.Value > _cantidadActual)
            {
                MessageBox.Show($"La cantidad a devolver no puede ser mayor a la cantidad actual ({_cantidadActual}).", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidad.Focus();
                return false;
            }

            return true;
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                CantidadDevuelta = nudCantidad.Value;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar la devolución: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}