using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class AsignarProductoForm : Form
    {
        public int ProductoId { get; private set; }
        public decimal CantidadAsignada { get; private set; }
        
        private readonly ProductoRepository _productoRepository;
        private readonly int _departamentoId;
        private readonly string _departamentoNombre;
        
        private ComboBox cmbProductos;
        private NumericUpDown nudCantidad;
        private Label lblProductoInfo, lblCantidadDisponible;
        private Button btnAceptar, btnCancelar;

        public AsignarProductoForm(int departamentoId, string departamentoNombre)
        {
            _departamentoId = departamentoId;
            _departamentoNombre = departamentoNombre;
            _productoRepository = new ProductoRepository();
            
            InitializeComponent();
            CargarProductos();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.Text = $"Asignar Producto - {_departamentoNombre}";
            this.Size = new Size(700, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 10F);

            int labelWidth = 150;
            int controlWidth = 300;
            int controlHeight = 25;
            int spacing = 15;
            int currentY = 30;

            // Producto
            var lblProducto = new Label
            {
                Text = "Producto:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbProductos = new ComboBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProductos.SelectedIndexChanged += CmbProductos_SelectedIndexChanged;
            currentY += controlHeight + spacing;

            // Información del producto
            lblProductoInfo = new Label
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = 60,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = SystemColors.Info
            };
            currentY += 70 + spacing;

            // Cantidad disponible
            lblCantidadDisponible = new Label
            {
                Location = new Point(20, currentY),
                Width = labelWidth + controlWidth,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft
            };
            currentY += controlHeight + spacing;

            // Cantidad a asignar
            var lblCantidad = new Label
            {
                Text = "Cantidad a Asignar:*",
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
                Maximum = 1000000,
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
                lblProducto, cmbProductos,
                lblProductoInfo,
                lblCantidadDisponible,
                lblCantidad, nudCantidad,
                btnAceptar, btnCancelar
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CargarProductos()
        {
            try
            {
                var productos = _productoRepository.GetAll()
                    .Where(p => p.CantidadDisponible > 0)
                    .ToList();

                cmbProductos.DataSource = productos;
                cmbProductos.DisplayMember = "Nombre";
                cmbProductos.ValueMember = "Id";

                if (productos.Count == 0)
                {
                    MessageBox.Show("No hay productos disponibles en bodega para asignar.", 
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnAceptar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedItem is Producto producto)
            {
                ProductoId = producto.Id;
                
                lblProductoInfo.Text = $"Código: {producto.CodigoInterno}\n" +
                                     $"Categoría: {producto.Categoria}\n" +
                                     $"Unidad: {producto.UnidadMedida}\n" +
                                     $"Precio: {producto.PrecioUnitario:C2}";
                
                lblCantidadDisponible.Text = $"Cantidad disponible en bodega: {producto.CantidadDisponible:N2}";
                
                nudCantidad.Maximum = producto.CantidadDisponible;
                nudCantidad.Value = 0;
            }
        }

        private bool ValidarCampos()
        {
            if (cmbProductos.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un producto.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProductos.Focus();
                return false;
            }

            if (nudCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad a asignar debe ser mayor a 0.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidad.Focus();
                return false;
            }

            if (nudCantidad.Value > nudCantidad.Maximum)
            {
                MessageBox.Show($"La cantidad a asignar no puede ser mayor a la disponible ({nudCantidad.Maximum}).", 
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
                CantidadAsignada = nudCantidad.Value;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar la asignación: {ex.Message}", 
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