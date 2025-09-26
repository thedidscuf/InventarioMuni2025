using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class MovimientosForm : Form
    {
        private readonly MovimientoRepository _movimientoRepository;
        private DataGridView dgvMovimientos;
        private DateTimePicker dtpFechaInicio, dtpFechaFin;
        private ComboBox cmbTipoMovimiento;
        private Button btnFiltrar, btnRefrescar, btnExportar;
        private BindingList<Movimiento> movimientosBinding;

        public MovimientosForm()
        {
            _movimientoRepository = new MovimientoRepository();
            InitializeComponent();
            CargarMovimientos();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Panel superior (filtros)
            var panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                Padding = new Padding(10)
            };

            // Filtro por tipo de movimiento
            var lblTipo = new Label
            {
                Text = "Tipo de Movimiento:",
                Location = new Point(10, 15),
                Width = 120,
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbTipoMovimiento = new ComboBox
            {
                Location = new Point(140, 15),
                Width = 150,
                Height = 25,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoMovimiento.Items.AddRange(new object[] { "Todos", "ENTRADA", "SALIDA" });
            cmbTipoMovimiento.SelectedIndex = 0;

            // Filtro por fecha
            var lblFechaInicio = new Label
            {
                Text = "Fecha Inicio:",
                Location = new Point(300, 15),
                Width = 80,
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpFechaInicio = new DateTimePicker
            {
                Location = new Point(390, 15),
                Width = 120,
                Height = 25,
                Format = DateTimePickerFormat.Short
            };
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);

            var lblFechaFin = new Label
            {
                Text = "Fecha Fin:",
                Location = new Point(520, 15),
                Width = 70,
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpFechaFin = new DateTimePicker
            {
                Location = new Point(600, 15),
                Width = 120,
                Height = 25,
                Format = DateTimePickerFormat.Short
            };
            dtpFechaFin.Value = DateTime.Today;

            // Botones
            btnFiltrar = new Button
            {
                Location = new Point(740, 13),
                Width = 100,
                Height = 25,
                Text = "&Filtrar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control
            };
            btnFiltrar.Click += BtnFiltrar_Click;

            btnRefrescar = new Button
            {
                Location = new Point(850, 13),
                Width = 100,
                Height = 25,
                Text = "&Refrescar",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control
            };
            btnRefrescar.Click += BtnRefrescar_Click;

            panelSuperior.Controls.AddRange(new Control[] {
                lblTipo, cmbTipoMovimiento,
                lblFechaInicio, dtpFechaInicio,
                lblFechaFin, dtpFechaFin,
                btnFiltrar, btnRefrescar
            });

            // Panel de botones
            var panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10)
            };

            btnExportar = new Button
            {
                Location = new Point(10, 13),
                Width = 120,
                Height = 25,
                Text = "&Exportar a Excel",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control
            };
            btnExportar.Click += BtnExportar_Click;

            panelBotones.Controls.Add(btnExportar);

            // DataGridView
            dgvMovimientos = new DataGridView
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
            panelCentral.Controls.Add(dgvMovimientos);

            // Agregar controles al formulario
            this.Controls.AddRange(new Control[] { panelCentral, panelSuperior, panelBotones });

            // Configuración del formulario
            this.Text = "Movimientos de Inventario";
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 8.25F);
            this.Padding = new Padding(5);

            this.ResumeLayout(false);
        }

        private void ConfigurarDataGridView()
        {
            dgvMovimientos.Columns.Clear();

            dgvMovimientos.Columns.AddRange(new DataGridViewColumn[]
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
                    Width = 200
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "TipoMovimiento",
                    HeaderText = "Tipo",
                    DataPropertyName = "TipoMovimiento",
                    Width = 80,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Cantidad",
                    HeaderText = "Cantidad",
                    DataPropertyName = "Cantidad",
                    Width = 80,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "N2"
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "FechaMovimiento",
                    HeaderText = "Fecha y Hora",
                    DataPropertyName = "FechaMovimiento",
                    Width = 120,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "DepartamentoNombre",
                    HeaderText = "Departamento",
                    DataPropertyName = "DepartamentoNombre",
                    Width = 150
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Observaciones",
                    HeaderText = "Observaciones",
                    DataPropertyName = "Observaciones",
                    Width = 250
                }
            });

            // Estilo clásico
            dgvMovimientos.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
            dgvMovimientos.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
            dgvMovimientos.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dgvMovimientos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMovimientos.ColumnHeadersHeight = 25;
            dgvMovimientos.RowHeadersVisible = false;
            dgvMovimientos.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.ControlLight;

            // Colores para tipos de movimiento
            dgvMovimientos.CellFormatting += DgvMovimientos_CellFormatting;
        }

        private void DgvMovimientos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvMovimientos.Columns["TipoMovimiento"].Index && e.Value != null)
            {
                var tipoMovimiento = e.Value.ToString();
                if (tipoMovimiento == "ENTRADA")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.DarkGreen;
                }
                else if (tipoMovimiento == "SALIDA")
                {
                    e.CellStyle.BackColor = Color.LightPink;
                    e.CellStyle.ForeColor = Color.DarkRed;
                }
            }
        }

        private void CargarMovimientos()
        {
            try
            {
                var movimientos = _movimientoRepository.GetAll();
                movimientosBinding = new BindingList<Movimiento>(movimientos);
                dgvMovimientos.DataSource = movimientosBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar movimientos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                var fechaInicio = dtpFechaInicio.Value.Date;
                var fechaFin = dtpFechaFin.Value.Date.AddDays(1).AddTicks(-1);
                var tipoMovimiento = cmbTipoMovimiento.SelectedItem?.ToString();

                var movimientos = _movimientoRepository.GetByDateRange(fechaInicio, fechaFin);

                // Filtrar por tipo si no es "Todos"
                if (tipoMovimiento != "Todos")
                {
                    movimientos = movimientos.FindAll(m => m.TipoMovimiento == tipoMovimiento);
                }

                movimientosBinding = new BindingList<Movimiento>(movimientos);
                dgvMovimientos.DataSource = movimientosBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar movimientos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            cmbTipoMovimiento.SelectedIndex = 0;
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);
            dtpFechaFin.Value = DateTime.Today;
            CargarMovimientos();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Movimientos_Inventario_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Movimientos");

                        // Encabezados
                        worksheet.Cells[1, 1].Value = "ID";
                        worksheet.Cells[1, 2].Value = "Producto";
                        worksheet.Cells[1, 3].Value = "Tipo";
                        worksheet.Cells[1, 4].Value = "Cantidad";
                        worksheet.Cells[1, 5].Value = "Fecha y Hora";
                        worksheet.Cells[1, 6].Value = "Departamento";
                        worksheet.Cells[1, 7].Value = "Observaciones";

                        // Datos
                        for (int i = 0; i < movimientosBinding.Count; i++)
                        {
                            var movimiento = movimientosBinding[i];
                            worksheet.Cells[i + 2, 1].Value = movimiento.Id;
                            worksheet.Cells[i + 2, 2].Value = movimiento.ProductoNombre;
                            worksheet.Cells[i + 2, 3].Value = movimiento.TipoMovimiento;
                            worksheet.Cells[i + 2, 4].Value = movimiento.Cantidad;
                            worksheet.Cells[i + 2, 5].Value = movimiento.FechaMovimiento;
                            worksheet.Cells[i + 2, 6].Value = movimiento.DepartamentoNombre;
                            worksheet.Cells[i + 2, 7].Value = movimiento.Observaciones;
                        }

                        // Formato
                        worksheet.Cells[1, 1, 1, 7].Style.Font.Bold = true;
                        worksheet.Cells[1, 1, 1, 7].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[1, 1, 1, 7].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new System.IO.FileInfo(saveFileDialog.FileName));
                    }

                    MessageBox.Show("Reporte exportado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar reporte: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}