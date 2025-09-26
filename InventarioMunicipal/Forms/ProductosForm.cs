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
    public partial class ProductosForm : Form
    {
        private readonly ProductoRepository _productoRepository;
        private DataGridView dgvProductos;
        private TextBox txtBuscar;
        private Button btnBuscar, btnAgregar, btnEditar, btnEliminar, btnRefrescar;
        private BindingList<InventarioMunicipal.Models.Producto> productosBinding;

        public ProductosForm()
        {
            _productoRepository = new ProductoRepository();
            InitializeComponent();
            CargarProductos();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Panel superior (búsqueda y botones)
            var panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10)
            };

            // Campo de búsqueda
            txtBuscar = new TextBox
            {
                Location = new Point(10, 15),
                Width = 300,
                Font = new Font("Microsoft Sans Serif", 10F)
            };
            txtBuscar.KeyPress += TxtBuscar_KeyPress;

            // Botón Buscar
            btnBuscar = new Button
            {
                Location = new Point(320, 13),
                Width = 100,
                Height = 25,
                Text = "&Buscar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control,
                FlatStyle = FlatStyle.Standard
            };
            btnBuscar.Click += BtnBuscar_Click;

            // Botón Refrescar
            btnRefrescar = new Button
            {
                Location = new Point(430, 13),
                Width = 100,
                Height = 25,
                Text = "&Refrescar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control,
                FlatStyle = FlatStyle.Standard
            };
            btnRefrescar.Click += BtnRefrescar_Click;

            // Botones de acción
            btnAgregar = new Button
            {
                Location = new Point(10, 13),
                Width = 100,
                Height = 25,
                Text = "&Agregar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control,
                FlatStyle = FlatStyle.Standard
            };
            btnAgregar.Click += BtnAgregar_Click;

            btnEditar = new Button
            {
                Location = new Point(120, 13),
                Width = 100,
                Height = 25,
                Text = "&Editar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control,
                FlatStyle = FlatStyle.Standard
            };
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button
            {
                Location = new Point(230, 13),
                Width = 100,
                Height = 25,
                Text = "&Eliminar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control,
                FlatStyle = FlatStyle.Standard
            };
            btnEliminar.Click += BtnEliminar_Click;

            // Panel de botones
            var panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10)
            };
            panelBotones.Controls.AddRange(new Control[] { btnAgregar, btnEditar, btnEliminar });

            // DataGridView
            dgvProductos = new DataGridView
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

            // Configurar columnas del DataGridView
            ConfigurarDataGridView();

            // Panel central
            var panelCentral = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            panelCentral.Controls.Add(dgvProductos);

            // Agregar controles al formulario
            panelSuperior.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, btnRefrescar });
            this.Controls.AddRange(new Control[] { panelCentral, panelSuperior, panelBotones });

            // Configuración del formulario
            this.Text = "Gestión de Productos";
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 8.25F);
            this.Padding = new Padding(5);

            this.ResumeLayout(false);
        }

        private void ConfigurarDataGridView()
        {
            dgvProductos.Columns.Clear();

            dgvProductos.Columns.AddRange(new DataGridViewColumn[]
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
                    Name = "CodigoInterno",
                    HeaderText = "Código Interno",
                    DataPropertyName = "CodigoInterno",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Nombre",
                    HeaderText = "Nombre del Producto",
                    DataPropertyName = "Nombre",
                    Width = 200
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Categoria",
                    HeaderText = "Categoría",
                    DataPropertyName = "Categoria",
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "CantidadDisponible",
                    HeaderText = "Cantidad Disponible",
                    DataPropertyName = "CantidadDisponible",
                    Width = 80,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "UnidadMedida",
                    HeaderText = "Unidad de Medida",
                    DataPropertyName = "UnidadMedida",
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "PrecioUnitario",
                    HeaderText = "Precio Unitario",
                    DataPropertyName = "PrecioUnitario",
                    Width = 80,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "C2"
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "FechaIngreso",
                    HeaderText = "Fecha de Ingreso",
                    DataPropertyName = "FechaIngreso",
                    Width = 100,
                    DefaultCellStyle = { Format = "dd/MM/yyyy" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Observaciones",
                    HeaderText = "Observaciones",
                    DataPropertyName = "Observaciones",
                    Width = 150
                }
            });

            // Estilo clásico para el DataGridView
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dgvProductos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProductos.ColumnHeadersHeight = 25;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.ControlLight;
        }

        private void CargarProductos()
        {
            try
            {
                var productos = _productoRepository.GetAll();
                productosBinding = new BindingList<InventarioMunicipal.Models.Producto>(productos);
                dgvProductos.DataSource = productosBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                CargarProductos();
                return;
            }

            try
            {
                var productos = _productoRepository.Search(txtBuscar.Text);
                productosBinding = new BindingList<InventarioMunicipal.Models.Producto>(productos);
                dgvProductos.DataSource = productosBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar productos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnBuscar_Click(sender, e);
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarProductos();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var form = new ProductoDetalleForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Conversión explícita de Forms.Producto a Models.Producto
                    var producto = new InventarioMunicipal.Models.Producto
                    {
                        Id = form.Producto.Id,
                        CodigoInterno = form.Producto.CodigoInterno,
                        Nombre = form.Producto.Nombre,
                        Categoria = form.Producto.Categoria,
                        CantidadDisponible = form.Producto.CantidadDisponible,
                        UnidadMedida = form.Producto.UnidadMedida,
                        PrecioUnitario = form.Producto.PrecioUnitario,
                        FechaIngreso = form.Producto.FechaIngreso,
                        Observaciones = form.Producto.Observaciones
                    };
                    _productoRepository.Add(producto);
                    CargarProductos();
                    MessageBox.Show("Producto agregado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar producto: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un producto para editar.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productoId = (int)dgvProductos.SelectedRows[0].Cells["Id"].Value;
            var producto = _productoRepository.GetById(productoId);

            if (producto != null)
            {
                var form = new ProductoDetalleForm(producto);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Conversión explícita de Forms.Producto a Models.Producto
                        var productoEditado = new InventarioMunicipal.Models.Producto
                        {
                            Id = form.Producto.Id,
                            CodigoInterno = form.Producto.CodigoInterno,
                            Nombre = form.Producto.Nombre,
                            Categoria = form.Producto.Categoria,
                            CantidadDisponible = form.Producto.CantidadDisponible,
                            UnidadMedida = form.Producto.UnidadMedida,
                            PrecioUnitario = form.Producto.PrecioUnitario,
                            FechaIngreso = form.Producto.FechaIngreso,
                            Observaciones = form.Producto.Observaciones
                        };
                        _productoRepository.Update(productoEditado);
                        CargarProductos();
                        MessageBox.Show("Producto actualizado correctamente.", 
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al actualizar producto: {ex.Message}", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un producto para eliminar.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productoId = (int)dgvProductos.SelectedRows[0].Cells["Id"].Value;
            var productoNombre = dgvProductos.SelectedRows[0].Cells["Nombre"].Value.ToString();

            if (MessageBox.Show($"¿Está seguro que desea eliminar el producto '{productoNombre}'?", 
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_productoRepository.Delete(productoId))
                    {
                        CargarProductos();
                        MessageBox.Show("Producto eliminado correctamente.", 
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el producto.", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar producto: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}