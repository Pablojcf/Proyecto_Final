using Biblioteca_ProyectoFinal;
using System;


namespace Main_ProyectoFinal
{
    public class Reportes
    {
        //Reportes de Docentes, Estudiantes y Cursos
        public static void ReportarDocentes()
        {
            CaracteristicasConsola.LimpiarAreaDeTrabajo(4, Console.WindowHeight - 2);
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 4, "--- REPORTE DE DOCENTES ---");

            if (Arreglos.DniDocente.Length == 0)
            {
                CaracteristicasConsola.EscribirEnPosicionSubmenu(7, 6, "No hay docentes registrados aún.");
            }
            else
            {
                int filaInicio = 6;
                string encabezado = string.Format("{0,-15} | {1,-40}", "DNI", "NOMBRE COMPLETO");
                CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio, encabezado);
                filaInicio++;

                string separador = new string('-', 56);
                CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio, separador);
                filaInicio++;

                for (int i = 0; i < Arreglos.DniDocente.Length; i++)
                {
                    string linea = string.Format("{0,-15} | {1,-40}", Arreglos.DniDocente[i], Arreglos.NomDocente[i]);
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio + i, linea);
                }
            }

            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, Console.WindowHeight - 3, "Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }

        public static void ReportarEstudiantes()
        {
            CaracteristicasConsola.LimpiarAreaDeTrabajo(4, Console.WindowHeight - 2);
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 4, "--- REPORTE DE ESTUDIANTES ---");

            if (Arreglos.DniEstudiante.Length == 0)
            {
                CaracteristicasConsola.EscribirEnPosicionSubmenu(7, 6, "No hay estudiantes registrados aún.");
            }
            else
            {
                int filaInicio = 6;

                string encabezado = string.Format("{0,-15} | {1,-40}", "DNI", "NOMBRE COMPLETO");
                CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio, encabezado);
                filaInicio++;

                string separador = new string('-', 56);
                CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio, separador);
                filaInicio++;

                for (int i = 0; i < Arreglos.DniEstudiante.Length; i++)
                {
                    string linea = string.Format("{0,-15} | {1,-40}", Arreglos.DniEstudiante[i], Arreglos.NomEstudiante[i]);
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio + i, linea);
                }
            }

            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, Console.WindowHeight - 3, "Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }

        public static void ReportarCursos()
        {
            CaracteristicasConsola.LimpiarAreaDeTrabajo(4, Console.WindowHeight - 2);
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 4, "--- REPORTE DE CURSOS ---");

            if (Arreglos.CodCurso.Length == 0)
            {
                CaracteristicasConsola.EscribirEnPosicionSubmenu(7, 6, "No hay cursos registrados aún.");
            }
            else
            {
                int filaInicio = 6;
                string encabezado = string.Format("{0,-10} | {1,-40} | {2,10}", "CÓDIGO", "CURSO", "COSTO");
                CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio, encabezado);
                filaInicio++;

                string separador = new string('-', 64);
                CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio, separador);
                filaInicio++;

                for (int i = 0; i < Arreglos.CodCurso.Length; i++)
                {
                    string costoFormateado = Arreglos.Costo[i].ToString("C").PadLeft(10);
                    string linea = string.Format("{0,-10} | {1,-40} | {2}", Arreglos.CodCurso[i], Arreglos.Curso[i], costoFormateado);
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(5, filaInicio + i, linea);
                }
            }

            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, Console.WindowHeight - 3, "Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
