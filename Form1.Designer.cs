namespace GestionEmpleados
{
    partial class FrmEmpleado
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCedula = new Label();
            lblNombres = new Label();
            lblApellidos = new Label();
            lblFechaNacimiento = new Label();
            lblFechaIngreso = new Label();
            lblSexo = new Label();
            lblEstadoCivil = new Label();
            lblDireccion = new Label();
            lblDepartamento = new Label();
            lblCargo = new Label();
            lblNivelEducacion = new Label();
            lblSalarioBase = new Label();
            lblAniosExperiencia = new Label();
            lblHorasExtras = new Label();
            lblCorreo = new Label();
            lblTelefono = new Label();
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtDireccion = new TextBox();
            txtSalarioBase = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            dtpFechaIngreso = new DateTimePicker();
            rdbMasculino = new RadioButton();
            rdbFemenino = new RadioButton();
            cbxEstadoCivil = new ComboBox();
            cbxDepartamento = new ComboBox();
            cbxCargo = new ComboBox();
            cbxNivelEducacion = new ComboBox();
            nudAniosExperiencia = new NumericUpDown();
            nudHorasExtras = new NumericUpDown();
            cbxSeguroMedico = new CheckBox();
            btnNuevo = new Button();
            btnGrabar = new Button();
            btnConsultar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAniosExperiencia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHorasExtras).BeginInit();
            SuspendLayout();
            //
            // lblCedula
            //
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(20, 20);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(44, 15);
            lblCedula.TabIndex = 0;
            lblCedula.Text = "Cédula";
            //
            // lblNombres
            //
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(20, 53);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(56, 15);
            lblNombres.TabIndex = 1;
            lblNombres.Text = "Nombres";
            //
            // lblApellidos
            //
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(20, 86);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(56, 15);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos";
            //
            // lblFechaNacimiento
            //
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(20, 119);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(101, 15);
            lblFechaNacimiento.TabIndex = 3;
            lblFechaNacimiento.Text = "Fecha nacimiento";
            //
            // lblFechaIngreso
            //
            lblFechaIngreso.AutoSize = true;
            lblFechaIngreso.Location = new Point(20, 152);
            lblFechaIngreso.Name = "lblFechaIngreso";
            lblFechaIngreso.Size = new Size(83, 15);
            lblFechaIngreso.TabIndex = 4;
            lblFechaIngreso.Text = "Fecha ingreso";
            //
            // lblSexo
            //
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(20, 187);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(31, 15);
            lblSexo.TabIndex = 5;
            lblSexo.Text = "Sexo";
            //
            // lblEstadoCivil
            //
            lblEstadoCivil.AutoSize = true;
            lblEstadoCivil.Location = new Point(20, 220);
            lblEstadoCivil.Name = "lblEstadoCivil";
            lblEstadoCivil.Size = new Size(68, 15);
            lblEstadoCivil.TabIndex = 6;
            lblEstadoCivil.Text = "Estado civil";
            //
            // lblDireccion
            //
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(20, 253);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 7;
            lblDireccion.Text = "Dirección";
            //
            // lblDepartamento
            //
            lblDepartamento.AutoSize = true;
            lblDepartamento.Location = new Point(400, 20);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(86, 15);
            lblDepartamento.TabIndex = 8;
            lblDepartamento.Text = "Departamento";
            //
            // lblCargo
            //
            lblCargo.AutoSize = true;
            lblCargo.Location = new Point(400, 53);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(39, 15);
            lblCargo.TabIndex = 9;
            lblCargo.Text = "Cargo";
            //
            // lblNivelEducacion
            //
            lblNivelEducacion.AutoSize = true;
            lblNivelEducacion.Location = new Point(400, 86);
            lblNivelEducacion.Name = "lblNivelEducacion";
            lblNivelEducacion.Size = new Size(93, 15);
            lblNivelEducacion.TabIndex = 10;
            lblNivelEducacion.Text = "Nivel educación";
            //
            // lblSalarioBase
            //
            lblSalarioBase.AutoSize = true;
            lblSalarioBase.Location = new Point(400, 119);
            lblSalarioBase.Name = "lblSalarioBase";
            lblSalarioBase.Size = new Size(74, 15);
            lblSalarioBase.TabIndex = 11;
            lblSalarioBase.Text = "Salario base";
            //
            // lblAniosExperiencia
            //
            lblAniosExperiencia.AutoSize = true;
            lblAniosExperiencia.Location = new Point(400, 152);
            lblAniosExperiencia.Name = "lblAniosExperiencia";
            lblAniosExperiencia.Size = new Size(96, 15);
            lblAniosExperiencia.TabIndex = 12;
            lblAniosExperiencia.Text = "Años experiencia";
            //
            // lblHorasExtras
            //
            lblHorasExtras.AutoSize = true;
            lblHorasExtras.Location = new Point(400, 185);
            lblHorasExtras.Name = "lblHorasExtras";
            lblHorasExtras.Size = new Size(75, 15);
            lblHorasExtras.TabIndex = 13;
            lblHorasExtras.Text = "Horas extras";
            //
            // lblCorreo
            //
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(400, 218);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(41, 15);
            lblCorreo.TabIndex = 14;
            lblCorreo.Text = "Correo";
            //
            // lblTelefono
            //
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(400, 251);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(54, 15);
            lblTelefono.TabIndex = 15;
            lblTelefono.Text = "Teléfono";
            //
            // txtCedula
            //
            txtCedula.Location = new Point(140, 17);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(220, 23);
            txtCedula.TabIndex = 16;
            //
            // txtNombres
            //
            txtNombres.Location = new Point(140, 50);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(220, 23);
            txtNombres.TabIndex = 17;
            //
            // txtApellidos
            //
            txtApellidos.Location = new Point(140, 83);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(220, 23);
            txtApellidos.TabIndex = 18;
            //
            // txtDireccion
            //
            txtDireccion.Location = new Point(140, 253);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(220, 55);
            txtDireccion.TabIndex = 19;
            //
            // txtSalarioBase
            //
            txtSalarioBase.Location = new Point(520, 116);
            txtSalarioBase.Name = "txtSalarioBase";
            txtSalarioBase.Size = new Size(180, 23);
            txtSalarioBase.TabIndex = 20;
            //
            // txtCorreo
            //
            txtCorreo.Location = new Point(520, 215);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(180, 23);
            txtCorreo.TabIndex = 21;
            //
            // txtTelefono
            //
            txtTelefono.Location = new Point(520, 248);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(180, 23);
            txtTelefono.TabIndex = 22;
            //
            // dtpFechaNacimiento
            //
            dtpFechaNacimiento.Location = new Point(140, 116);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(220, 23);
            dtpFechaNacimiento.TabIndex = 23;
            //
            // dtpFechaIngreso
            //
            dtpFechaIngreso.Location = new Point(140, 149);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(220, 23);
            dtpFechaIngreso.TabIndex = 24;
            //
            // rdbMasculino
            //
            rdbMasculino.AutoSize = true;
            rdbMasculino.Location = new Point(140, 186);
            rdbMasculino.Name = "rdbMasculino";
            rdbMasculino.Size = new Size(80, 19);
            rdbMasculino.TabIndex = 25;
            rdbMasculino.TabStop = true;
            rdbMasculino.Text = "Masculino";
            rdbMasculino.UseVisualStyleBackColor = true;
            //
            // rdbFemenino
            //
            rdbFemenino.AutoSize = true;
            rdbFemenino.Location = new Point(240, 186);
            rdbFemenino.Name = "rdbFemenino";
            rdbFemenino.Size = new Size(78, 19);
            rdbFemenino.TabIndex = 26;
            rdbFemenino.TabStop = true;
            rdbFemenino.Text = "Femenino";
            rdbFemenino.UseVisualStyleBackColor = true;
            //
            // cbxEstadoCivil
            //
            cbxEstadoCivil.FormattingEnabled = true;
            cbxEstadoCivil.Items.AddRange(new object[] { "Soltero/a", "Casado/a", "Divorciado/a", "Viudo/a" });
            cbxEstadoCivil.Location = new Point(140, 217);
            cbxEstadoCivil.Name = "cbxEstadoCivil";
            cbxEstadoCivil.Size = new Size(220, 23);
            cbxEstadoCivil.TabIndex = 27;
            //
            // cbxDepartamento
            //
            cbxDepartamento.FormattingEnabled = true;
            cbxDepartamento.Items.AddRange(new object[] { "Ventas", "Tecnología", "Recursos Humanos", "Finanzas", "Producción" });
            cbxDepartamento.Location = new Point(520, 17);
            cbxDepartamento.Name = "cbxDepartamento";
            cbxDepartamento.Size = new Size(180, 23);
            cbxDepartamento.TabIndex = 28;
            //
            // cbxCargo
            //
            cbxCargo.FormattingEnabled = true;
            cbxCargo.Items.AddRange(new object[] { "Asistente", "Analista", "Supervisor", "Jefe de área", "Gerente" });
            cbxCargo.Location = new Point(520, 50);
            cbxCargo.Name = "cbxCargo";
            cbxCargo.Size = new Size(180, 23);
            cbxCargo.TabIndex = 29;
            //
            // cbxNivelEducacion
            //
            cbxNivelEducacion.FormattingEnabled = true;
            cbxNivelEducacion.Items.AddRange(new object[] { "Bachiller", "Tercer nivel", "Cuarto nivel" });
            cbxNivelEducacion.Location = new Point(520, 83);
            cbxNivelEducacion.Name = "cbxNivelEducacion";
            cbxNivelEducacion.Size = new Size(180, 23);
            cbxNivelEducacion.TabIndex = 30;
            //
            // nudAniosExperiencia
            //
            nudAniosExperiencia.Location = new Point(520, 150);
            nudAniosExperiencia.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudAniosExperiencia.Name = "nudAniosExperiencia";
            nudAniosExperiencia.Size = new Size(180, 23);
            nudAniosExperiencia.TabIndex = 31;
            //
            // nudHorasExtras
            //
            nudHorasExtras.Location = new Point(520, 183);
            nudHorasExtras.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudHorasExtras.Name = "nudHorasExtras";
            nudHorasExtras.Size = new Size(180, 23);
            nudHorasExtras.TabIndex = 32;
            //
            // cbxSeguroMedico
            //
            cbxSeguroMedico.AutoSize = true;
            cbxSeguroMedico.Location = new Point(520, 282);
            cbxSeguroMedico.Name = "cbxSeguroMedico";
            cbxSeguroMedico.Size = new Size(120, 19);
            cbxSeguroMedico.TabIndex = 33;
            cbxSeguroMedico.Text = "Seguro médico";
            cbxSeguroMedico.UseVisualStyleBackColor = true;
            //
            // btnNuevo
            //
            btnNuevo.Location = new Point(20, 340);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(90, 28);
            btnNuevo.TabIndex = 34;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnGrabar
            //
            btnGrabar.Location = new Point(126, 340);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(90, 28);
            btnGrabar.TabIndex = 35;
            btnGrabar.Text = "GRABAR";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            //
            // btnConsultar
            //
            btnConsultar.Location = new Point(232, 340);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(90, 28);
            btnConsultar.TabIndex = 36;
            btnConsultar.Text = "CONSULTAR";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            //
            // btnEliminar
            //
            btnEliminar.Location = new Point(338, 340);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(90, 28);
            btnEliminar.TabIndex = 37;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            //
            // btnSalir
            //
            btnSalir.Location = new Point(610, 340);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(90, 28);
            btnSalir.TabIndex = 38;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            //
            // FrmEmpleado
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 400);
            Controls.Add(btnSalir);
            Controls.Add(btnEliminar);
            Controls.Add(btnConsultar);
            Controls.Add(btnGrabar);
            Controls.Add(btnNuevo);
            Controls.Add(cbxSeguroMedico);
            Controls.Add(nudHorasExtras);
            Controls.Add(nudAniosExperiencia);
            Controls.Add(cbxNivelEducacion);
            Controls.Add(cbxCargo);
            Controls.Add(cbxDepartamento);
            Controls.Add(cbxEstadoCivil);
            Controls.Add(rdbFemenino);
            Controls.Add(rdbMasculino);
            Controls.Add(dtpFechaIngreso);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtTelefono);
            Controls.Add(txtCorreo);
            Controls.Add(txtSalarioBase);
            Controls.Add(txtDireccion);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtCedula);
            Controls.Add(lblTelefono);
            Controls.Add(lblCorreo);
            Controls.Add(lblHorasExtras);
            Controls.Add(lblAniosExperiencia);
            Controls.Add(lblSalarioBase);
            Controls.Add(lblNivelEducacion);
            Controls.Add(lblCargo);
            Controls.Add(lblDepartamento);
            Controls.Add(lblDireccion);
            Controls.Add(lblEstadoCivil);
            Controls.Add(lblSexo);
            Controls.Add(lblFechaIngreso);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombres);
            Controls.Add(lblCedula);
            Name = "FrmEmpleado";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mantenimiento de Empleado";
            ((System.ComponentModel.ISupportInitialize)nudAniosExperiencia).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHorasExtras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCedula;
        private Label lblNombres;
        private Label lblApellidos;
        private Label lblFechaNacimiento;
        private Label lblFechaIngreso;
        private Label lblSexo;
        private Label lblEstadoCivil;
        private Label lblDireccion;
        private Label lblDepartamento;
        private Label lblCargo;
        private Label lblNivelEducacion;
        private Label lblSalarioBase;
        private Label lblAniosExperiencia;
        private Label lblHorasExtras;
        private Label lblCorreo;
        private Label lblTelefono;
        private TextBox txtCedula;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtDireccion;
        private TextBox txtSalarioBase;
        private TextBox txtCorreo;
        private TextBox txtTelefono;
        private DateTimePicker dtpFechaNacimiento;
        private DateTimePicker dtpFechaIngreso;
        private RadioButton rdbMasculino;
        private RadioButton rdbFemenino;
        private ComboBox cbxEstadoCivil;
        private ComboBox cbxDepartamento;
        private ComboBox cbxCargo;
        private ComboBox cbxNivelEducacion;
        private NumericUpDown nudAniosExperiencia;
        private NumericUpDown nudHorasExtras;
        private CheckBox cbxSeguroMedico;
        private Button btnNuevo;
        private Button btnGrabar;
        private Button btnConsultar;
        private Button btnEliminar;
        private Button btnSalir;
    }
}
