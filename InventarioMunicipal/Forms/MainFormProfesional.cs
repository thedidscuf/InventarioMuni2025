using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class MainFormProfesional : Form
    {
        private Panel panelHeader;
        private Panel panelSidebar;
        private Panel panelContent;
        private Panel panelFooter;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUserInfo;
        private Button btnProductos;
        private Button btnDepartamentos;
        private Button btnMovimientos;
        private Button btnReportes;
        private Button btnDashboard;
        private Button btnConfiguracion;
        private Button btnAyuda;
        private Button btnSalir;
        
        private Panel panelStats;
        private Label lblTotalProductos;
        private Label lblTotalDepartamentos;
        private Label lblTotalMovimientos;
        private Label lblValorInventario;

        public MainFormProfesional()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración del formulario principal
            this.Text = "Sistema de Inventario Municipal - Gestión Avanzada";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.Font = new Font("Segoe UI", 10F);

            // Crear controles principales
            CreateHeader();
            CreateSidebar();
            CreateContentArea();
            CreateFooter();
            CreateDashboard();

            // Configurar el diseño principal
            this.Controls.Add(panelFooter);
            this.Controls.Add(panelContent);
            this.Controls.Add(panelSidebar);
            this.Controls.Add(panelHeader);

            this.ResumeLayout(false);
        }

        private void CreateHeader()
        {
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(25, 118, 210),
                Padding = new Padding(20, 10, 20, 10)
            };

            // Logo o ícono principal
            var pbLogo = new PictureBox
            {
                Size = new Size(60, 60),
                Location = new Point(20, 10),
                BackColor = Color.Transparent,
                Image = CreateLogoImage(),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            // Título principal
            lblTitle = new Label
            {
                Text = "INVENTARIO MUNICIPAL",
                Location = new Point(100, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            lblSubtitle = new Label
            {
                Text = "Sistema de Gestión de Bodegas",
                Location = new Point(100, 45),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(200, 230, 255),
                BackColor = Color.Transparent
            };

            // Información del usuario
            lblUserInfo = new Label
            {
                Text = "Administrador | Hoy: " + DateTime.Now.ToString("dd/MM/yyyy"),
                Location = new Point(panelHeader.Width - 300, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            panelHeader.Controls.AddRange(new Control[] { pbLogo, lblTitle, lblSubtitle, lblUserInfo });
            panelHeader.Paint += PanelHeader_Paint;
        }

        private void CreateSidebar()
        {
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(33, 33, 33),
                Padding = new Padding(0)
            };

            int buttonHeight = 50;
            int currentY = 20;

            // Botón Dashboard
            btnDashboard = CreateSidebarButton("Dashboard", Properties.Resources.dashboard_icon, currentY);
            btnDashboard.Click += (s, e) => ShowForm(new DashboardForm());
            currentY += buttonHeight;

            // Botón Productos
            btnProductos = CreateSidebarButton("Productos", Properties.Resources.productos_icon, currentY);
            btnProductos.Click += (s, e) => ShowForm(new ProductosForm());
            currentY += buttonHeight;

            // Botón Departamentos
            btnDepartamentos = CreateSidebarButton("Departamentos", Properties.Resources.departamentos_icon, currentY);
            btnDepartamentos.Click += (s, e) => ShowForm(new DepartamentosForm());
            currentY += buttonHeight;

            // Botón Movimientos
            btnMovimientos = CreateSidebarButton("Movimientos", Properties.Resources.movimientos_icon, currentY);
            btnMovimientos.Click += (s, e) => ShowForm(new MovimientosForm());
            currentY += buttonHeight;

            // Botón Reportes
            btnReportes = CreateSidebarButton("Reportes", Properties.Resources.reportes_icon, currentY);
            btnReportes.Click += (s, e) => ShowForm(new ReportesForm());
            currentY += buttonHeight;

            // Separador
            currentY += 20;
            var separator = new Panel
            {
                Location = new Point(20, currentY),
                Size = new Size(210, 1),
                BackColor = Color.FromArgb(80, 80, 80)
            };
            currentY += 10;

            // Botón Configuración
            btnConfiguracion = CreateSidebarButton("Configuración", Properties.Resources.configuracion_icon, currentY);
            btnConfiguracion.Click += (s, e) => ShowConfiguracion();
            currentY += buttonHeight;

            // Botón Ayuda
            btnAyuda = CreateSidebarButton("Ayuda", Properties.Resources.ayuda_icon, currentY);
            btnAyuda.Click += (s, e) => ShowAyuda();
            currentY += buttonHeight;

            // Botón Salir
            btnSalir = CreateSidebarButton("Salir", Properties.Resources.salir_icon, currentY);
            btnSalir.Click += (s, e) => ConfirmarSalida();

            panelSidebar.Controls.AddRange(new Control[] { 
                btnDashboard, btnProductos, btnDepartamentos, btnMovimientos, btnReportes,
                separator, btnConfiguracion, btnAyuda, btnSalir 
            });
        }

        private Button CreateSidebarButton(string text, Image icon, int yPosition)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(0, yPosition),
                Size = new Size(250, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(200, 200, 200),
                Font = new Font("Segoe UI", 11F),
                TextAlign = ContentAlignment.MiddleLeft,
                Image = icon,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(20, 0, 0, 0)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 50);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(25, 118, 210);

            button.MouseEnter += (s, e) => button.ForeColor = Color.White;
            button.MouseLeave += (s, e) => button.ForeColor = Color.FromArgb(200, 200, 200);

            return button;
        }

        private void CreateContentArea()
        {
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 248, 250),
                Padding = new Padding(20)
            };
        }

        private void CreateFooter()
        {
            panelFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(224, 224, 224),
                Padding = new Padding(20, 10, 20, 10)
            };

            var lblFooter = new Label
            {
                Text = "Sistema de Inventario Municipal v1.0 | © 2024 | Desarrollado para Gestión Municipal",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(100, 100, 100),
                Font = new Font("Segoe UI", 9F)
            };

            panelFooter.Controls.Add(lblFooter);
        }

        private void CreateDashboard()
        {
            // Panel de estadísticas en el área de contenido
            panelStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.White,
                Padding = new Padding(20),
                BorderStyle = BorderStyle.None
            };
            panelStats.Paint += PanelStats_Paint;

            // Crear tarjetas de estadísticas
            CreateStatCard("Total Productos", "0", Color.FromArgb(25, 118, 210), 20, 20);
            CreateStatCard("Total Departamentos", "0", Color.FromArgb(76, 175, 80), 220, 20);
            CreateStatCard("Movimientos Hoy", "0", Color.FromArgb(255, 152, 0), 420, 20);
            CreateStatCard("Valor Inventario", "$0.00", Color.FromArgb(156, 39, 176), 620, 20);

            panelContent.Controls.Add(panelStats);
        }

        private void CreateStatCard(string title, string value, Color color, int x, int y)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(180, 110),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            card.Paint += (s, e) => DrawCardBorder(e.Graphics, card.ClientRectangle, color);

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(15, 15),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            var lblValue = new Label
            {
                Text = value,
                Location = new Point(15, 45),
                Size = new Size(150, 40),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = color
            };

            var panelIndicator = new Panel
            {
                Location = new Point(0, 85),
                Size = new Size(180, 3),
                BackColor = color
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblValue, panelIndicator });
            panelStats.Controls.Add(card);

            // Asignar las etiquetas a las variables para actualización
            switch (title)
            {
                case "Total Productos":
                    lblTotalProductos = lblValue;
                    break;
                case "Total Departamentos":
                    lblTotalDepartamentos = lblValue;
                    break;
                case "Movimientos Hoy":
                    lblTotalMovimientos = lblValue;
                    break;
                case "Valor Inventario":
                    lblValorInventario = lblValue;
                    break;
            }
        }

        private void DrawCardBorder(Graphics g, Rectangle rect, Color color)
        {
            using (var pen = new Pen(Color.FromArgb(200, 200, 200), 1))
            {
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
            }
        }

        private void PanelHeader_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(panelHeader.ClientRectangle, 
                Color.FromArgb(25, 118, 210), Color.FromArgb(21, 101, 192), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, panelHeader.ClientRectangle);
            }
        }

        private void PanelStats_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(brush, panelStats.ClientRectangle);
            }
            
            using (var pen = new Pen(Color.FromArgb(224, 224, 224), 1))
            {
                e.Graphics.DrawLine(pen, 0, panelStats.Height - 1, panelStats.Width, panelStats.Height - 1);
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                var productoRepo = new ProductoRepository();
                var departamentoRepo = new DepartamentoRepository();
                var movimientoRepo = new MovimientoRepository();

                // Cargar estadísticas
                var productos = productoRepo.GetAll();
                var departamentos = departamentoRepo.GetAll();
                var movimientosHoy = movimientoRepo.GetByDateRange(DateTime.Today, DateTime.Today);

                // Actualizar etiquetas
                if (lblTotalProductos != null)
                    lblTotalProductos.Text = productos.Count.ToString();

                if (lblTotalDepartamentos != null)
                    lblTotalDepartamentos.Text = departamentos.Count.ToString();

                if (lblTotalMovimientos != null)
                    lblTotalMovimientos.Text = movimientosHoy.Count.ToString();

                // Calcular valor total del inventario
                decimal valorTotal = 0;
                foreach (var producto in productos)
                {
                    valorTotal += producto.CantidadDisponible * producto.PrecioUnitario;
                }

                if (lblValorInventario != null)
                    lblValorInventario.Text = $"${valorTotal:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del dashboard: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowForm(Form form)
        {
            // Limpiar el panel de contenido excepto el panel de estadísticas
            var controlsToRemove = new List<Control>();
            foreach (Control control in panelContent.Controls)
            {
                if (control != panelStats)
                {
                    controlsToRemove.Add(control);
                }
            }
            
            foreach (Control control in controlsToRemove)
            {
                panelContent.Controls.Remove(control);
                control.Dispose();
            }

            // Agregar el nuevo formulario
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Location = new Point(0, panelStats.Height);
            
            panelContent.Controls.Add(form);
            panelContent.Controls.SetChildIndex(form, 0); // Colocar detrás del panel de stats
            
            form.Show();
            form.BringToFront();
        }

        private void ShowConfiguracion()
        {
            MessageBox.Show("Configuración del sistema:\n\n" +
                "• Configuración de base de datos\n" +
                "• Gestión de usuarios y permisos\n" +
                "• Configuración de alertas\n" +
                "• Personalización de reportes\n\n" +
                "Esta funcionalidad estará disponible en versiones futuras.",
                "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAyuda()
        {
            MessageBox.Show("Ayuda del Sistema:\n\n" +
                "• Manual de usuario\n" +
                "• Tutoriales en video\n" +
                "• Preguntas frecuentes\n" +
                "• Soporte técnico\n\n" +
                "Para soporte técnico contactar al área de TI municipal.",
                "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ConfirmarSalida()
        {
            if (MessageBox.Show("¿Está seguro que desea salir del sistema?", 
                "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private Image CreateLogoImage()
        {
            // Crear un ícono simple para el logo
            var bitmap = new Bitmap(60, 60);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                // Dibujar un ícono de bodega/almacén
                using (var brush = new SolidBrush(Color.White))
                {
                    // Cuerpo principal
                    g.FillRectangle(brush, 15, 25, 30, 25);
                    // Techo
                    var roofPoints = new Point[]
                    {
                        new Point(10, 25),
                        new Point(30, 10),
                        new Point(50, 25)
                    };
                    g.FillPolygon(brush, roofPoints);
                    // Puerta
                    g.FillRectangle(Brushes.LightBlue, 25, 35, 10, 15);
                }
            }
            return bitmap;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (lblUserInfo != null && panelHeader != null)
            {
                lblUserInfo.Location = new Point(panelHeader.Width - 350, 30);
            }
        }
    }
}