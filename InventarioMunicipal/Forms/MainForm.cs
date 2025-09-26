using System;
using System.Drawing;
using System.Windows.Forms;
using InventarioMunicipal.Data;

namespace InventarioMunicipal.Forms
{
    public partial class MainForm : Form
    {
        private MenuStrip menuStrip;
        private Panel contentPanel;
        private Label statusLabel;

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Inventario Municipal";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // Crear menú principal
            CreateMenuStrip();

            // Panel de contenido
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control
            };

            // Barra de estado
            var statusStrip = new StatusStrip();
            statusLabel = new Label
            {
                Text = "Listo",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };
            statusStrip.Items.Add(new ToolStripStatusLabel { Text = "Listo" });

            // Agregar controles al formulario
            this.Controls.Add(contentPanel);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);

            // Estilo clásico
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 8.25F);
        }

        private void CreateMenuStrip()
        {
            menuStrip = new MenuStrip();

            // Menú Archivo
            var menuArchivo = new ToolStripMenuItem("&Archivo");
            
            var itemInventarioGeneral = new ToolStripMenuItem("&Inventario General", null, InventarioGeneral_Click);
            var itemDepartamentos = new ToolStripMenuItem("&Departamentos", null, Departamentos_Click);
            var itemMovimientos = new ToolStripMenuItem("&Movimientos", null, Movimientos_Click);
            var itemReportes = new ToolStripMenuItem("&Reportes", null, Reportes_Click);
            var itemSalir = new ToolStripMenuItem("&Salir", null, Salir_Click);
            
            menuArchivo.DropDownItems.AddRange(new ToolStripItem[] {
                itemInventarioGeneral,
                itemDepartamentos,
                itemMovimientos,
                new ToolStripSeparator(),
                itemReportes,
                new ToolStripSeparator(),
                itemSalir
            });

            // Menú Ayuda
            var menuAyuda = new ToolStripMenuItem("&Ayuda");
            var itemAcercaDe = new ToolStripMenuItem("&Acerca de...", null, AcercaDe_Click);
            menuAyuda.DropDownItems.Add(itemAcercaDe);

            menuStrip.Items.AddRange(new ToolStripItem[] { menuArchivo, menuAyuda });
        }

        private void InitializeDatabase()
        {
            try
            {
                DatabaseConnection.InitializeDatabase();
                statusLabel.Text = "Base de datos inicializada correctamente";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar la base de datos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InventarioGeneral_Click(object sender, EventArgs e)
        {
            ShowForm(new ProductosForm());
        }

        private void Departamentos_Click(object sender, EventArgs e)
        {
            ShowForm(new DepartamentosForm());
        }

        private void Movimientos_Click(object sender, EventArgs e)
        {
            ShowForm(new MovimientosForm());
        }

        private void Reportes_Click(object sender, EventArgs e)
        {
            ShowForm(new ReportesForm());
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea salir del sistema?", 
                "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void AcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de Inventario Municipal v1.0\n\n" +
                "Desarrollado para la gestión de inventario de bodegas municipales.\n" +
                "Incluye control de productos, departamentos y movimientos.",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowForm(Form form)
        {
            contentPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(form);
            form.Show();
            form.BringToFront();
        }
    }
}