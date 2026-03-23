using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_1_TEjercicio_LinQ_con_Join.Clases
{
    internal class Asistencias
    {
        /// <summary>
        /// 22/03/2026
        /// ASA
        /// Esta clase representa las asistencias de los empleados 
        /// con las propiuedades necesarias
        /// </summary>

        public int Id { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSalida { get; set; }

        public Asistencias(int id, int idEmpleado, DateTime fecha, DateTime horaEntrada)
        {
            Id = id;
            IdEmpleado = idEmpleado;
            Fecha = fecha;
            HoraEntrada = horaEntrada;
            HoraSalida = null;
        }

        public void RegistrarSalida()
        {
            HoraSalida = DateTime.Now;
        }

        public double CalcularHorasTrabajadas()
        {
            if (HoraSalida.HasValue)
            {
                TimeSpan horas = HoraSalida.Value - HoraEntrada;
                return horas.TotalHours;
            }
            else
            {
                return 0;
            }
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine("ID Asistencia: " + Id);
            Console.WriteLine("ID Empleado: " + IdEmpleado);
            Console.WriteLine("Fecha: " + Fecha.ToShortDateString());
            Console.WriteLine("Hora Entrada: " + HoraEntrada.ToShortTimeString());

            if (HoraSalida.HasValue)
                Console.WriteLine("Hora Salida: " + HoraSalida.Value.ToShortTimeString());
            else
                Console.WriteLine("Hora Salida: No registrada");
        }
    }
}

