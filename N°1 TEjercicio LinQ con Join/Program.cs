using N_1_TEjercicio_LinQ_con_Join.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_1_TEjercicio_LinQ_con_Join
{
    internal class Program
    {
        /// <summary>
        /// 22/03/2026
        /// ASA
        /// este es el programa principal con el sistema de control de asistencias
        /// y consultar la información de los empleados y sus asistencias utilizando LINQ con JOIN
        /// </summary>
        static void Main(string[] args)
        {
        {
                List<Empleados> empleados = new List<Empleados>()
        {
            new Empleados(1, "Alexis", "Sistemas", new DateTime(2026-03-14)),
            new Empleados(2, "luis", "Gerente", new DateTime(2026-08-15)),
            new Empleados(3, "Ana", "Programador", new DateTime(2026 - 12 - 14)),
            new Empleados(4, "Karen", "Limpieza", new DateTime(2026 - 01 - 22)),
            new Empleados(5, "Luis", "Medico", new DateTime(2026 - 08 - 25)),
            new Empleados(6, "Fernanda", "Abogada", new DateTime(2026 - 03 - 14))
        };

                List<Asistencias> asistencias = new List<Asistencias>()
        {
            new Asistencias(1,1,DateTime.Today.AddDays(-1),DateTime.Today.AddDays(-1).AddHours(8)),
            new Asistencias(2,2,DateTime.Today.AddDays(-2),DateTime.Today.AddDays(-2).AddHours(9)),
            new Asistencias(3,3,DateTime.Today.AddDays(-3),DateTime.Today.AddDays(-3).AddHours(8)),
            new Asistencias(4,4,DateTime.Today.AddDays(-4),DateTime.Today.AddDays(-4).AddHours(10)),
            new Asistencias(5,5,DateTime.Today.AddDays(-5),DateTime.Today.AddDays(-5).AddHours(7)),
            new Asistencias(6,6,DateTime.Today.AddDays(-6),DateTime.Today.AddDays(-6).AddHours(8)),
            new Asistencias(7,1,DateTime.Today,DateTime.Today.AddHours(8)),
            new Asistencias(8,3,DateTime.Today,DateTime.Today.AddHours(9))
        };

                asistencias[0].HoraSalida = asistencias[0].HoraEntrada.AddHours(8);
                asistencias[1].HoraSalida = asistencias[1].HoraEntrada.AddHours(7);
                asistencias[2].HoraSalida = asistencias[2].HoraEntrada.AddHours(6);

                int opcion;

                do
                {

                    Console.WriteLine("Sistema de control de asistencias");
                    Console.WriteLine("1. Ver catálogo de empleados");
                    Console.WriteLine("2. Ver todos los registros de asistencia");
                    Console.WriteLine("3. Ver asistencias completas (JOIN)");
                    Console.WriteLine("4. Buscar asistencias por empleado");
                    Console.WriteLine("5. Buscar asistencias por fecha");
                    Console.WriteLine("6. Ver empleados sin salida (aún trabajando)");
                    Console.WriteLine("7. Registrar salida de empleado");
                    Console.WriteLine("8. Salir");
                    Console.Write("Selecciona una opción: ");

                    opcion = int.Parse(Console.ReadLine());



                    switch (opcion)
                    {
                        case 1:
                            foreach (var e in empleados)
                                e.MostrarInfo();
                            break;

                        case 2:
                            foreach (var a in asistencias)
                                a.MostrarInfoBasica();
                            break;

                        case 3:
                            var join = from a in asistencias
                                       join e in empleados
                                       on a.IdEmpleado equals e.Id
                                       select new
                                       {
                                           e.NombreCompleto,
                                           e.Puesto,
                                           a.Fecha,
                                           a.HoraEntrada,
                                           a.HoraSalida,
                                           Horas = a.HoraSalida.HasValue
                                               ? (a.HoraSalida.Value - a.HoraEntrada).TotalHours
                                               : (double?)null
                                       };

                            foreach (var x in join)
                            {
                                Console.WriteLine($"Empleado: {x.NombreCompleto}");
                                Console.WriteLine($"Puesto: {x.Puesto}");
                                Console.WriteLine($"Fecha: {x.Fecha.ToShortDateString()}");
                                Console.WriteLine($"Entrada: {x.HoraEntrada.ToShortTimeString()}");
                                Console.WriteLine($"Salida: {(x.HoraSalida.HasValue ? x.HoraSalida.Value.ToShortTimeString() : "Pendiente")}");
                                Console.WriteLine($"Horas: {(x.Horas.HasValue ? x.Horas.Value.ToString("0.00") : "En curso")}");

                            }
                            break;

                        case 4:
                            Console.Write("Ingresa ID del empleado: ");
                            int idEmp = int.Parse(Console.ReadLine());

                            var porEmpleado = asistencias.Where(a => a.IdEmpleado == idEmp);

                            foreach (var a in porEmpleado)
                                a.MostrarInfoBasica();
                            break;

                        case 5:
                            Console.Write("Ingresa fecha (Año-Mes-Dia): ");
                            DateTime fecha = DateTime.Parse(Console.ReadLine());

                            var porFecha = asistencias.Where(a => a.Fecha.Date == fecha.Date);

                            foreach (var a in porFecha)
                                a.MostrarInfoBasica();
                            break;

                        case 6:
                            var sinSalida = asistencias.Where(a => !a.HoraSalida.HasValue);

                            foreach (var a in sinSalida)
                                a.MostrarInfoBasica();
                            break;

                        case 7:
                            Console.Write("ID de asistencia: ");
                            int idAsis = int.Parse(Console.ReadLine());

                            var asistencia = asistencias.Find(a => a.Id == idAsis);

                            if (asistencia != null)
                            {
                                asistencia.RegistrarSalida();
                                Console.WriteLine("Salida registrada.");
                            }
                            else
                                Console.WriteLine("No encontrada.");
                            break;

                        case 8:
                            Console.WriteLine("Saliendo");
                            break;
                    }

                } while (opcion != 8);

                Console.ReadKey();
            }
        }
    }
}
