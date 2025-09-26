using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;
using Microsoft.Data.Sqlite;

namespace InventarioMunicipal.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly ProductoRepository _productoRepository;
        private readonly DepartamentoRepository _departamentoRepository;
        private readonly MovimientoRepository _movimientoRepository;
        
        private System.Windows.Forms.Timer refreshTimer;
        private Panel panelTopStats;
        private Panel panelCharts;
        private Panel panelRecentActivity;
        private DataGridView dgvRecentMovements;

        public DashboardForm()
        {
            _productoRepository = new ProductoRepository();
            _departamentoRepository = new DepartamentoRepository();
            _movimientoRepository = new MovimientoRepository();
            
            InitializeComponent();
            LoadDashboardData();
            StartAutoRefresh();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.Padding = new Padding(20);

            // Panel superior de estadísticas
            CreateTopStatsPanel();
            
            // Panel de gráficos
            CreateChartsPanel();
            
            // Panel de actividad reciente
            CreateRecentActivityPanel();

            this.ResumeLayout(false);
        }

        private void CreateTopStatsPanel()
        {
            panelTopStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 20)
            };

            // Crear tarjetas de estadísticas
            CreateStatCard(panelTopStats, "Total Productos", "0", Color.FromArgb(25, 118, 210), 0);
            CreateStatCard(panelTopStats, "Total Departamentos", "0", Color.FromArgb(76, 175, 80), 220);
            CreateStatCard(panelTopStats, "Movimientos Hoy", "0", Color.FromArgb(255, 152, 0), 440);
            CreateStatCard(panelTopStats, "Valor Total", "$0.00", Color.FromArgb(156, 39, 176), 660);
            CreateStatCard(panelTopStats, "Productos Críticos", "0", Color.FromArgb(244, 67, 54), 880);

            this.Controls.Add(panelTopStats);
        }

        private void CreateStatCard(Panel parent, string title, string value, Color color, int xPosition)
        {
            var card = new Panel
            {
                Location = new Point(xPosition, 0),
                Size = new Size(200, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            card.Paint += (s, e) => DrawCardBorder(e.Graphics, card.ClientRectangle, color);

            // Icono
            var pbIcon = new PictureBox
            {
                Size = new Size(40, 40),
                Location = new Point(15, 15),
                BackColor = Color.Transparent
            };
            pbIcon.Image = CreateStatIcon(color);

            // Título
            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(15, 60),
                Size = new Size(170, 20),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            // Valor
            var lblValue = new Label
            {
                Text = value,
                Location = new Point(65, 15),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = color,
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.AddRange(new Control[] { pbIcon, lblTitle, lblValue });
            parent.Controls.Add(card);

            // Asignar ID para actualización posterior
            card.Tag = title.Replace(" ", "");
        }

        private void CreateChartsPanel()
        {
            panelCharts = new Panel
            {
                Dock = DockStyle.Top,
                Height = 300,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 20)
            };

            // Gráfico de productos por categoría
            var chartCategorias = CreateChartPanel("Productos por Categoría", 0);
            panelCharts.Controls.Add(chartCategorias);

            // Gráfico de movimientos del mes
            var chartMovimientos = CreateChartPanel("Movimientos del Mes", 490);
            panelCharts.Controls.Add(chartMovimientos);

            this.Controls.Add(panelCharts);
        }

        private Panel CreateChartPanel(string title, int xPosition)
        {
            var chartPanel = new Panel
            {
                Location = new Point(xPosition, 0),
                Size = new Size(470, 280),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            chartPanel.Paint += (s, e) => DrawCardBorder(e.Graphics, chartPanel.ClientRectangle, Color.FromArgb(224, 224, 224));

            // Título del gráfico
            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33)
            };

            // Área del gráfico
            var chartArea = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(430, 200),
                BackColor = Color.Transparent
            };

            chartPanel.Controls.AddRange(new Control[] { lblTitle, chartArea });

            // Agregar contenido según el tipo de gráfico
            if (title == "Productos por Categoría")
            {
                CreateCategoriasChart(chartArea);
            }
            else if (title == "Movimientos del Mes")
            {
                CreateMovimientosChart(chartArea);
            }

            return chartPanel;
        }

        private void CreateCategoriasChart(Panel parent)
        {
            // Crear gráfico de barras simple
            var chart = new ChartControl
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            // Datos de ejemplo (se cargarán dinámicamente)
            var data = new Dictionary<string, int>
            {
                { "Oficina", 25 },
                { "Limpieza", 18 },
                { "Tecnología", 12 },
                { "Mantenimiento", 15 },
                { "Seguridad", 8 }
            };

            chart.SetData(data);
            parent.Controls.Add(chart);
        }

        private void CreateMovimientosChart(Panel parent)
        {
            // Crear gráfico de líneas simple
            var chart = new LineChartControl
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            // Datos de ejemplo
            var data = new Dictionary<string, int>
            {
                { "Ene", 45 },
                { "Feb", 38 },
                { "Mar", 52 },
                { "Abr", 41 },
                { "May", 48 },
                { "Jun", 55 }
            };

            chart.SetData(data);
            parent.Controls.Add(chart);
        }

        private void CreateRecentActivityPanel()
        {
            panelRecentActivity = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 0)
            };

            // Panel de actividad reciente
            var activityPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(20)
            };
            activityPanel.Paint += (s, e) => DrawCardBorder(e.Graphics, activityPanel.ClientRectangle, Color.FromArgb(224, 224, 224));

            // Título
            var lblTitle = new Label
            {
                Text = "Actividad Reciente",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33)
            };

            // DataGridView para movimientos recientes
            dgvRecentMovements = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(activityPanel.Width - 40, activityPanel.Height - 80),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            ConfigureRecentMovementsGrid();

            activityPanel.Controls.AddRange(new Control[] { lblTitle, dgvRecentMovements });
            panelRecentActivity.Controls.Add(activityPanel);

            this.Controls.Add(panelRecentActivity);
        }

        private void ConfigureRecentMovementsGrid()
        {
            dgvRecentMovements.Columns.Clear();
            dgvRecentMovements.AutoGenerateColumns = false;

            dgvRecentMovements.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "Fecha",
                    HeaderText = "Fecha y Hora",
                    DataPropertyName = "FechaMovimiento",
                    Width = 150,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Producto",
                    HeaderText = "Producto",
                    DataPropertyName = "ProductoNombre",
                    Width = 200
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Tipo",
                    HeaderText = "Tipo",
                    DataPropertyName = "TipoMovimiento",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Cantidad",
                    HeaderText = "Cantidad",
                    DataPropertyName = "Cantidad",
                    Width = 80,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Departamento",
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

            // Estilo
            dgvRecentMovements.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvRecentMovements.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 33, 33);
            dgvRecentMovements.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvRecentMovements.ColumnHeadersHeight = 30;
            dgvRecentMovements.RowHeadersVisible = false;
            dgvRecentMovements.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private void LoadDashboardData()
        {
            try
            {
                // Cargar datos principales
                var productos = _productoRepository.GetAll();
                var departamentos = _departamentoRepository.GetAll();
                var movimientosHoy = _movimientoRepository.GetByDateRange(DateTime.Today, DateTime.Today);
                var movimientosMes = _movimientoRepository.GetByDateRange(DateTime.Today.AddDays(-30), DateTime.Today);

                // Actualizar estadísticas principales
                UpdateStatValue("TotalProductos", productos.Count.ToString());
                UpdateStatValue("TotalDepartamentos", departamentos.Count.ToString());
                UpdateStatValue("MovimientosHoy", movimientosHoy.Count.ToString());

                // Calcular valor total del inventario
                decimal valorTotal = productos.Sum(p => p.CantidadDisponible * p.PrecioUnitario);
                UpdateStatValue("ValorTotal", $"${valorTotal:N2}");

                // Calcular productos críticos (ejemplo: menos de 10 unidades)
                int productosCriticos = productos.Count(p => p.CantidadDisponible < 10);
                UpdateStatValue("ProductosCriticos", productosCriticos.ToString());

                // Cargar actividad reciente
                LoadRecentMovements(movimientosMes.Take(10).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del dashboard: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatValue(string statName, string value)
        {
            foreach (Control control in panelTopStats.Controls)
            {
                if (control.Tag?.ToString() == statName)
                {
                    var lblValue = control.Controls.OfType<Label>().FirstOrDefault(l => l.Font.Size > 10);
                    if (lblValue != null)
                    {
                        lblValue.Text = value;
                    }
                    break;
                }
            }
        }

        private void LoadRecentMovements(List<Movimiento> movimientos)
        {
            var bindingList = new BindingList<Movimiento>(movimientos);
            dgvRecentMovements.DataSource = bindingList;
        }

        private void StartAutoRefresh()
        {
            refreshTimer = new System.Windows.Forms.Timer
            {
                Interval = 30000 // 30 segundos
            };
            refreshTimer.Tick += (s, e) => LoadDashboardData();
            refreshTimer.Start();
        }

        private void DrawCardBorder(Graphics g, Rectangle rect, Color borderColor)
        {
            using (var pen = new Pen(borderColor, 1))
            {
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
            }
        }

        private Image CreateStatIcon(Color color)
        {
            var bitmap = new Bitmap(40, 40);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(color))
                {
                    // Dibujar un ícono genérico de estadística
                    g.FillEllipse(brush, 5, 5, 30, 30);
                    g.FillRectangle(Brushes.White, 15, 15, 10, 10);
                }
            }
            return bitmap;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
            }
        }
    }

    // Clases auxiliares para gráficos simples
    public class ChartControl : Control
    {
        private Dictionary<string, int> data;
        private Color barColor = Color.FromArgb(25, 118, 210);

        public ChartControl()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent; // Now this will work
        }

        public void SetData(Dictionary<string, int> chartData)
        {
            data = chartData;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            
            if (data == null || data.Count == 0)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int maxValue = data.Values.Max();
            int barWidth = (this.Width - 60) / data.Count;
            int chartHeight = this.Height - 60;

            // Dibujar barras
            int x = 30;
            foreach (var item in data)
            {
                int barHeight = (int)((float)item.Value / maxValue * chartHeight);
                
                // Barra
                using (var brush = new SolidBrush(barColor))
                {
                    g.FillRectangle(brush, x, this.Height - 40 - barHeight, barWidth - 10, barHeight);
                }

                // Etiquetas
                g.DrawString(item.Key, this.Font, Brushes.Gray, x, this.Height - 35);
                g.DrawString(item.Value.ToString(), this.Font, Brushes.Black, x + (barWidth - 20) / 2, this.Height - 40 - barHeight - 20);

                x += barWidth;
            }
        }
    }

    public class LineChartControl : Control
    {
        private Dictionary<string, int> data;
        private Color lineColor = Color.FromArgb(76, 175, 80);

        public LineChartControl()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
        }

        public void SetData(Dictionary<string, int> chartData)
        {
            data = chartData;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            
            if (data == null || data.Count == 0)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int maxValue = data.Values.Max();
            int pointSpacing = (this.Width - 60) / (data.Count - 1);
            int chartHeight = this.Height - 60;

            // Dibujar línea
            using (var pen = new Pen(lineColor, 3))
            {
                var points = new Point[data.Count];
                int i = 0;
                int x = 30;
                
                foreach (var item in data)
                {
                    int y = this.Height - 40 - (int)((float)item.Value / maxValue * chartHeight);
                    points[i] = new Point(x, y);
                    
                    // Dibujar punto
                    g.FillEllipse(Brushes.White, x - 4, y - 4, 8, 8);
                    g.FillEllipse(new SolidBrush(lineColor), x - 3, y - 3, 6, 6);
                    
                    // Etiquetas
                    g.DrawString(item.Key, this.Font, Brushes.Gray, x - 10, this.Height - 35);
                    g.DrawString(item.Value.ToString(), this.Font, Brushes.Black, x - 10, y - 25);
                    
                    x += pointSpacing;
                    i++;
                }
                
                if (points.Length > 1)
                {
                    g.DrawLines(pen, points);
                }
            }
        }
    }
}