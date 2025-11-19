using Biblioteca_ProyectoFinal;
using System;


namespace Main_ProyectoFinal
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Bucle principal del programa
            while (true)
            {

                // 1. Llamamos a la interfaz para que dibuje el menú y nos devuelva la opción
                int opcionSelect = Interfaz.InterfazPrincipal();


                // 2. Procesamos la opción (Esta era la lógica de 'ManejarSeleccion')
                switch (opcionSelect)
                {
                    case 0: // REGISTRAR

                        int seleccionRegistro = Interfaz.InterfazSecundaria();

                        // Si InterfazSecundaria devuelve -1, fue ESC. Volvemos al menú principal.
                        if (seleccionRegistro == -1)
                        {
                            break;
                        }

                        // Variable para saber si la función de registro terminó o fue cancelada con "ESC"
                        bool registroExitoso = true;

                        switch (seleccionRegistro)
                        {
                            case 0: // DOCENTE
                                // RegistrarDocente ahora devuelve true/false
                                registroExitoso = Registro.RegistrarDocente();
                                break;
                            case 1: // ESTUDIANTE
                                registroExitoso = Registro.RegistrarEstudiante();
                                break;
                            case 2: // CURSO
                                registroExitoso = Registro.RegistrarCurso();
                                break;
                        }
                        // Si el registro fue cancelado (retorno false de Opcion.*), rompemos el switch
                        // para volver a dibujar el menú horizontal.
                        if (!registroExitoso)
                        {
                            break;
                        }

                        break;

                    case 1: //ASISTENCIA
                        // Opción ASISTENCIA
                        CaracteristicasConsola.LimpiarAreaDeTrabajo(4, Console.WindowHeight - 2);
                        CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 5, "La opción ASISTENCIA está en desarrollo.");
                        Console.ReadKey(true);
                        break;

                    case 2:
                        // Configura el menú secundario con las opciones de Reportes
                        Arreglos.MenuRegistrar = Arreglos.MenuReportes;
                        int seleccionReporte = Interfaz.InterfazSecundaria();

                        // Restaura el menú de registro a su valor original
                        Arreglos.MenuRegistrar = new string[] { "DOCENTE", "ESTUDIANTE", "CURSO" };

                        // Si InterfazSecundaria devuelve -1, fue ESC. Volvemos al menú principal.
                        if (seleccionReporte == -1)
                        {
                            break;
                        }

                        switch (seleccionReporte)
                        {
                            case 0: // DOCENTE
                                Reportes.ReportarDocentes();
                                break;
                            case 1: // ESTUDIANTE
                                Reportes.ReportarEstudiantes();
                                break;
                            case 2: // CURSO
                                Reportes.ReportarCursos();
                                break;
                        }
                        break;
                    case 3:
                        // Si es 3 (SALIR), mostramos mensaje y salimos del Main
                        Console.Clear();
                        Console.WriteLine("\n¡Gracias por utilizar el sistema!");
                        Console.ReadKey(true);
                        return; // Termina el método Main y el programa
                }

                // 4. Pausa para volver al menú (antes estaba en 'ManejarSeleccion')
                // Esto solo se ejecuta si la opción NO fue 3 (porque el 'case 3' tiene un 'return')
                Console.WriteLine("\nPresiona cualquier tecla para volver al menú principal...");
                Console.ReadKey(true);
            }
        }
    }
}
