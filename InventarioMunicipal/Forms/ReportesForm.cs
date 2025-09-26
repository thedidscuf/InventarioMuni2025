using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace InventarioMunicipal.Forms
{
    public partial class ReportesForm : Form
    {
        private readonly ProductoRepository _productoRepository;
        private readonly DepartamentoRepository _departamentoRepository;
        private readonly InventarioDepartamentoRepository _inventarioRepository;
        private readonly MovimientoRepository _movimientoRepository;

        private Button btnReporteGeneral, btnReporteDepartamentos, btnReporteMovimientos;
        private DateTimePicker dtpFechaInicio, dtpFechaFin;
        private ComboBox cmbDepartamento;

        public ReportesForm()
        {
            _productoRepository = new ProductoRepository();
            _departamentoRepository = new DepartamentoRepository();
            _inventarioRepository = new InventarioDepartamentoRepository();
            _movimientoRepository = new MovimientoRepository();
            
            InitializeComponent();
            CargarDepartamentos();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.Text = "Generación de Reportes";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 10F);

            // Panel principal
            var panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Título
            var lblTitulo = new Label
            {
                Text = "Generación de Reportes",
                Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Grupo de filtros
            var groupBoxFiltros = new GroupBox
            {
                Text = "Filtros de Fecha",
                Location = new Point(20, 70),
                Width = 740,
                Height = 120
            };

            // Fecha inicio
            var lblFechaInicio = new Label
            {
                Text = "Fecha Inicio:",
                Location = new Point(20, 30),
                Width = 100,
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpFechaInicio = new DateTimePicker
            {
                Location = new Point(130, 30),
                Width = 150,
                Format = DateTimePickerFormat.Short
            };
            dtpFechaInicio.Value = DateTime.Today.AddDays(-30);

            // Fecha fin
            var lblFechaFin = new Label
            {
                Text = "Fecha Fin:",
                Location = new Point(300, 30),
                Width = 80,
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpFechaFin = new DateTimePicker
            {
                Location = new Point(390, 30),
                Width = 150,
                Format = DateTimePickerFormat.Short
            };
            dtpFechaFin.Value = DateTime.Today;

            // Departamento (para reportes específicos)
            var lblDepartamento = new Label
            {
                Text = "Departamento:",
                Location = new Point(20, 70),
                Width = 100,
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbDepartamento = new ComboBox
            {
                Location = new Point(130, 70),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            groupBoxFiltros.Controls.AddRange(new Control[] {
                lblFechaInicio, dtpFechaInicio,
                lblFechaFin, dtpFechaFin,
                lblDepartamento, cmbDepartamento
            });

            // Grupo de reportes
            var groupBoxReportes = new GroupBox
            {
                Text = "Tipos de Reporte",
                Location = new Point(20, 210),
                Width = 740,
                Height = 200
            };

            // Botón Reporte General
            btnReporteGeneral = new Button
            {
                Location = new Point(50, 40),
                Width = 200,
                Height = 40,
                Text = "Inventario General",
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold),
                BackColor = SystemColors.Control
            };
            btnReporteGeneral.Click += BtnReporteGeneral_Click;

            // Botón Reporte por Departamentos
            btnReporteDepartamentos = new Button
            {
                Location = new Point(270, 40),
                Width = 200,
                Height = 40,
                Text = "Inventario por Departamentos",
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold),
                BackColor = SystemColors.Control
            };
            btnReporteDepartamentos.Click += BtnReporteDepartamentos_Click;

            // Botón Reporte de Movimientos
            btnReporteMovimientos = new Button
            {
                Location = new Point(490, 40),
                Width = 200,
                Height = 40,
                Text = "Movimientos",
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold),
                BackColor = SystemColors.Control
            };
            btnReporteMovimientos.Click += BtnReporteMovimientos_Click;

            groupBoxReportes.Controls.AddRange(new Control[] {
                btnReporteGeneral,
                btnReporteDepartamentos,
                btnReporteMovimientos
            });

            // Información adicional
            var lblInfo = new Label
            {
                Text = "Los reportes se generarán en formato Excel (.xlsx) y contendrán:\n\n" +
                       "• Inventario General: Listado completo de todos los productos en bodega\n" +
                       "• Inventario por Departamentos: Productos asignados a cada departamento\n" +
                       "• Movimientos: Registro de todas las entradas y salidas del período seleccionado",
                Location = new Point(20, 430),
                Width = 740,
                Height = 100,
                Font = new Font("Microsoft Sans Serif", 9F)
            };

            // Agregar controles al panel principal
            panelPrincipal.Controls.AddRange(new Control[] {
                lblTitulo,
                groupBoxFiltros,
                groupBoxReportes,
                lblInfo
            });

            // Agregar panel al formulario
            this.Controls.Add(panelPrincipal);

            this.ResumeLayout(false);
        }

        private void CargarDepartamentos()
        {
            try
            {
                var departamentos = _departamentoRepository.GetAll();
                cmbDepartamento.DataSource = departamentos;
                cmbDepartamento.DisplayMember = "Nombre";
                cmbDepartamento.ValueMember = "Id";
                cmbDepartamento.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar departamentos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReporteGeneral_Click(object sender, EventArgs e)
        {
            try
            {
                var productos = _productoRepository.GetAll();
                
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Inventario_General_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Inventario General");

                        // Encabezados
                        worksheet.Cells[1, 1].Value = "REPORTE DE INVENTARIO GENERAL";
                        worksheet.Cells[1, 1].Style.Font.Size = 16;
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[2, 1].Value = $"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}";
                        worksheet.Cells[2, 1].Style.Font.Size = 12;

                        // Espacio
                        worksheet.Cells[4, 1].Value = "ID";
                        worksheet.Cells[4, 2].Value = "Código Interno";
                        worksheet.Cells[4, 3].Value = "Nombre del Producto";
                        worksheet.Cells[4, 4].Value = "Categoría";
                        worksheet.Cells[4, 5].Value = "Cantidad Disponible";
                        worksheet.Cells[4, 6].Value = "Unidad de Medida";
                        worksheet.Cells[4, 7].Value = "Precio Unitario";
                        worksheet.Cells[4, 8].Value = "Valor Total";
                        worksheet.Cells[4, 9].Value = "Fecha de Ingreso";
                        worksheet.Cells[4, 10].Value = "Observaciones";

                        decimal valorTotalGeneral = 0;

                        // Datos
                        for (int i = 0; i < productos.Count; i++)
                        {
                            var producto = productos[i];
                            var valorTotal = producto.CantidadDisponible * producto.PrecioUnitario;
                            valorTotalGeneral += valorTotal;

                            worksheet.Cells[i + 5, 1].Value = producto.Id;
                            worksheet.Cells[i + 5, 2].Value = producto.CodigoInterno;
                            worksheet.Cells[i + 5, 3].Value = producto.Nombre;
                            worksheet.Cells[i + 5, 4].Value = producto.Categoria;
                            worksheet.Cells[i + 5, 5].Value = producto.CantidadDisponible;
                            worksheet.Cells[i + 5, 6].Value = producto.UnidadMedida;
                            worksheet.Cells[i + 5, 7].Value = producto.PrecioUnitario;
                            worksheet.Cells[i + 5, 8].Value = valorTotal;
                            worksheet.Cells[i + 5, 9].Value = producto.FechaIngreso;
                            worksheet.Cells[i + 5, 10].Value = producto.Observaciones;
                        }

                        // Resumen
                        int filaResumen = productos.Count + 7;
                        worksheet.Cells[filaResumen, 7].Value = "VALOR TOTAL:";
                        worksheet.Cells[filaResumen, 7].Style.Font.Bold = true;
                        worksheet.Cells[filaResumen, 8].Value = valorTotalGeneral;
                        worksheet.Cells[filaResumen, 8].Style.Font.Bold = true;

                        // Formato
                        worksheet.Cells[4, 1, 4, 10].Style.Font.Bold = true;
                        worksheet.Cells[4, 1, 4, 10].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[4, 1, 4, 10].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        worksheet.Cells[5, 7, productos.Count + 4, 8].Style.Numberformat.Format = "$#,##0.00";
                        worksheet.Cells[5, 5, productos.Count + 4, 5].Style.Numberformat.Format = "#,##0.00";
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MessageBox.Show("Reporte de inventario general exportado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte general: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReporteDepartamentos_Click(object sender, EventArgs e)
        {
            try
            {
                var departamentos = _departamentoRepository.GetAll();
                var inventarioDepartamentos = _inventarioRepository.GetAllWithDetails();
                
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Inventario_Departamentos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new ExcelPackage())
                    {
                        // Hoja de resumen
                        var worksheetResumen = package.Workbook.Worksheets.Add("Resumen Departamentos");
                        
                        worksheetResumen.Cells[1, 1].Value = "INVENTARIO POR DEPARTAMENTOS";
                        worksheetResumen.Cells[1, 1].Style.Font.Size = 16;
                        worksheetResumen.Cells[1, 1].Style.Font.Bold = true;
                        worksheetResumen.Cells[2, 1].Value = $"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}";

                        worksheetResumen.Cells[4, 1].Value = "Departamento";
                        worksheetResumen.Cells[4, 2].Value = "Encargado";
                        worksheetResumen.Cells[4, 3].Value = "Total Productos";
                        worksheetResumen.Cells[4, 4].Value = "Valor Asignado";

                        int fila = 5;
                        foreach (var departamento in departamentos)
                        {
                            var productosDepartamento = inventarioDepartamentos.FindAll(i => i.DepartamentoId == departamento.Id);
                            int totalProductos = productosDepartamento.Count;
                            
                            worksheetResumen.Cells[fila, 1].Value = departamento.Nombre;
                            worksheetResumen.Cells[fila, 2].Value = departamento.Encargado;
                            worksheetResumen.Cells[fila, 3].Value = totalProductos;
                            fila++;
                        }

                        // Hoja de detalle por departamento
                        var worksheetDetalle = package.Workbook.Worksheets.Add("Detalle Productos");
                        
                        worksheetDetalle.Cells[1, 1].Value = "DETALLE DE PRODUCTOS POR DEPARTAMENTO";
                        worksheetDetalle.Cells[1, 1].Style.Font.Size = 16;
                        worksheetDetalle.Cells[1, 1].Style.Font.Bold = true;
                        worksheetDetalle.Cells[2, 1].Value = $"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}";

                        worksheetDetalle.Cells[4, 1].Value = "Departamento";
                        worksheetDetalle.Cells[4, 2].Value = "Producto";
                        worksheetDetalle.Cells[4, 3].Value = "Categoría";
                        worksheetDetalle.Cells[4, 4].Value = "Cantidad Asignada";
                        worksheetDetalle.Cells[4, 5].Value = "Unidad";

                        fila = 5;
                        foreach (var item in inventarioDepartamentos)
                        {
                            worksheetDetalle.Cells[fila, 1].Value = item.DepartamentoNombre;
                            worksheetDetalle.Cells[fila, 2].Value = item.ProductoNombre;
                            worksheetDetalle.Cells[fila, 4].Value = item.CantidadAsignada;
                            fila++;
                        }

                        // Formato
                        worksheetResumen.Cells[4, 1, 4, 4].Style.Font.Bold = true;
                        worksheetResumen.Cells[4, 1, 4, 4].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheetResumen.Cells[4, 1, 4, 4].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        
                        worksheetDetalle.Cells[4, 1, 4, 5].Style.Font.Bold = true;
                        worksheetDetalle.Cells[4, 1, 4, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheetDetalle.Cells[4, 1, 4, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        
                        worksheetResumen.Cells.AutoFitColumns();
                        worksheetDetalle.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MessageBox.Show("Reporte de inventario por departamentos exportado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte de departamentos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReporteMovimientos_Click(object sender, EventArgs e)
        {
            try
            {
                var fechaInicio = dtpFechaInicio.Value.Date;
                var fechaFin = dtpFechaFin.Value.Date.AddDays(1).AddTicks(-1);
                var movimientos = _movimientoRepository.GetByDateRange(fechaInicio, fechaFin);
                
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Movimientos_{fechaInicio:yyyyMMdd}_al_{fechaFin:yyyyMMdd}_{DateTime.Now:HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Movimientos");

                        worksheet.Cells[1, 1].Value = "REPORTE DE MOVIMIENTOS";
                        worksheet.Cells[1, 1].Style.Font.Size = 16;
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[2, 1].Value = $"Período: {fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}";
                        worksheet.Cells[3, 1].Value = $"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}";

                        worksheet.Cells[5, 1].Value = "ID";
                        worksheet.Cells[5, 2].Value = "Producto";
                        worksheet.Cells[5, 3].Value = "Tipo";
                        worksheet.Cells[5, 4].Value = "Cantidad";
                        worksheet.Cells[5, 5].Value = "Fecha y Hora";
                        worksheet.Cells[5, 6].Value = "Departamento";
                        worksheet.Cells[5, 7].Value = "Observaciones";

                        // Contadores
                        int entradas = 0;
                        int salidas = 0;
                        decimal totalEntradas = 0;
                        decimal totalSalidas = 0;

                        // Datos
                        for (int i = 0; i < movimientos.Count; i++)
                        {
                            var movimiento = movimientos[i];
                            
                            worksheet.Cells[i + 6, 1].Value = movimiento.Id;
                            worksheet.Cells[i + 6, 2].Value = movimiento.ProductoNombre;
                            worksheet.Cells[i + 6, 3].Value = movimiento.TipoMovimiento;
                            worksheet.Cells[i + 6, 4].Value = movimiento.Cantidad;
                            worksheet.Cells[i + 6, 5].Value = movimiento.FechaMovimiento;
                            worksheet.Cells[i + 6, 6].Value = movimiento.DepartamentoNombre;
                            worksheet.Cells[i + 6, 7].Value = movimiento.Observaciones;

                            // Contar estadísticas
                            if (movimiento.TipoMovimiento == "ENTRADA")
                            {
                                entradas++;
                                totalEntradas += movimiento.Cantidad;
                            }
                            else if (movimiento.TipoMovimiento == "SALIDA")
                            {
                                salidas++;
                                totalSalidas += movimiento.Cantidad;
                            }
                        }

                        // Resumen estadístico
                        int filaResumen = movimientos.Count + 8;
                        worksheet.Cells[filaResumen, 2].Value = "RESUMEN:";
                        worksheet.Cells[filaResumen, 2].Style.Font.Bold = true;
                        
                        worksheet.Cells[filaResumen + 1, 2].Value = "Total Entradas:";
                        worksheet.Cells[filaResumen + 1, 3].Value = entradas;
                        worksheet.Cells[filaResumen + 1, 4].Value = totalEntradas;
                        
                        worksheet.Cells[filaResumen + 2, 2].Value = "Total Salidas:";
                        worksheet.Cells[filaResumen + 2, 3].Value = salidas;
                        worksheet.Cells[filaResumen + 2, 4].Value = totalSalidas;

                        // Formato
                        worksheet.Cells[5, 1, 5, 7].Style.Font.Bold = true;
                        worksheet.Cells[5, 1, 5, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[5, 1, 5, 7].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        
                        worksheet.Cells[6, 4, movimientos.Count + 5, 4].Style.Numberformat.Format = "#,##0.00";
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MessageBox.Show("Reporte de movimientos exportado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte de movimientos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}