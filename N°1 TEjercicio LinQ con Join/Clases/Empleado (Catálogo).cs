using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_1_TEjercicio_LinQ_con_Join.Clases
{
    internal class Empleados
    {
        /// <summary>
        /// 22/03/2026
        ///  ASA
        ///  Esta clase sirve para los empleados del catálogo, con sus propiedades y un método para mostrar su información
        /// </summary>
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Empleados(int id, string nombreCompleto, string puesto, DateTime fechaIngreso)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Puesto = puesto;
            FechaIngreso = fechaIngreso;
        }
        public void MostrarInfo()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Nombre: " + NombreCompleto);
            Console.WriteLine("Puesto: " + Puesto);
            Console.WriteLine("Fecha de Ingreso: " + FechaIngreso.ToShortDateString());
        }
    }
}

