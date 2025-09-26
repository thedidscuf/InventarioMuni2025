using System;
using System.Drawing;
using System.Windows.Forms;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class ProductoDetalleForm : Form
    {
        public Producto Producto { get; private set; }
        private bool esEdicion;

        // Controles del formulario
        private TextBox txtCodigoInterno, txtNombre, txtCategoria, txtUnidadMedida, txtPrecioUnitario, txtObservaciones;
        private NumericUpDown nudCantidadDisponible;
        private DateTimePicker dtpFechaIngreso;
        private Button btnAceptar, btnCancelar;
        private Models.Producto producto;

        public ProductoDetalleForm(Producto producto = null)
        {
            esEdicion = producto != null;
            Producto = producto ?? new Producto();
            
            InitializeComponent();
            CargarDatos();
        }

        public ProductoDetalleForm(Models.Producto producto)
        {
            this.producto = producto;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.Text = esEdicion ? "Editar Producto" : "Agregar Producto";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 10F);

            // Crear controles
            CrearControles();
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CrearControles()
        {
            int labelWidth = 150;
            int controlWidth = 300;
            int controlHeight = 25;
            int spacing = 10;
            int currentY = 20;

            // Código Interno
            var lblCodigoInterno = new Label
            {
                Text = "Código Interno:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtCodigoInterno = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Nombre
            var lblNombre = new Label
            {
                Text = "Nombre del Producto:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtNombre = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Categoría
            var lblCategoria = new Label
            {
                Text = "Categoría:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtCategoria = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Cantidad Disponible
            var lblCantidad = new Label
            {
                Text = "Cantidad Disponible:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            nudCantidadDisponible = new NumericUpDown
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Minimum = 0,
                Maximum = 1000000,
                DecimalPlaces = 2
            };
            currentY += controlHeight + spacing;

            // Unidad de Medida
            var lblUnidadMedida = new Label
            {
                Text = "Unidad de Medida:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtUnidadMedida = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Precio Unitario
            var lblPrecioUnitario = new Label
            {
                Text = "Precio Unitario:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtPrecioUnitario = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Fecha de Ingreso
            var lblFechaIngreso = new Label
            {
                Text = "Fecha de Ingreso:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpFechaIngreso = new DateTimePicker
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Format = DateTimePickerFormat.Short
            };
            currentY += controlHeight + spacing;

            // Observaciones
            var lblObservaciones = new Label
            {
                Text = "Observaciones:",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtObservaciones = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = 60,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            currentY += 70 + spacing;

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
                lblCodigoInterno, txtCodigoInterno,
                lblNombre, txtNombre,
                lblCategoria, txtCategoria,
                lblCantidad, nudCantidadDisponible,
                lblUnidadMedida, txtUnidadMedida,
                lblPrecioUnitario, txtPrecioUnitario,
                lblFechaIngreso, dtpFechaIngreso,
                lblObservaciones, txtObservaciones,
                btnAceptar, btnCancelar
            });
        }

        private void CargarDatos()
        {
            if (esEdicion)
            {
                txtCodigoInterno.Text = Producto.CodigoInterno;
                txtNombre.Text = Producto.Nombre;
                txtCategoria.Text = Producto.Categoria;
                nudCantidadDisponible.Value = Producto.CantidadDisponible;
                txtUnidadMedida.Text = Producto.UnidadMedida;
                txtPrecioUnitario.Text = Producto.PrecioUnitario.ToString();
                dtpFechaIngreso.Value = Producto.FechaIngreso;
                txtObservaciones.Text = Producto.Observaciones;
            }
            else
            {
                dtpFechaIngreso.Value = DateTime.Today;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoInterno.Text))
            {
                MessageBox.Show("El código interno es obligatorio.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoInterno.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MessageBox.Show("La categoría es obligatoria.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoria.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUnidadMedida.Text))
            {
                MessageBox.Show("La unidad de medida es obligatoria.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnidadMedida.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("El precio unitario debe ser un número válido mayor o igual a 0.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioUnitario.Focus();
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
                Producto.CodigoInterno = txtCodigoInterno.Text.Trim();
                Producto.Nombre = txtNombre.Text.Trim();
                Producto.Categoria = txtCategoria.Text.Trim();
                Producto.CantidadDisponible = (int)nudCantidadDisponible.Value;
                Producto.UnidadMedida = txtUnidadMedida.Text.Trim();
                Producto.PrecioUnitario = decimal.Parse(txtPrecioUnitario.Text);
                Producto.FechaIngreso = dtpFechaIngreso.Value;
                Producto.Observaciones = txtObservaciones.Text.Trim();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar los datos: {ex.Message}", 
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