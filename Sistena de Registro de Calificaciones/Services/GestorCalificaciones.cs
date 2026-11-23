using System.Linq;
using Sistena_de_Registro_de_Calificaciones.models;


namespace Sistena_de_Registro_de_Calificaciones.Services
{
    public class GestorCalificaciones
    {
        // Calcula el promedio de las tres calificaciones
        public double CalcularPromedio(Estudiante estudiante)
        {
            return (estudiante.Nota1 +
                    estudiante.Nota2 +
                    estudiante.Nota3) / 3;
        }

        // Determina si el estudiante aprobó o reprobó
        public string DeterminarEstado(double promedio)
        {
            return promedio >= 70 ? "Aprobado" : "Reprobado";
        }

        // Valida que las calificaciones estén entre 0 y 100
        public bool ValidarCalificaciones(Estudiante estudiante)
        {
            double[] notas =
            {
        estudiante.Nota1,
        estudiante.Nota2,
        estudiante.Nota3
    };

            return notas.All(nota => nota >= 0 && nota <= 100);
        }
    }
}



