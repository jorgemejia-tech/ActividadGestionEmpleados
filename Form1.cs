using GestionEmpleados.Clases;
using GestionEmpleados.Contexto;

namespace GestionEmpleados
{
    public partial class FrmEmpleado : Form
    {
        private string Modo = "N";

        public FrmEmpleado()
        {
            InitializeComponent();

            this.txtCedula.KeyPress += txtCedula_KeyPress;
            this.txtSalarioBase.KeyPress += txtSalarioBase_KeyPress;
        }

        private void txtCedula_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSalarioBase_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender!;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && txt.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiar();
            this.Modo = "N";
            this.txtCedula.Enabled = true;
        }

        private void limpiar()
        {
            this.txtCedula.Text = "";
            this.txtNombres.Text = "";
            this.txtApellidos.Text = "";
            this.dtpFechaNacimiento.Value = DateTime.Now;
            this.dtpFechaIngreso.Value = DateTime.Now;
            this.rdbMasculino.Checked = false;
            this.rdbFemenino.Checked = false;
            this.cbxEstadoCivil.SelectedIndex = -1;
            this.txtDireccion.Text = "";
            this.cbxDepartamento.SelectedIndex = -1;
            this.cbxCargo.SelectedIndex = -1;
            this.cbxNivelEducacion.SelectedIndex = -1;
            this.txtSalarioBase.Text = "";
            this.nudAniosExperiencia.Value = 0;
            this.nudHorasExtras.Value = 0;
            this.txtCorreo.Text = "";
            this.txtTelefono.Text = "";
            this.cbxSeguroMedico.Checked = false;
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                if (Modo == "N")
                {
                    Empleado objEmpleado = new Empleado(
                        this.txtCedula.Text,
                        this.txtNombres.Text,
                        this.txtApellidos.Text,
                        this.dtpFechaNacimiento.Value,
                        this.dtpFechaIngreso.Value,
                        this.rdbMasculino.Checked ? "Masculino" : "Femenino",
                        this.cbxEstadoCivil.SelectedItem.ToString(),
                        this.cbxSeguroMedico.Checked,
                        this.txtDireccion.Text,
                        this.cbxDepartamento.SelectedItem.ToString(),
                        this.cbxCargo.SelectedItem.ToString(),
                        this.cbxNivelEducacion.SelectedItem.ToString(),
                        decimal.Parse(this.txtSalarioBase.Text),
                        (int)this.nudAniosExperiencia.Value,
                        (int)this.nudHorasExtras.Value,
                        this.txtCorreo.Text,
                        this.txtTelefono.Text
                    );
                    var contexto = new Context();
                    contexto.Empleados.Add(objEmpleado);
                    contexto.SaveChanges();
                    MessageBox.Show($"Empleado {this.txtNombres.Text + " " + this.txtApellidos.Text} registrado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                }
                else if (Modo == "A")
                {
                    var contexto = new Context();
                    Empleado empleado_encontrado = contexto.Empleados.Find(this.txtCedula.Text);
                    empleado_encontrado.actualizar(
                        this.txtNombres.Text,
                        this.txtApellidos.Text,
                        this.dtpFechaNacimiento.Value,
                        this.dtpFechaIngreso.Value,
                        this.rdbMasculino.Checked ? "Masculino" : "Femenino",
                        this.cbxEstadoCivil.SelectedItem.ToString(),
                        this.cbxSeguroMedico.Checked,
                        this.txtDireccion.Text,
                        this.cbxDepartamento.SelectedItem.ToString(),
                        this.cbxCargo.SelectedItem.ToString(),
                        this.cbxNivelEducacion.SelectedItem.ToString(),
                        decimal.Parse(this.txtSalarioBase.Text),
                        (int)this.nudAniosExperiencia.Value,
                        (int)this.nudHorasExtras.Value,
                        this.txtCorreo.Text,
                        this.txtTelefono.Text
                    );
                    contexto.SaveChanges();
                    MessageBox.Show($"Empleado {this.txtNombres.Text + " " + this.txtApellidos.Text} actualizado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private bool validar()
        {
            if (txtCedula.Text == "")
            {
                MessageBox.Show("Debe ingresar la cédula del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCedula.Focus();
                return false;
            }

            if (Modo == "N")
            {
                var contextoValidacion = new Context();
                if (contextoValidacion.Empleados.Find(txtCedula.Text) != null)
                {
                    MessageBox.Show($"Ya existe un empleado registrado con la cédula {txtCedula.Text}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.txtCedula.Focus();
                    return false;
                }
            }

            if (txtNombres.Text == "")
            {
                MessageBox.Show("Debe ingresar el nombre del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtNombres.Focus();
                return false;
            }

            if (txtApellidos.Text == "")
            {
                MessageBox.Show("Debe ingresar el apellido del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtApellidos.Focus();
                return false;
            }

            if (!rdbMasculino.Checked && !rdbFemenino.Checked)
            {
                MessageBox.Show("Debe seleccionar el sexo del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cbxEstadoCivil.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el estado civil del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxEstadoCivil.Focus();
                return false;
            }

            if (cbxDepartamento.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el departamento del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxDepartamento.Focus();
                return false;
            }

            if (cbxCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el cargo del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxCargo.Focus();
                return false;
            }

            if (cbxNivelEducacion.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el nivel de educación del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxNivelEducacion.Focus();
                return false;
            }

            if (txtSalarioBase.Text == "" || !decimal.TryParse(txtSalarioBase.Text, out _))
            {
                MessageBox.Show("Debe ingresar un salario base válido", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtSalarioBase.Focus();
                return false;
            }

            if (txtCorreo.Text == "")
            {
                MessageBox.Show("Debe ingresar el correo del empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCorreo.Focus();
                return false;
            }

            return true;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            var contexto = new Context();
            String cedula_ingresada = this.txtCedula.Text;
            Empleado empleado_encontrado = contexto.Empleados.Find(cedula_ingresada);
            if (empleado_encontrado == null)
            {
                MessageBox.Show($"Empleado con cédula {cedula_ingresada} no encontrado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            llenarPantalla(empleado_encontrado);
            this.Modo = "A";
            this.txtCedula.Enabled = false;
        }

        private void llenarPantalla(Empleado? empleado_encontrado)
        {
            this.txtCedula.Text = empleado_encontrado.Cedula;
            this.txtNombres.Text = empleado_encontrado.Nombres;
            this.txtApellidos.Text = empleado_encontrado.Apellidos;
            this.dtpFechaNacimiento.Value = empleado_encontrado.FechaNacimiento;
            this.dtpFechaIngreso.Value = empleado_encontrado.FechaIngreso;
            if (empleado_encontrado.Sexo == "Masculino")
            {
                this.rdbMasculino.Checked = true;
            }
            else
            {
                this.rdbFemenino.Checked = true;
            }
            this.cbxEstadoCivil.SelectedItem = empleado_encontrado.Estado_civil;
            this.txtDireccion.Text = empleado_encontrado.Direccion;
            this.cbxDepartamento.SelectedItem = empleado_encontrado.Departamento;
            this.cbxCargo.SelectedItem = empleado_encontrado.Cargo;
            this.cbxNivelEducacion.SelectedItem = empleado_encontrado.Nivel_educacion;
            this.txtSalarioBase.Text = empleado_encontrado.Salario_base.ToString();
            this.nudAniosExperiencia.Value = empleado_encontrado.Anios_experiencia;
            this.nudHorasExtras.Value = empleado_encontrado.Horas_extras;
            this.txtCorreo.Text = empleado_encontrado.Correo;
            this.txtTelefono.Text = empleado_encontrado.Telefono;
            this.cbxSeguroMedico.Checked = empleado_encontrado.Tiene_seguro_medico;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Modo != "A")
            {
                MessageBox.Show("Debe consultar un empleado para poder eliminarlo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (MessageBox.Show($"¿Está seguro que desea eliminar al empleado {this.txtNombres.Text + " " + this.txtApellidos.Text}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Context contexto = new Context();
                    Empleado empleado_encontrado = contexto.Empleados.Find(this.txtCedula.Text);
                    contexto.Empleados.Remove(empleado_encontrado);
                    contexto.SaveChanges();
                    MessageBox.Show($"Empleado {this.txtNombres.Text + " " + this.txtApellidos.Text} eliminado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                }
            }
        }
    }
}
