using System;
using System.Drawing;
using System.Windows.Forms;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class DepartamentoDetalleForm : Form
    {
        public Departamento Departamento { get; private set; }
        private bool esEdicion;

        // Controles del formulario
        private TextBox txtNombre, txtEncargado, txtObservaciones;
        private Button btnAceptar, btnCancelar;

        public DepartamentoDetalleForm(Departamento departamento = null)
        {
            esEdicion = departamento != null;
            Departamento = departamento ?? new Departamento();
            
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.Text = esEdicion ? "Editar Departamento" : "Agregar Departamento";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 10F);

            // Crear controles
            CrearControles();
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CrearControles()
        {
            int labelWidth = 150;
            int controlWidth = 300;
            int controlHeight = 25;
            int spacing = 15;
            int currentY = 50;

            // Nombre
            var lblNombre = new Label
            {
                Text = "Nombre del Departamento:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtNombre = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Encargado
            var lblEncargado = new Label
            {
                Text = "Encargado:*",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtEncargado = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = controlHeight
            };
            currentY += controlHeight + spacing;

            // Observaciones
            var lblObservaciones = new Label
            {
                Text = "Observaciones:",
                Location = new Point(20, currentY),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtObservaciones = new TextBox
            {
                Location = new Point(180, currentY),
                Width = controlWidth,
                Height = 80,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            currentY += 90 + spacing;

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
                lblNombre, txtNombre,
                lblEncargado, txtEncargado,
                lblObservaciones, txtObservaciones,
                btnAceptar, btnCancelar
            });
        }

        private void CargarDatos()
        {
            if (esEdicion)
            {
                txtNombre.Text = Departamento.Nombre;
                txtEncargado.Text = Departamento.Encargado;
                txtObservaciones.Text = Departamento.Observaciones;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del departamento es obligatorio.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEncargado.Text))
            {
                MessageBox.Show("El nombre del encargado es obligatorio.", 
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEncargado.Focus();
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
                Departamento.Nombre = txtNombre.Text.Trim();
                Departamento.Encargado = txtEncargado.Text.Trim();
                Departamento.Observaciones = txtObservaciones.Text.Trim();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar los datos: {ex.Message}", 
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