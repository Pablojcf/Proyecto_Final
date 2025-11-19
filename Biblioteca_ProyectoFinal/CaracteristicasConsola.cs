using System;
using System.Text;

namespace Biblioteca_ProyectoFinal
{
    public class CaracteristicasConsola
    {
        public static void ImprimirBarraDivisoriaInferior()
        {
            // 1. GUARDAMOS LA POSICIÓN ACTUAL
            // (Guardamos dónde estaba el cursor antes de empezar)
            int filaOriginal = Console.CursorTop;
            int colOriginal = Console.CursorLeft;
            bool cursorVisibleOriginal = Console.CursorVisible;
            Console.CursorVisible = false; // Ocultamos el cursor mientras dibujamos

            int anchoConsola = Console.WindowWidth;
            // Imprimimos la barra inferior
            Console.SetCursorPosition(0, Console.WindowHeight - 1); //
            Console.Write(new string('-', anchoConsola));

            // Devolvemos el cursor a la posición donde estaba originalmente.
            Console.SetCursorPosition(colOriginal, filaOriginal);
            Console.CursorVisible = cursorVisibleOriginal; // Restauramos la visibilidad
        }
        public static void ImprimirBarrasDivisorias()
        {
            int anchoConsola = Console.WindowWidth;
            // Imprimimos la barra superior
            Console.WriteLine(new string('-', anchoConsola));
        }
        public static void ImprimirBordesLaterales()
        {
            // 1. GUARDAMOS LA POSICIÓN ACTUAL
            // (Guardamos dónde estaba el cursor antes de empezar)
            int filaOriginal = Console.CursorTop;
            int colOriginal = Console.CursorLeft;
            bool cursorVisibleOriginal = Console.CursorVisible;

            Console.CursorVisible = false; // Ocultamos el cursor mientras dibujamos

            int altoConsola = Console.WindowHeight;
            for (int i = 0; i < altoConsola; i++)
            {
                // Vamos a la izquierda, dibujamos, vamos a la derecha, dibujamos
                Console.SetCursorPosition(0, i);
                Console.Write("|");
                Console.SetCursorPosition(Console.WindowWidth - 1, i);
                Console.Write("|");
            }

            // 2. ¡LA PARTE MÁS IMPORTANTE!
            // Devolvemos el cursor a la posición donde estaba originalmente.
            Console.SetCursorPosition(colOriginal, filaOriginal);
            Console.CursorVisible = cursorVisibleOriginal; // Restauramos la visibilidad
        }
        public static void ImprimirBarraTitulo(string titulo)
        {
            // Guardamos los colores actuales para restaurarlos después
            ConsoleColor originalBg = Console.BackgroundColor;
            ConsoleColor originalFg = Console.ForegroundColor;

            // Establecemos los colores del título (Verde)
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // Usamos la función de centrar que ya teníamos
            ImprimirBarrasDivisorias();
            ImprimirCentrado(titulo);
            ImprimirBarrasDivisorias();

            // Restauramos los colores originales
            Console.BackgroundColor = originalBg;
            Console.ForegroundColor = originalFg;
        }
        /// <summary>
        /// Imprime un texto centrado (la función que ya tenías).
        /// </summary>
        public static void ImprimirCentrado(string texto)
        {
            if (string.IsNullOrEmpty(texto)) // Si el texto es nulo o vacío, simplemente imprimimos una línea en blanco
            {
                Console.WriteLine();
                return;
            }
            int anchoConsola = Console.WindowWidth;
            int textoLength = texto.Length;

            // Si el texto es más largo que la consola, lo truncamos para evitar un desbordamiento.
            if (textoLength > anchoConsola)
            {
                texto = texto.Substring(0, anchoConsola);
                textoLength = anchoConsola;
            }

            // 1. Calcular el padding (relleno)
            int paddingTotal = anchoConsola - textoLength;
            int paddingIzquierdo = paddingTotal / 2;
            int paddingDerecho = paddingTotal - paddingIzquierdo; // Para compensar el redondeo

            // 2. Imprimir el Padding Izquierdo
            // El color de fondo (Verde) ya está establecido por ImprimirBarraTitulo.
            // Usamos 'Write' para permanecer en la misma línea.
            Console.Write(new string(' ', paddingIzquierdo));

            // 3. Imprimir el Texto
            // El texto se imprime con el ConsoleColor.Black establecido en ImprimirBarraTitulo.
            Console.Write(texto);

            // 4. Imprimir el Padding Derecho
            // Usamos 'WriteLine' para completar la línea y saltar a la siguiente.
            Console.WriteLine(new string(' ', paddingDerecho));
            // NOTA: No necesitamos restaurar colores aquí, pues ImprimirBarraTitulo lo hace al final.
        }

        /// <summary>
        /// Dibuja el menú horizontal.
        /// </summary>
        /// <param name="opciones">El array de strings con las opciones</param>
        /// <param name="opcionSeleccionada">El índice (0, 1, 2...) de la opción activa</param>
        public static void ImprimirMenuHorizontal(string[] opciones, int opcionSeleccionada)
        {
            int anchoConsola = Console.WindowWidth;
            int numOpciones = opciones.Length;

            // 1. Calculamos el ancho de cada "slot" o "celda"
            int anchoSlot = anchoConsola / numOpciones;

            int filaActual = Console.CursorTop;
            int columnaActual = 0; // Empezamos en la columna 0

            for (int i = 0; i < numOpciones; i++)
            {
                // 2. Ajustamos el ancho del último slot
                //    Esto corrige cualquier error de redondeo por la división
                int anchoSlotActual = anchoSlot;
                if (i == numOpciones - 1)
                {
                    anchoSlotActual = anchoConsola - columnaActual;//
                }

                // 3. Establecemos los colores del slot
                if (i == opcionSeleccionada)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                }

                // 4. Creamos el texto del botón, centrado dentro del slot
                string textoOpcion = opciones[i];

                // Truncamos el texto si es más largo que el slot
                if (textoOpcion.Length > anchoSlotActual)
                {
                    textoOpcion = textoOpcion.Substring(0, anchoSlotActual); // Tomamos solo los primeros caracteres que caben
                }

                // Calculamos el padding (relleno)
                int paddingTotal = anchoSlotActual - textoOpcion.Length;
                int paddingIzquierdo = Math.Max(0, paddingTotal / 2);
                int paddingDerecho = Math.Max(0, paddingTotal - paddingIzquierdo);

                // Creamos el string final para el botón
                string textoBoton = $"{new string(' ', paddingIzquierdo)}{textoOpcion}{new string(' ', paddingDerecho)}";

                // 5. Nos aseguramos de que el texto del botón llene el slot
                //    (esto puede faltar por 1 caracter si el padding es impar)
                if (textoBoton.Length < anchoSlotActual)
                {
                    textoBoton += new string(' ', anchoSlotActual - textoBoton.Length);
                }

                // 6. Imprimimos el botón en su posición
                Console.SetCursorPosition(columnaActual, filaActual);
                Console.Write(textoBoton);

                // 7. Avanzamos a la siguiente posición de columna
                columnaActual += anchoSlotActual;
            }

            Console.ResetColor();
            Console.CursorVisible = false;

            Console.SetCursorPosition(0, filaActual + 1);
        }
        public static void ImprimirMenuVertical(string[] opciones, int opcionSeleccionada, int filaInicio, int colInicioSlot, int anchoSlot)
        {
            int anchoConsola = Console.WindowWidth;

            int anchoMaxTexto = 0;

            // Calculamos el ancho máximo del texto de las opciones
            foreach (string opcion in opciones) // Recorremos todas las opciones
            {
                if (opcion.Length > anchoMaxTexto) // Si la longitud de la opción actual es mayor que el máximo registrado
                {
                    anchoMaxTexto = opcion.Length;
                }
            }
            int anchoBloque = anchoMaxTexto + 2; // Espacios laterales (" " + "TEXTO" + " ")

            int paddingIzquierdoBloque = Math.Max(0, (anchoSlot - anchoBloque) / 2);// Centrado dentro del slot
            int colInicioTexto = colInicioSlot + paddingIzquierdoBloque; // Columna donde empieza el texto

            // Dibujamos cada opción
            // Dibujamos cada opción
            for (int i = 0; i < opciones.Length; i++)
            {
                string textoConPadding = opciones[i].PadRight(anchoBloque); // Ya incluye el padding interno

                // 1. Ir al inicio de la línea a dibujar (DENTRO DEL BORDE LATERAL IZQUIERDO)
                Console.SetCursorPosition(1, filaInicio + i);

                // 2. PARTE A: Espacio antes del texto/bloque (fondo negro)
                // Se calcula el espacio que va desde la Columna 1 hasta colInicioTexto
                Console.BackgroundColor = ConsoleColor.Black;
                int paddingIzquierdoEnConsola = colInicioTexto - 1;
                if (paddingIzquierdoEnConsola > 0)
                {
                    Console.Write(new string(' ', paddingIzquierdoEnConsola));
                }

                // 3. PARTE B: El bloque de la opción con su color
                if (i == opcionSeleccionada)
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write(textoConPadding); // Escribimos el bloque resaltado

                    // Resetear el color después de escribir el texto
                    Console.ResetColor();
                }
                else
                {
                    // Opción no seleccionada (fondo negro)
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(textoConPadding); // Escribimos el bloque normal
                }

                // 4. PARTE C: Espacio después del bloque hasta el borde derecho (fondo negro)
                int colCursorActual = Console.CursorLeft;
                // El área de trabajo termina en Console.WindowWidth - 2.
                // Calculamos el espacio restante desde la posición actual del cursor hasta el borde.
                int paddingDerechoTotal = Math.Max(0, anchoConsola - 1 - colCursorActual);

                Console.BackgroundColor = ConsoleColor.Black;
                Console.Write(new string(' ', paddingDerechoTotal));
            }
            Console.ResetColor();
        }
        public static void EscribirEnPosicionSubmenu(int x, int y, string mensaje)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(mensaje);
        }
        public static void BorrarLinea(int x, int y, int longitud)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(new string(' ', longitud));
            Console.SetCursorPosition(x, y);
        }
        /// <summary>
        /// Limpia el área central de la consola entre la barra de menú y la barra inferior,
        /// respetando los bordes laterales.
        /// </summary>
        /// <param name="filaInicio">Fila inicial para empezar la limpieza (debe ser > 3).</param>
        /// <param name="filaFin">Fila final para terminar la limpieza (debe ser < WindowHeight - 1).</param>
        public static void LimpiarAreaDeTrabajo(int filaInicio, int filaFin)
        {
            int anchoConsola = Console.WindowWidth;
            // La línea vacía es Console.WindowWidth - 2 para respetar los bordes
            string lineaVacia = new string(' ', anchoConsola - 2);

            // Guardamos la posición original del cursor
            int filaOriginal = Console.CursorTop;
            int colOriginal = Console.CursorLeft;
            bool cursorVisibleOriginal = Console.CursorVisible;
            Console.CursorVisible = false;

            for (int i = filaInicio; i <= filaFin; i++)
            {
                // Limpiamos la línea entera, empezando en la columna 1 (después del borde izquierdo)
                Console.SetCursorPosition(1, i);
                Console.Write(lineaVacia);
            }

            // Restauramos la posición original del cursor
            Console.SetCursorPosition(colOriginal, filaOriginal);
            Console.CursorVisible = cursorVisibleOriginal;
        }
        /// <summary>
        /// Lee la entrada de texto del usuario caracter por caracter, permitiendo la detección de la tecla ESC.
        /// Retorna la cadena introducida o null si se presiona ESC.
        /// </summary>
        public static string LeerInputConEscape(int x, int y, int maxLength)
        {
            bool cursorVisibleOriginal = Console.CursorVisible;
            Console.CursorVisible = true;

            Console.SetCursorPosition(x, y);

            StringBuilder input = new StringBuilder();
            ConsoleKeyInfo keyInfo;
            int currentLength = 0;

            do
            {
                keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    BorrarLinea(x, y, maxLength);
                    Console.CursorVisible = cursorVisibleOriginal;
                    return null; // Cancelación
                }

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    break;
                }

                if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (currentLength > 0)
                    {
                        Console.Write("\b \b");
                        input.Remove(currentLength - 1, 1);
                        currentLength--;
                    }
                }
                else if (currentLength < maxLength && !char.IsControl(keyInfo.KeyChar))
                {
                    Console.Write(keyInfo.KeyChar);
                    input.Append(keyInfo.KeyChar);
                    currentLength++;
                }

            } while (true);

            BorrarLinea(x, y, maxLength);
            Console.CursorVisible = cursorVisibleOriginal;

            return input.ToString();
        }
    }
}
