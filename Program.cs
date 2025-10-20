using System;
using System.Collections.Generic;
namespace AdministracionPersonal
{
    class Program
    {
        static List<Empleado> listaEmpleados = new List<Empleado>();

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir) 
            {
                Console.WriteLine("AdministracionEmpleados");
                Console.WriteLine("1. AgregarEmpleado");
                Console.WriteLine("2. ModificarEmpleado");
                Console.WriteLine("3. EliminarEmpleado");
                Console.WriteLine("4. MostrarTodos");
                Console.WriteLine("5. Salir");
                Console.WriteLine("Seleccione una opcion: ");
                int opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: AgregarEmpleado(); break;
                    case 2: ModificarEmpleado(); break;
                    case 3: EliminarEmpleado(); break;
                    case 4: MostrarTodos(); break;
                    case 5: salir = true; break;
                    default: Console.WriteLine("OpcionInvalida"); break;
                }
            }
                Console.WriteLine("\n Programa finalizado. Presione una tecla para salir");
                Console.ReadKey();
        }

  //metodos 
    static void AgregarEmpleado()
    {
        Console.WriteLine("\n Seleccione el tipo de empleado:  ");
        Console.WriteLine("1. EmpleadoPlanta");
            Console.WriteLine("2. EmpleadoTemporal");
        Console.WriteLine("opcion:   ");
        int tipo = int.Parse(Console.ReadLine());

        Console.Write("Id: ");
        int Id = int.Parse(Console.ReadLine());
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Apellido: ");
        string apellido = Console.ReadLine();
        Console.Write("sueldoBruto: ");
        double sueldoBruto = double.Parse(Console.ReadLine());

        if (tipo == 1)
        {
            Console.Write("Antiguedad (años): ");
            int antiguedad = int.Parse(Console.ReadLine());
            listaEmpleados.Add(new EmpleadoPlanta(Id, nombre, apellido, sueldoBruto, antiguedad));

        }
        else if (tipo == 2)
        {
            Console.Write("Meses de contrato: ");
            int meses = int.Parse(Console.ReadLine());
            listaEmpleados.Add(new EmpleadoTemporal(Id, nombre, apellido, sueldoBruto, meses));

        }
            Console.WriteLine("Empleado agregado con exito");
            Console.WriteLine();
        }
        static void ModificarEmpleado()
        {
            Console.Write("Ingrese el id del empleado a modificar: ");
            int id = int.Parse(Console.ReadLine());

            Empleado emp = listaEmpleados.Find(e => e.IdEmpleado == id);
            if (emp != null)
            {
                Console.Write("Nuevo Id: ");
                emp.IdEmpleado  = int.Parse(Console.ReadLine());

                Console.Write("Nuevo Nombre: ");
                emp.Nombre = Console.ReadLine();

                Console.Write("Nuevo Apellido: ");
                emp.Apellido = Console.ReadLine();

                Console.Write("Nuevo SueldoBruto: ");
                emp.SueldoBruto = double.Parse(Console.ReadLine());

                Console.WriteLine("Empleado modificado ");

            }
            else
            {
                Console.WriteLine("No se encontro Empleado con ese ID ");
            }
        }
        static void EliminarEmpleado()
        {
            Console.WriteLine("Ingrese el ID del Empleado a eliminar:  ");
            int id = int.Parse(Console.ReadLine());

            Empleado emp = listaEmpleados.Find(e => e.IdEmpleado == id);
            if (emp != null)
            {
                listaEmpleados.Remove(emp);
                Console.WriteLine("Empleado eliminado correctamente ");
            }
            else
            {
                Console.WriteLine("No se encontro empleado con ese ID ");

            }
        }
        static void MostrarTodos()
        {
            Console.WriteLine("Mostrar lista de empleados ");
            foreach (var e in listaEmpleados)
            {
                e.MostrarDatos();

            }
        }
    
    } 
}
        