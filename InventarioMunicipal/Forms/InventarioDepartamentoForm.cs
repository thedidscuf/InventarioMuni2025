using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class InventarioDepartamentoForm : Form
    {
        private readonly InventarioDepartamentoRepository _inventarioRepository;
        private readonly ProductoRepository _productoRepository;
        private readonly MovimientoRepository _movimientoRepository;
        private readonly int _departamentoId;
        private readonly string _departamentoNombre;
        
        private DataGridView dgvInventario;
        private Button btnAsignarProducto, btnDevolverProducto, btnRefrescar;
        private BindingList<InventarioDepartamento> inventarioBinding;

        public InventarioDepartamentoForm(int departamentoId, string departamentoNombre)
        {
            _departamentoId = departamentoId;
            _departamentoNombre = departamentoNombre;
            _inventarioRepository = new InventarioDepartamentoRepository();
            _productoRepository = new ProductoRepository();
            _movimientoRepository = new MovimientoRepository();
            
            InitializeComponent();
            CargarInventario();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.Text = $"Inventario - {_departamentoNombre}";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 8.25F);

            // Panel superior
            var panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10)
            };

            // Etiqueta del departamento
            var lblDepartamento = new Label
            {
                Text = $"Departamento: {_departamentoNombre}",
                Location = new Point(10, 15),
                Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold),
                AutoSize = true
            };

            // Botón Refrescar
            btnRefrescar = new Button
            {
                Location = new Point(400, 13),
                Width = 100,
                Height = 25,
                Text = "&Refrescar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control
            };
            btnRefrescar.Click += BtnRefrescar_Click;

            panelSuperior.Controls.AddRange(new Control[] { lblDepartamento, btnRefrescar });

            // Panel de botones
            var panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10)
            };

            btnAsignarProducto = new Button
            {
                Location = new Point(10, 13),
                Width = 150,
                Height = 25,
                Text = "&Asignar Producto",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control
            };
            btnAsignarProducto.Click += BtnAsignarProducto_Click;

            btnDevolverProducto = new Button
            {
                Location = new Point(170, 13),
                Width = 150,
                Height = 25,
                Text = "&Devolver a Bodega",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control
            };
            btnDevolverProducto.Click += BtnDevolverProducto_Click;

            panelBotones.Controls.AddRange(new Control[] { btnAsignarProducto, btnDevolverProducto });

            // DataGridView
            dgvInventario = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = SystemColors.Window,
                BorderStyle = BorderStyle.Fixed3D,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            ConfigurarDataGridView();

            // Panel central
            var panelCentral = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            panelCentral.Controls.Add(dgvInventario);

            // Agregar controles al formulario
            this.Controls.AddRange(new Control[] { panelCentral, panelSuperior, panelBotones });

            this.ResumeLayout(false);
        }

        private void ConfigurarDataGridView()
        {
            dgvInventario.Columns.Clear();

            dgvInventario.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "Id",
                    HeaderText = "ID",
                    DataPropertyName = "Id",
                    Width = 50,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "ProductoNombre",
                    HeaderText = "Producto",
                    DataPropertyName = "ProductoNombre",
                    Width = 250
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "CantidadAsignada",
                    HeaderText = "Cantidad Asignada",
                    DataPropertyName = "CantidadAsignada",
                    Width = 120,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "N2"
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "DepartamentoNombre",
                    HeaderText = "Departamento",
                    DataPropertyName = "DepartamentoNombre",
                    Width = 200
                }
            });

            // Estilo clásico
            dgvInventario.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
            dgvInventario.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
            dgvInventario.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dgvInventario.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInventario.ColumnHeadersHeight = 25;
            dgvInventario.RowHeadersVisible = false;
            dgvInventario.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.ControlLight;
        }

        private void CargarInventario()
        {
            try
            {
                var inventario = _inventarioRepository.GetByDepartamento(_departamentoId);
                inventarioBinding = new BindingList<InventarioDepartamento>(inventario);
                dgvInventario.DataSource = inventarioBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar inventario: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarInventario();
        }

        private void BtnAsignarProducto_Click(object sender, EventArgs e)
        {
            var form = new AsignarProductoForm(_departamentoId, _departamentoNombre);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Registrar el movimiento de salida de bodega
                    _movimientoRepository.RegistrarMovimiento(
                        form.ProductoId, 
                        "SALIDA", 
                        form.CantidadAsignada, 
                        $"Asignación a departamento: {_departamentoNombre}",
                        _departamentoId);

                    // Asignar el producto al departamento
                    _inventarioRepository.AsignarProducto(
                        form.ProductoId, 
                        _departamentoId, 
                        form.CantidadAsignada);

                    // Actualizar la cantidad en el inventario general
                    var producto = _productoRepository.GetById(form.ProductoId);
                    if (producto != null)
                    {
                        _productoRepository.UpdateCantidad(
                            form.ProductoId, 
                            producto.CantidadDisponible - form.CantidadAsignada);
                    }

                    CargarInventario();
                    MessageBox.Show("Producto asignado correctamente al departamento.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al asignar producto: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDevolverProducto_Click(object sender, EventArgs e)
        {
            if (dgvInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un producto para devolver a bodega.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var inventarioId = (int)dgvInventario.SelectedRows[0].Cells["Id"].Value;
            var productoNombre = dgvInventario.SelectedRows[0].Cells["ProductoNombre"].Value.ToString();
            var cantidadActual = (decimal)dgvInventario.SelectedRows[0].Cells["CantidadAsignada"].Value;

            var form = new DevolverProductoForm(productoNombre, cantidadActual);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Obtener el ProductoId desde el inventario
                    var productoId = _inventarioRepository.GetByDepartamento(_departamentoId)
                        .FirstOrDefault(i => i.Id == inventarioId)?.ProductoId ?? 0;

                    if (productoId == 0)
                    {
                        MessageBox.Show("No se pudo encontrar el producto.", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Registrar el movimiento de entrada a bodega
                    _movimientoRepository.RegistrarMovimiento(
                        productoId, 
                        "ENTRADA", 
                        form.CantidadDevuelta, 
                        $"Devolución desde departamento: {_departamentoNombre}");

                    // Descontar del inventario del departamento
                    _inventarioRepository.DescontarProducto(
                        productoId, 
                        _departamentoId, 
                        form.CantidadDevuelta);

                    // Sumar al inventario general
                    var producto = _productoRepository.GetById(productoId);
                    if (producto != null)
                    {
                        _productoRepository.UpdateCantidad(
                            productoId, 
                            producto.CantidadDisponible + form.CantidadDevuelta);
                    }

                    CargarInventario();
                    MessageBox.Show("Producto devuelto a bodega correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al devolver producto: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}