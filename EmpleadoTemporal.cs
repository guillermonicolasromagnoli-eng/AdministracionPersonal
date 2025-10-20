using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdministracionPersonal
{
    public class EmpleadoTemporal : Empleado
    {
        //atributos privados
        protected int mesesContrato;

        public int MesesContrato { get; set; }

        public EmpleadoTemporal() { }
        public EmpleadoTemporal(int idEmpleado, string nombre, string apellido, double sueldoBruto, int mesesContrato) : base(idEmpleado, nombre, apellido, sueldoBruto)
        {
            this.mesesContrato = mesesContrato;
        
        }
        //EmpleadoTemporal 15% por ser temporal 
        public override double calcularSueldo()
        {
            return sueldoBruto * 1.5;
        }
        public override void MostrarDatos()
        {
            Console.WriteLine($"[EmpleadoTemporal] {IdEmpleado} {Nombre} {Apellido}, Sueldo Final :{calcularSueldo():C}, Contrato : {MesesContrato} meses");
        }
    }
}
