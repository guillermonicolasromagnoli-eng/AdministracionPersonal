using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdministracionPersonal
{
    public class EmpleadoPlanta: Empleado
    {
        //atributos privados
        protected int antiguedad;

        //atributo publico
        public int Antiguedad { get; set; }

        //constructores
        public EmpleadoPlanta() { }

        public EmpleadoPlanta(int idEmpleado, string nombre, string apellido, double sueldoBruto, int antiguedad) : base(idEmpleado, nombre, apellido, sueldoBruto)
        {
            this.Antiguedad = antiguedad;
        }

        //EmpleadoPlanta cobra 5% por antiguedad 
        public override double calcularSueldo()
        {
            return SueldoBruto + (sueldoBruto * 0.05 * antiguedad);
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"[empleadoPlanta] : {IdEmpleado}, {Nombre}, {Apellido}, Antiguedad: {antiguedad} años, Sueldo total: {calcularSueldo():C}");
        }
    }
}
