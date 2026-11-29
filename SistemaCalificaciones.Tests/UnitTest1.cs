
using Sistena_de_Registro_de_Calificaciones.models;
using Sistena_de_Registro_de_Calificaciones.Services;
using Xunit;

namespace SistemaCalificaciones.Tests
{
    public class CalificacionesTests
    {
        [Fact]
        public void CalcularPromedio_TresNotas_RetornaPromedioCorrecto()
        {
            var estudiante = new Estudiante
            {
                Codigo = "001",
                Nombre = "Juan Perez",
                Periodo1 = 85,
                Periodo2 = 90,
                Periodo3 = 95,
                Periodo4 = 80
            };

            var gestor = new GestorCalificaciones();

            double resultado = gestor.CalcularPromedio(estudiante);

            Assert.Equal(90, resultado);
        }

        [Fact]
        public void ValidarCalificaciones_NotasInvalidas_RetornaFalse()
        {
            var estudiante = new Estudiante
            {
                Codigo = "003",
                Nombre = "Maria Lopez",
                Periodo1 = 110,
                Periodo2 = 90,
                Periodo3 = 95,
                Periodo4 = 85
            };

            var gestor = new GestorCalificaciones();

            bool resultado = gestor.ValidarCalificaciones(estudiante);

            Assert.False(resultado);
        }
    }
}
