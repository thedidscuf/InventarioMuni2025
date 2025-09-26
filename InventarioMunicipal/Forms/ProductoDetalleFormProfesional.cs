using System;
using System.Drawing;
using System.Windows.Forms;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class ProductoDetalleFormProfesional : Form
    {
        public Producto Producto { get; private set; }
        private bool esEdicion;

        // Controles modernos
        private TextBox txtCodigoInterno, txtNombre, txtCategoria, txtUnidadMedida, txtPrecioUnitario, txtObservaciones;
        private NumericUpDown nudCantidadDisponible;
        private DateTimePicker dtpFechaIngreso;
        private Button btnAceptar, btnCancelar;
        private Panel panelHeader, panelContent;
        private Label lblTitle;
        private Models.Producto producto;

        public ProductoDetalleFormProfesional(Producto producto = null)
        {
            esEdicion = producto != null;
            Producto = producto ?? new Producto();
            
            InitializeComponent();
            CargarDatos();
        }

        public ProductoDetalleFormProfesional(Models.Producto producto)
        {
            this.producto = producto;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(700, 600);
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.Padding = new Padding(1);

            // Crear el panel de encabezado
            CreateHeaderPanel();
            
            // Crear el panel de contenido
            CreateContentPanel();
            
            // Crear los controles del formulario
            CreateFormControls();

            this.ResumeLayout(false);
        }

        private void CreateHeaderPanel()
        {
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(25, 118, 210)
            };

            // Botón cerrar
            var btnClose = new Button
            {
                Text = "✕",
                Location = new Point(this.Width - 40, 15),
                Size = new Size(25, 25),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Título
            lblTitle = new Label
            {
                Text = esEdicion ? "Editar Producto" : "Nuevo Producto",
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White
            };

            panelHeader.Controls.AddRange(new Control[] { lblTitle, btnClose });
            panelHeader.MouseDown += PanelHeader_MouseDown;
            
            this.Controls.Add(panelHeader);
        }

        private void CreateContentPanel()
        {
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(30)
            };

            this.Controls.Add(panelContent);
        }

        private void CreateFormControls()
        {
            int labelWidth = 140;
            int controlWidth = 300;
            int controlHeight = 35;
            int spacing = 20;
            int currentY = 0;

            // Sección de información básica
            CreateSectionTitle("Información Básica", ref currentY);
            currentY += 10;

            // Código Interno
            CreateTextField("Código Interno:*", "txtCodigoInterno", ref currentY, labelWidth, controlWidth, controlHeight);
            currentY += spacing;

            // Nombre
            CreateTextField("Nombre del Producto:*", "txtNombre", ref currentY, labelWidth, controlWidth, controlHeight);
            currentY += spacing;

            // Categoría
            CreateTextField("Categoría:*", "txtCategoria", ref currentY, labelWidth, controlWidth, controlHeight);
            currentY += spacing;

            // Sección de inventario
            CreateSectionTitle("Información de Inventario", ref currentY);
            currentY += 10;

            // Cantidad Disponible
            var lblCantidad = new Label
            {
                Text = "Cantidad Disponible:*",
                Location = new Point(0, currentY + 8),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(33, 33, 33)
            };

            nudCantidadDisponible = new NumericUpDown
            {
                Location = new Point(labelWidth + 10, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Font = new Font("Segoe UI", 11F),
                Minimum = 0,
                Maximum = 1000000,
                DecimalPlaces = 2,
                BorderStyle = BorderStyle.FixedSingle
            };

            panelContent.Controls.AddRange(new Control[] { lblCantidad, nudCantidadDisponible });
            currentY += spacing;

            // Unidad de Medida
            CreateTextField("Unidad de Medida:*", "txtUnidadMedida", ref currentY, labelWidth, controlWidth, controlHeight);
            currentY += spacing;

            // Precio Unitario
            CreateTextField("Precio Unitario:*", "txtPrecioUnitario", ref currentY, labelWidth, controlWidth, controlHeight);
            currentY += spacing;

            // Fecha de Ingreso
            var lblFecha = new Label
            {
                Text = "Fecha de Ingreso:*",
                Location = new Point(0, currentY + 8),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(33, 33, 33)
            };

            dtpFechaIngreso = new DateTimePicker
            {
                Location = new Point(labelWidth + 10, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Font = new Font("Segoe UI", 11F),
                Format = DateTimePickerFormat.Short,
                CalendarFont = new Font("Segoe UI", 10F)
            };

            panelContent.Controls.AddRange(new Control[] { lblFecha, dtpFechaIngreso });
            currentY += spacing;

            // Sección de observaciones
            CreateSectionTitle("Observaciones", ref currentY);
            currentY += 10;

            txtObservaciones = new TextBox
            {
                Location = new Point(0, currentY),
                Width = labelWidth + controlWidth + 10,
                Height = 80,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            panelContent.Controls.Add(txtObservaciones);
            currentY += 100;

            // Botones
            currentY += 20;
            CreateButtons(ref currentY, labelWidth, controlWidth);
        }

        private void CreateSectionTitle(string title, ref int currentY)
        {
            var lblSection = new Label
            {
                Text = title,
                Location = new Point(0, currentY),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210)
            };

            panelContent.Controls.Add(lblSection);
            currentY += 25;
        }

        private void CreateTextField(string labelText, string controlName, ref int currentY, int labelWidth, int controlWidth, int controlHeight)
        {
            var lbl = new Label
            {
                Text = labelText,
                Location = new Point(0, currentY + 8),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(33, 33, 33)
            };

            var txt = new TextBox
            {
                Name = controlName,
                Location = new Point(labelWidth + 10, currentY),
                Width = controlWidth,
                Height = controlHeight,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Asignar el control a la variable correspondiente
            switch (controlName)
            {
                case "txtCodigoInterno":
                    txtCodigoInterno = txt;
                    break;
                case "txtNombre":
                    txtNombre = txt;
                    break;
                case "txtCategoria":
                    txtCategoria = txt;
                    break;
                case "txtUnidadMedida":
                    txtUnidadMedida = txt;
                    break;
                case "txtPrecioUnitario":
                    txtPrecioUnitario = txt;
                    break;
            }

            panelContent.Controls.AddRange(new Control[] { lbl, txt });
        }

        private void CreateButtons(ref int currentY, int labelWidth, int controlWidth)
        {
            btnAceptar = new Button
            {
                Text = esEdicion ? "Actualizar" : "Guardar",
                Location = new Point(labelWidth + 10, currentY),
                Width = 120,
                Height = 40,
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Click += BtnAceptar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(labelWidth + 140, currentY),
                Width = 120,
                Height = 40,
                BackColor = Color.FromArgb(224, 224, 224),
                ForeColor = Color.FromArgb(33, 33, 33),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += BtnCancelar_Click;

            panelContent.Controls.AddRange(new Control[] { btnAceptar, btnCancelar });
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
                MostrarError("El código interno es obligatorio.");
                txtCodigoInterno.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarError("El nombre del producto es obligatorio.");
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MostrarError("La categoría es obligatoria.");
                txtCategoria.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUnidadMedida.Text))
            {
                MostrarError("La unidad de medida es obligatoria.");
                txtUnidadMedida.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precio) || precio < 0)
            {
                MostrarError("El precio unitario debe ser un número válido mayor o igual a 0.");
                txtPrecioUnitario.Focus();
                return false;
            }

            return true;
        }

        private void MostrarError(string mensaje)
        {
            var lblError = new Label
            {
                Text = mensaje,
                ForeColor = Color.FromArgb(244, 67, 54),
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(btnAceptar.Left, btnAceptar.Top - 25)
            };

            panelContent.Controls.Add(lblError);

            var timer = new System.Windows.Forms.Timer { Interval = 3000 };
            timer.Tick += (s, e) =>
            {
                panelContent.Controls.Remove(lblError);
                lblError.Dispose();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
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
                MostrarError($"Error al guardar los datos: {ex.Message}");
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void PanelHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Permitir mover el formulario arrastrando el panel de encabezado
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
        }

        // Importar funciones de Windows para mover el formulario
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
    }
}