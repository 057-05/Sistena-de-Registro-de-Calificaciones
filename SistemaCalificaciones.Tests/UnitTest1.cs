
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
                Matricula = "001",
                Nombre = "Juan Perez",
                Nota1 = 85,
                Nota2 = 90,
                Nota3 = 95
            };

            var gestor = new GestorCalificaciones();

            double resultado = gestor.CalcularPromedio(estudiante);

            Assert.Equal(90, resultado);
        }

        [Fact]
        public void ValidarCalificaciones_NotasValidas_RetornaTrue()
        {
            var estudiante = new Estudiante
            {
                Matricula = "002",
                Nombre = "Pedro Lopez",
                Nota1 = 85,
                Nota2 = 90,
                Nota3 = 95
            };

            var gestor = new GestorCalificaciones();

            bool resultado = gestor.ValidarCalificaciones(estudiante);

            Assert.True(resultado);
        }
        [Fact]
        public void ValidarCalificaciones_NotasInvalidas_RetornaFalse()
        {
            var estudiante = new Estudiante
            {
                Matricula = "003",
                Nombre = "Maria Lopez",
                Nota1 = 110,
                Nota2 = 90,
                Nota3 = 95
            };

            var gestor = new GestorCalificaciones();

            bool resultado = gestor.ValidarCalificaciones(estudiante);

            Assert.False(resultado);
        }
    }
}
