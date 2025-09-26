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
    public partial class ProductosFormProfesional : Form
    {
        private readonly ProductoRepository _productoRepository;
        private DataGridView dgvProductos;
        private TextBox txtBuscar;
        private ComboBox cmbCategoriaFiltro;
        private Panel panelToolbar;
        private Panel panelSearch;
        private BindingList<Producto> productosBinding;
        private Button btnAgregar, btnEditar, btnEliminar, btnExportar, btnRefrescar;
        private Label lblTotalProductos, lblValorInventario;

        public ProductosFormProfesional()
        {
            _productoRepository = new ProductoRepository();
            InitializeComponent();
            CargarProductos();
            CargarCategorias();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.Padding = new Padding(20);

            // Panel de búsqueda y filtros
            CreateSearchPanel();
            
            // Panel de herramientas
            CreateToolbarPanel();
            
            // Panel de estadísticas
            CreateStatsPanel();
            
            // DataGridView mejorado
            CreateDataGrid();
            
            this.ResumeLayout(false);
        }

        private void CreateSearchPanel()
        {
            panelSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(20),
                BorderStyle = BorderStyle.None
            };
            panelSearch.Paint += (s, e) => DrawCardBorder(e.Graphics, panelSearch.ClientRectangle, Color.FromArgb(224, 224, 224));

            // Campo de búsqueda
            var lblBuscar = new Label
            {
                Text = "Buscar:",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            txtBuscar = new TextBox
            {
                Location = new Point(80, 12),
                Width = 300,
                Height = 30,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtBuscar.KeyPress += TxtBuscar_KeyPress;

            // Filtro por categoría
            var lblCategoria = new Label
            {
                Text = "Categoría:",
                Location = new Point(400, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            cmbCategoriaFiltro = new ComboBox
            {
                Location = new Point(480, 12),
                Width = 200,
                Height = 30,
                Font = new Font("Segoe UI", 11F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategoriaFiltro.SelectedIndexChanged += CmbCategoriaFiltro_SelectedIndexChanged;

            // Botón de búsqueda
            var btnBuscar = new Button
            {
                Text = "Buscar",
                Location = new Point(700, 12),
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            btnBuscar.Click += BtnBuscar_Click;

            // Botón limpiar filtros
            var btnLimpiar = new Button
            {
                Text = "Limpiar",
                Location = new Point(810, 12),
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(224, 224, 224),
                ForeColor = Color.FromArgb(33, 33, 33),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            btnLimpiar.Click += BtnLimpiar_Click;

            panelSearch.Controls.AddRange(new Control[] {
                lblBuscar, txtBuscar, lblCategoria, cmbCategoriaFiltro, btnBuscar, btnLimpiar
            });

            this.Controls.Add(panelSearch);
        }

        private void CreateToolbarPanel()
        {
            panelToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 10, 20, 10)
            };

            // Botones de acción
            btnAgregar = CreateToolbarButton("Agregar", Properties.Resources.add_icon, Color.FromArgb(76, 175, 80));
            btnAgregar.Location = new Point(0, 0);
            btnAgregar.Click += BtnAgregar_Click;

            btnEditar = CreateToolbarButton("Editar", Properties.Resources.edit_icon, Color.FromArgb(25, 118, 210));
            btnEditar.Location = new Point(120, 0);
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = CreateToolbarButton("Eliminar", Properties.Resources.delete_icon, Color.FromArgb(244, 67, 54));
            btnEliminar.Location = new Point(240, 0);
            btnEliminar.Click += BtnEliminar_Click;

            btnExportar = CreateToolbarButton("Exportar", Properties.Resources.export_icon, Color.FromArgb(156, 39, 176));
            btnExportar.Location = new Point(360, 0);
            btnExportar.Click += BtnExportar_Click;

            btnRefrescar = CreateToolbarButton("Refrescar", Properties.Resources.refresh_icon, Color.FromArgb(96, 125, 139));
            btnRefrescar.Location = new Point(480, 0);
            btnRefrescar.Click += BtnRefrescar_Click;

            panelToolbar.Controls.AddRange(new Control[] {
                btnAgregar, btnEditar, btnEliminar, btnExportar, btnRefrescar
            });

            this.Controls.Add(panelToolbar);
        }

        private Button CreateToolbarButton(string text, Image icon, Color backColor)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(110, 40),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F),
                Image = icon,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(10, 0, 10, 0)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(backColor, 0.1f);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.2f);

            return button;
        }

        private void CreateStatsPanel()
        {
            var panelStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 0, 20, 10)
            };

            // Estadísticas
            lblTotalProductos = new Label
            {
                Text = "Total: 0 productos",
                Location = new Point(0, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            lblValorInventario = new Label
            {
                Text = "Valor: $0.00",
                Location = new Point(200, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            panelStats.Controls.AddRange(new Control[] { lblTotalProductos, lblValorInventario });
            this.Controls.Add(panelStats);
        }

        private void CreateDataGrid()
        {
            dgvProductos = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 35 },
                ColumnHeadersHeight = 40
            };

            ConfigureDataGridView();

            // Panel contenedor para el DataGridView
            var panelGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 0, 20, 20)
            };
            panelGrid.Controls.Add(dgvProductos);

            this.Controls.Add(panelGrid);
        }

        private void ConfigureDataGridView()
        {
            dgvProductos.Columns.Clear();
            dgvProductos.AutoGenerateColumns = false;

            // Columnas
            dgvProductos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "Id",
                    HeaderText = "ID",
                    DataPropertyName = "Id",
                    Width = 60,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter },
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "CodigoInterno",
                    HeaderText = "Código",
                    DataPropertyName = "CodigoInterno",
                    Width = 100,
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Nombre",
                    HeaderText = "Producto",
                    DataPropertyName = "Nombre",
                    Width = 200,
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Categoria",
                    HeaderText = "Categoría",
                    DataPropertyName = "Categoria",
                    Width = 120,
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "CantidadDisponible",
                    HeaderText = "Cantidad",
                    DataPropertyName = "CantidadDisponible",
                    Width = 80,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "N2",
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    },
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "UnidadMedida",
                    HeaderText = "Unidad",
                    DataPropertyName = "UnidadMedida",
                    Width = 80,
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "PrecioUnitario",
                    HeaderText = "Precio Unit.",
                    DataPropertyName = "PrecioUnitario",
                    Width = 100,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "C2",
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    },
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "ValorTotal",
                    HeaderText = "Valor Total",
                    DataPropertyName = "ValorTotal",
                    Width = 100,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "C2",
                        ForeColor = Color.FromArgb(25, 118, 210),
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    },
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "FechaIngreso",
                    HeaderText = "Fecha Ingreso",
                    DataPropertyName = "FechaIngreso",
                    Width = 100,
                    DefaultCellStyle = { Format = "dd/MM/yyyy" },
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Estado",
                    HeaderText = "Estado",
                    Width = 80,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter },
                    HeaderCell = { Style = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } }
                }
            });

            // Estilo moderno
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 33, 33);
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvProductos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProductos.GridColor = Color.FromArgb(224, 224, 224);
            
            // Eventos
            dgvProductos.CellFormatting += DgvProductos_CellFormatting;
            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;
        }

        private void CargarProductos()
        {
            try
            {
                var productos = _productoRepository.GetAll();
                
                // Calcular valor total para cada producto
                foreach (var producto in productos)
                {
                    producto.ValorTotal = producto.CantidadDisponible * producto.PrecioUnitario;
                }
                
                productosBinding = new BindingList<Producto>((IList<Producto>)productos);
                dgvProductos.DataSource = productosBinding;
                
                ActualizarEstadisticas(productos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas(List<Models.Producto> productos)
        {
            throw new NotImplementedException();
        }

        private void CargarCategorias()
        {
            try
            {
                var productos = _productoRepository.GetAll();
                var categorias = productos.Select(p => p.Categoria).Distinct().OrderBy(c => c).ToList();
                
                cmbCategoriaFiltro.Items.Clear();
                cmbCategoriaFiltro.Items.Add("Todas las categorías");
                foreach (var categoria in categorias)
                {
                    cmbCategoriaFiltro.Items.Add(categoria);
                }
                cmbCategoriaFiltro.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadisticas(List<Producto> productos)
        {
            lblTotalProductos.Text = $"Total: {productos.Count} productos";
            
            decimal valorTotal = productos.Sum(p => p.CantidadDisponible * p.PrecioUnitario);
            lblValorInventario.Text = $"Valor: ${valorTotal:N2}";
        }

        private void DgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProductos.Columns[e.ColumnIndex].Name == "Estado" && e.RowIndex >= 0)
            {
                var producto = dgvProductos.Rows[e.RowIndex].DataBoundItem as Producto;
                if (producto != null)
                {
                    if (producto.CantidadDisponible == 0)
                    {
                        e.Value = "Sin Stock";
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.BackColor = Color.FromArgb(244, 67, 54);
                    }
                    else if (producto.CantidadDisponible < 10)
                    {
                        e.Value = "Crítico";
                        e.CellStyle.ForeColor = Color.FromArgb(244, 67, 54);
                        e.CellStyle.BackColor = Color.FromArgb(255, 235, 238);
                    }
                    else if (producto.CantidadDisponible < 25)
                    {
                        e.Value = "Bajo";
                        e.CellStyle.ForeColor = Color.FromArgb(255, 152, 0);
                        e.CellStyle.BackColor = Color.FromArgb(255, 243, 224);
                    }
                    else
                    {
                        e.Value = "Normal";
                        e.CellStyle.ForeColor = Color.FromArgb(76, 175, 80);
                        e.CellStyle.BackColor = Color.FromArgb(232, 245, 233);
                    }
                }
            }
        }

        private void DgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            btnEditar.Enabled = dgvProductos.SelectedRows.Count > 0;
            btnEliminar.Enabled = dgvProductos.SelectedRows.Count > 0;
        }

        private void TxtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnBuscar_Click(sender, e);
            }
        }

        private void CmbCategoriaFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            cmbCategoriaFiltro.SelectedIndex = 0;
            CargarProductos();
        }

        private void AplicarFiltros()
        {
            try
            {
                var productos = _productoRepository.GetAll();
                
                // Filtrar por búsqueda
                if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    productos = productos.FindAll(p => 
                        p.Nombre.ToLower().Contains(txtBuscar.Text.ToLower()) ||
                        p.CodigoInterno.ToLower().Contains(txtBuscar.Text.ToLower()) ||
                        p.Categoria.ToLower().Contains(txtBuscar.Text.ToLower()));
                }
                
                // Filtrar por categoría
                if (cmbCategoriaFiltro.SelectedIndex > 0)
                {
                    string categoriaSeleccionada = cmbCategoriaFiltro.SelectedItem.ToString();
                    productos = productos.FindAll(p => p.Categoria == categoriaSeleccionada);
                }
                
                // Calcular valor total
                foreach (var producto in productos)
                {
                    producto.ValorTotal = producto.CantidadDisponible * producto.PrecioUnitario;
                }
                
                productosBinding = new BindingList<Producto>((IList<Producto>)productos);
                dgvProductos.DataSource = productosBinding;
                
                ActualizarEstadisticas(productos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al aplicar filtros: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarProductos();
            CargarCategorias();
            txtBuscar.Clear();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var form = new ProductoDetalleFormProfesional();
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
                    CargarCategorias();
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
                var form = new ProductoDetalleFormProfesional(producto);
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
                        CargarCategorias();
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

            if (MessageBox.Show($"¿Está seguro que desea eliminar el producto '{productoNombre}'?\n\n" +
                "ADVERTENCIA: Esta acción no se puede deshacer.", 
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (_productoRepository.Delete(productoId))
                    {
                        CargarProductos();
                        CargarCategorias();
                        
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

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Productos_Inventario_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Productos");

                        // Encabezados
                        for (int i = 0; i < dgvProductos.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dgvProductos.Columns[i].HeaderText;
                        }

                        // Datos
                        for (int i = 0; i < dgvProductos.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvProductos.Columns.Count; j++)
                            {
                                worksheet.Cells[i + 2, j + 1].Value = dgvProductos.Rows[i].Cells[j].Value;
                            }
                        }

                        // Formato
                        worksheet.Cells[1, 1, 1, dgvProductos.Columns.Count].Style.Font.Bold = true;
                        worksheet.Cells[1, 1, 1, dgvProductos.Columns.Count].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[1, 1, 1, dgvProductos.Columns.Count].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new System.IO.FileInfo(saveFileDialog.FileName));
                    }

                    MessageBox.Show("Productos exportados correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar productos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawCardBorder(Graphics g, Rectangle rect, Color borderColor)
        {
            using (var pen = new Pen(borderColor, 1))
            {
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
            }
        }
    }

    // Agrega la propiedad PrecioUnitario a la clase Producto auxiliar
    public partial class Producto
    {
        public decimal ValorTotal { get; set; }
        public int CantidadDisponible { get; internal set; }
        public decimal PrecioUnitario { get; set; } // <-- Agregado para corregir CS1061
        public string CodigoInterno { get; internal set; }
        public string Nombre { get; internal set; }
        public string Categoria { get; internal set; }
        public string UnidadMedida { get; internal set; }
        public DateTime FechaIngreso { get; internal set; }
        public string Observaciones { get; internal set; }
        public int Id { get; internal set; }
    }
}