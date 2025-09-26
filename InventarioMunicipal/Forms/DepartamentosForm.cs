using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using InventarioMunicipal.Data;
using InventarioMunicipal.Models;

namespace InventarioMunicipal.Forms
{
    public partial class DepartamentosForm : Form
    {
        private readonly DepartamentoRepository _departamentoRepository;
        private DataGridView dgvDepartamentos;
        private TextBox txtBuscar;
        private Button btnBuscar, btnAgregar, btnEditar, btnEliminar, btnRefrescar, btnVerInventario;
        private BindingList<Departamento> departamentosBinding;

        public DepartamentosForm()
        {
            _departamentoRepository = new DepartamentoRepository();
            InitializeComponent();
            CargarDepartamentos();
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

            btnVerInventario = new Button
            {
                Location = new Point(340, 13),
                Width = 120,
                Height = 25,
                Text = "&Ver Inventario",
                Font = new Font("Microsoft Sans Serif", 10F),
                BackColor = SystemColors.Control,
                FlatStyle = FlatStyle.Standard
            };
            btnVerInventario.Click += BtnVerInventario_Click;

            // Panel de botones
            var panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10)
            };
            panelBotones.Controls.AddRange(new Control[] { btnAgregar, btnEditar, btnEliminar, btnVerInventario });

            // DataGridView
            dgvDepartamentos = new DataGridView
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
            panelCentral.Controls.Add(dgvDepartamentos);

            // Agregar controles al formulario
            panelSuperior.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, btnRefrescar });
            this.Controls.AddRange(new Control[] { panelCentral, panelSuperior, panelBotones });

            // Configuración del formulario
            this.Text = "Gestión de Departamentos";
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Microsoft Sans Serif", 8.25F);
            this.Padding = new Padding(5);

            this.ResumeLayout(false);
        }

        private void ConfigurarDataGridView()
        {
            dgvDepartamentos.Columns.Clear();

            dgvDepartamentos.Columns.AddRange(new DataGridViewColumn[]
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
                    Name = "Nombre",
                    HeaderText = "Nombre del Departamento",
                    DataPropertyName = "Nombre",
                    Width = 250
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Encargado",
                    HeaderText = "Encargado",
                    DataPropertyName = "Encargado",
                    Width = 200
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Observaciones",
                    HeaderText = "Observaciones",
                    DataPropertyName = "Observaciones",
                    Width = 300
                }
            });

            // Estilo clásico para el DataGridView
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDepartamentos.ColumnHeadersHeight = 25;
            dgvDepartamentos.RowHeadersVisible = false;
            dgvDepartamentos.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.ControlLight;
        }

        private void CargarDepartamentos()
        {
            try
            {
                var departamentos = _departamentoRepository.GetAll();
                departamentosBinding = new BindingList<Departamento>(departamentos);
                dgvDepartamentos.DataSource = departamentosBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar departamentos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                CargarDepartamentos();
                return;
            }

            try
            {
                var departamentos = _departamentoRepository.Search(txtBuscar.Text);
                departamentosBinding = new BindingList<Departamento>(departamentos);
                dgvDepartamentos.DataSource = departamentosBinding;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar departamentos: {ex.Message}", 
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
            CargarDepartamentos();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var form = new DepartamentoDetalleForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _departamentoRepository.Add(form.Departamento);
                    CargarDepartamentos();
                    MessageBox.Show("Departamento agregado correctamente.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar departamento: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDepartamentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un departamento para editar.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var departamentoId = (int)dgvDepartamentos.SelectedRows[0].Cells["Id"].Value;
            var departamento = _departamentoRepository.GetById(departamentoId);

            if (departamento != null)
            {
                var form = new DepartamentoDetalleForm(departamento);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _departamentoRepository.Update(form.Departamento);
                        CargarDepartamentos();
                        MessageBox.Show("Departamento actualizado correctamente.", 
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al actualizar departamento: {ex.Message}", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDepartamentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un departamento para eliminar.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var departamentoId = (int)dgvDepartamentos.SelectedRows[0].Cells["Id"].Value;
            var departamentoNombre = dgvDepartamentos.SelectedRows[0].Cells["Nombre"].Value.ToString();

            if (MessageBox.Show($"¿Está seguro que desea eliminar el departamento '{departamentoNombre}'?\n\n" +
                "ADVERTENCIA: Esto también eliminará todos los productos asignados a este departamento.", 
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (_departamentoRepository.Delete(departamentoId))
                    {
                        CargarDepartamentos();
                        MessageBox.Show("Departamento eliminado correctamente.", 
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el departamento.", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar departamento: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnVerInventario_Click(object sender, EventArgs e)
        {
            if (dgvDepartamentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un departamento para ver su inventario.", 
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var departamentoId = (int)dgvDepartamentos.SelectedRows[0].Cells["Id"].Value;
            var departamentoNombre = dgvDepartamentos.SelectedRows[0].Cells["Nombre"].Value.ToString();

            var form = new InventarioDepartamentoForm(departamentoId, departamentoNombre);
            form.ShowDialog();
        }
    }
}