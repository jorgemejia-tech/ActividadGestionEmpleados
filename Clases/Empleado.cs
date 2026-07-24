using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmpleados.Clases
{
    public class Empleado
    {
        private string cedula; //caja de texto
        private string nombres; //caja de texto
        private string apellidos; //caja de texto
        private DateTime fechaNacimiento; //datetimepicker
        private DateTime fechaIngreso; //datetimepicker
        private string sexo; //radiobutton
        private string estado_civil; //dropdown
        private bool tiene_seguro_medico; //checkbox
        private string direccion; //caja de texto
        private string departamento; //dropdown
        private string cargo; //dropdown
        private string nivel_educacion; //dropdown
        private decimal salario_base; //caja de texto
        private int anios_experiencia; //numericupdown
        private int horas_extras; //numericupdown
        private string correo; //caja de texto
        private string telefono; //caja de texto

        public Empleado(string cedula, string nombres, string apellidos, DateTime fechaNacimiento, DateTime fechaIngreso, string sexo, string estado_civil, bool tiene_seguro_medico, string direccion, string departamento, string cargo, string nivel_educacion, decimal salario_base, int anios_experiencia, int horas_extras, string correo, string telefono)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.fechaIngreso = fechaIngreso;
            this.sexo = sexo;
            this.estado_civil = estado_civil;
            this.tiene_seguro_medico = tiene_seguro_medico;
            this.direccion = direccion;
            this.departamento = departamento;
            this.cargo = cargo;
            this.nivel_educacion = nivel_educacion;
            this.salario_base = salario_base;
            this.anios_experiencia = anios_experiencia;
            this.horas_extras = horas_extras;
            this.correo = correo;
            this.telefono = telefono;
        }

        public void actualizar(string nombres, string apellidos, DateTime fechaNacimiento, DateTime fechaIngreso, string sexo, string estado_civil, bool tiene_seguro_medico, string direccion, string departamento, string cargo, string nivel_educacion, decimal salario_base, int anios_experiencia, int horas_extras, string correo, string telefono)
        {
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.fechaIngreso = fechaIngreso;
            this.sexo = sexo;
            this.estado_civil = estado_civil;
            this.tiene_seguro_medico = tiene_seguro_medico;
            this.direccion = direccion;
            this.departamento = departamento;
            this.cargo = cargo;
            this.nivel_educacion = nivel_educacion;
            this.salario_base = salario_base;
            this.anios_experiencia = anios_experiencia;
            this.horas_extras = horas_extras;
            this.correo = correo;
            this.telefono = telefono;
        }


        [Key]
        public string Cedula { get => cedula; }

        [MaxLength(100)]
        public string Nombres { get => nombres; }

        [MaxLength(100)]
        public string Apellidos { get => apellidos; }

        public DateTime FechaNacimiento { get => fechaNacimiento; }
        public DateTime FechaIngreso { get => fechaIngreso; }

        [MaxLength(50)]
        public string Sexo { get => sexo; }

        [MaxLength(50)]
        public string Estado_civil { get => estado_civil; }

        public bool Tiene_seguro_medico { get => tiene_seguro_medico; }

        [MaxLength(200)]
        public string Direccion { get => direccion; }

        [MaxLength(100)]
        public string Departamento { get => departamento; }

        [MaxLength(100)]
        public string Cargo { get => cargo; }

        [MaxLength(100)]
        public string Nivel_educacion { get => nivel_educacion; }

        public decimal Salario_base { get => salario_base; }
        public int Anios_experiencia { get => anios_experiencia; }
        public int Horas_extras { get => horas_extras; }

        [MaxLength(150)]
        public string Correo { get => correo; }

        [MaxLength(20)]
        public string Telefono { get => telefono; }
    }
}
