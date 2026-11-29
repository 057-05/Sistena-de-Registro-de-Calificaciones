using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistena_de_Registro_de_Calificaciones.models
{
    public class Estudiante
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public double Periodo1 { get; set; }
        public double Periodo2 { get; set; }
        public double Periodo3 { get; set; }
        public double Periodo4 { get; set; }

        public Estudiante()
        {
            Codigo = "";
            Nombre = "";
        }
    }
}
