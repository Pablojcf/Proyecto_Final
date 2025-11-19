using System;

namespace Biblioteca_ProyectoFinal
{
    public class Interfaz
    {
        // Variables estáticas para "recordar" la posición del slot
        private static int cacheColumnaSlot = 0;
        private static int cacheAnchoSlot = 0;

        //Se encarga de dibujar la interfaz del menú y devolver la opción seleccionada
        public static int InterfazPrincipal()
        {
            string[] Menu = new string[] { "REGISTRAR", "ASISTENCIA", "REPORTES", "SALIR" };
            int opcionActual = 0;  // Índice de la opción seleccionada


            //Inicializamos bucle principal del menu
            while (true)
            {
                //1. Limpiamos la consola
                Console.Clear();

                //2. Dibujamos la interfaz del menú                

                CaracteristicasConsola.ImprimirBarraTitulo("SISTEMA DE GESTIÓN DE ASISTENCIA");
                CaracteristicasConsola.ImprimirMenuHorizontal(Menu, opcionActual);
                CaracteristicasConsola.ImprimirBordesLaterales();
                CaracteristicasConsola.ImprimirBarraDivisoriaInferior();


                //3. Esperamos la entrada del usuario
                //El true evita que la tecla presionada se muestre en pantalla
                ConsoleKeyInfo tecla = Console.ReadKey(true); // Capturamos la tecla presionada

                //4. Procesamos la entrada del usuario
                switch (tecla.Key) //Te indica el nombre de la tecla física que se presionó (por ejemplo, Enter, LeftArrow, A, F1, D3). Es útil para comandos o movimientos en un juego.
                {
                    //Navegación con flechas
                    case ConsoleKey.RightArrow:
                        //Si sumamos 1 a la opción actual y nos pasamos del límite, volvemos al inicio
                        opcionActual = (opcionActual + 1) % Menu.Length; // Módulo para generar el círculo
                        break;
                    case ConsoleKey.LeftArrow:
                        // Si restamos 1, comprobamos si es negativo para ir al final
                        if (opcionActual == 0)
                        {
                            opcionActual = Menu.Length - 1; // Vamos a la última opción
                        }
                        else
                        {
                            opcionActual--; // Restamos 1 en cada iteración (opcionActual = 1,2,3)
                        }
                        break;
                    case ConsoleKey.Enter:
                        // ANTES DE SALIR: Calculamos y guardamos la posición
                        int anchoConsola = Console.WindowWidth;
                        int anchoSlotBase = anchoConsola / Menu.Length;
                        int colInicio = anchoSlotBase * opcionActual;
                        int anchoSlotActual = anchoSlotBase;

                        if (opcionActual == Menu.Length - 1)
                        {
                            anchoSlotActual = anchoConsola - colInicio;
                        }

                        // Guardamos los valores en las variables de la clase
                        cacheColumnaSlot = colInicio;
                        cacheAnchoSlot = anchoSlotActual;
                        return opcionActual;
                }
            }
        }
        /// <summary>
        /// Dibuja el menú vertical (Submenú de Registro/Reportes) y maneja la navegación.
        /// Ahora soporta la tecla ESC para salir, devolviendo -1.
        /// </summary>
        public static int InterfazSecundaria()
        {
            string[] MenuRegistrar = new string[] { "DOCENTE", "ESTUDIANTE", "CURSO" };
            int opcionActual = 0;
            int filaInicioVertical = Console.CursorTop;

            // Leemos los valores que guardó "InterfazPrincipal"
            int colInicioSlot = cacheColumnaSlot;
            int anchoSlot = cacheAnchoSlot;

            while (true)
            {
                CaracteristicasConsola.ImprimirMenuVertical(MenuRegistrar, opcionActual, filaInicioVertical, colInicioSlot, anchoSlot);
                ConsoleKeyInfo tecla = Console.ReadKey(true);
                switch (tecla.Key)
                {
                    //Navegación con flechas
                    case ConsoleKey.UpArrow:
                        if (opcionActual == 0)
                        {
                            opcionActual = MenuRegistrar.Length - 1;
                        }
                        else
                        {
                            opcionActual--;
                        }
                        break;
                    case ConsoleKey.DownArrow:
                        opcionActual = (opcionActual + 1) % MenuRegistrar.Length;
                        break;
                    case ConsoleKey.Enter:
                        return opcionActual;

                    case ConsoleKey.Escape: // Nueva funcionalidad para salir
                        return -1; // Devuelve -1 para indicar que se salió con ESC
                }
            }

        }
    }
}
