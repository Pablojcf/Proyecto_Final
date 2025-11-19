using System;

namespace Biblioteca_ProyectoFinal
{
    public class Arreglos
    {
        //Arreglos para los menús
        public static string[] Menu = { "REGISTRAR", "ASISTENCIA", "REPORTES", "SALIR" };
        public static string[] MenuRegistrar = { "DOCENTE", "ESTUDIANTE", "CURSO" };
        public static string[] MenuReportes = { "DOCENTE", "ESTUDIANTE", "CURSO" };

        //Arreglos paralelos para docentes
        public static int[] DniDocente = new int[0];
        public static string[] NomDocente = new string[0];

        //Arreglos paralelos para estudiantes
        public static int[] DniEstudiante = new int[0];
        public static string[] NomEstudiante = new string[0];

        //Arreglos paralelos para cursos
        public static string[] CodCurso = new string[0];
        public static string[] Curso = new string[0];
        public static double[] Costo = new double[0];
    }
}
