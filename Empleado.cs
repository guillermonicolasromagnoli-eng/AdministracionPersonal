using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AdministracionPersonal
{
    public class Empleado
    {
        //atributos protegidos 
        protected int idEmpleado;
        protected string nombre;
        protected string apellido;
        protected double sueldoBruto;

        //atributos publicos
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double SueldoBruto { get; set; }

        //constructor vacio
        public Empleado() { }

        //contructor
        public Empleado(int idEmpleado, string nombre, string apellido, double sueldoBruto)
        {
            this.IdEmpleado = idEmpleado;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.SueldoBruto = sueldoBruto;

        }

        public virtual double calcularSueldo()
        {
            return SueldoBruto;
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"Empleado: {idEmpleado} {nombre} {apellido}, SueldoBruto: {sueldoBruto:C}");

        }
    }
}
