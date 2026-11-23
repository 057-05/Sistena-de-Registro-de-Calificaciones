using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistena_de_Registro_de_Calificaciones.models
{
    public class Estudiante
    {
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Nota3 { get; set; }

        public Estudiante()
        {
            Matricula = "";
            Nombre = "";
        }
    }
}
