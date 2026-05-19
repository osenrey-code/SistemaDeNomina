using System;
using System.Collections.Generic;

namespace SistemaDeNominas
{
    class Program
    {
        static List<Empleado> empleados = new();

        static void Main()
        {
            Console.Title = "Sistema de Nómina";
            Menu();
        }

        static void Menu()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("====================================");
                Console.WriteLine("        SISTEMA DE NÓMINA");
                Console.WriteLine("====================================");
                Console.ResetColor();

                Console.WriteLine("1. Agregar empleado");
                Console.WriteLine("2. Mostrar reporte semanal");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1: AgregarEmpleado(); break;
                    case 2: Reporte(); break;
                }

            } while (opcion != 3);
        }

        static void AgregarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("Tipo de empleado:");
            Console.WriteLine("1. Asalariado");
            Console.WriteLine("2. Por Horas");
            Console.WriteLine("3. Por Comisión");
            Console.WriteLine("4. Asalariado por Comisión");
            Console.Write("Opción: ");
            int tipo = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            Console.Write("Apellido: ");
            string apellido = Console.ReadLine() ?? "";
            Console.Write("Seguro Social: ");
            string ssn = Console.ReadLine() ?? "";

            switch (tipo)
            {
                case 1:
                    Console.Write("Salario semanal: ");
                    empleados.Add(new EmpleadoAsalariado(nombre, apellido, ssn, decimal.Parse(Console.ReadLine() ?? "")));
                    break;
                case 2:
                    Console.Write("Pago por hora: ");
                    decimal pago = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Horas trabajadas: ");
                    decimal horas = decimal.Parse(Console.ReadLine() ?? "0");
                    empleados.Add(new EmpleadoPorHoras(nombre, apellido, ssn, pago, horas));
                    break;
                case 3:
                    Console.Write("Ventas brutas: ");
                    decimal ventas = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Tarifa comisión: ");
                    decimal tarifa = decimal.Parse(Console.ReadLine() ?? "0");
                    empleados.Add(new EmpleadoPorComision(nombre, apellido, ssn, ventas, tarifa));
                    break;
                case 4:
                    Console.Write("Ventas brutas: ");
                    decimal v = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Tarifa comisión: ");
                    decimal t = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Salario base: ");
                    decimal sb = decimal.Parse(Console.ReadLine() ?? "0");
                    empleados.Add(new EmpleadoBaseMasComision(nombre, apellido, ssn, v, t, sb));
                    break;
            }

            Console.WriteLine("Empleado agregado correctamente.");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }

        static void Reporte()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("        REPORTE SEMANAL DE NÓMINA DETALLADO      ");
            Console.WriteLine($"        Fecha de emisión: {DateTime.Now.ToString("dd/MM/yyyy")}");
            Console.WriteLine("=================================================");
            Console.ResetColor();

            if (empleados == null || empleados.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[Aviso] No hay empleados registrados para generar el reporte.");
                Console.ResetColor();
                Console.WriteLine("\nPresione cualquier tecla para volver...");
                Console.ReadKey();
                return;
            }

            decimal totalNomina = 0;
            int contadorEmpleados = 0;

            foreach (Empleado e in empleados)
            {
                decimal pagoCalculado = e.CalcularIngresos();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n--- Empleado #{contadorEmpleados + 1} ---");
                Console.ResetColor();

                Console.WriteLine(e.ToString());
                Console.WriteLine($"Pago semanal a depositar: {pagoCalculado:C}");
                Console.WriteLine("-------------------------------------------------");

                totalNomina += pagoCalculado;
                contadorEmpleados++;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=================================================");
            Console.WriteLine("               RESUMEN DE LA NÓMINA              ");
            Console.WriteLine("=================================================");
            Console.WriteLine($"Total de empleados procesados: {contadorEmpleados}");
            Console.WriteLine($"Gran Total de la Nómina:       {totalNomina:C}");
            Console.WriteLine("=================================================");
            Console.ResetColor();

            Console.WriteLine("\nPresione cualquier tecla para finalizar y salir del reporte...");
            Console.ReadKey();
        }
    }
}
