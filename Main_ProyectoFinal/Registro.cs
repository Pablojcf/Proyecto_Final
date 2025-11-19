using System;
using Biblioteca_ProyectoFinal;

namespace Main_ProyectoFinal
{
    public class Registro
    {
        // ====================================================================
        // FUNCIÓN GENÉRICA DE REGISTRO (DRY)
        // ====================================================================

        /// <summary>
        /// Función privada genérica para registrar cualquier persona (Docente o Estudiante).
        /// Ahora detecta la tecla ESC en el primer prompt usando LeerInputConEscape.
        /// Devuelve true si el registro fue exitoso, false si fue cancelado o falló.
        /// </summary>
        private static bool RegistrarPersona(ref int[] dniArray, ref string[] nombreArray, string entidadNombre)
        {
            int DNI;
            string nombre;
            bool error;
            const int MAX_DNI_LENGTH = 8; // DNI de 8 dígitos
            const int INPUT_X = 7; // Columna fija para inputs
            const int INPUT_Y = 8; // Fila fija para inputs

            // 1. Configuración inicial de la pantalla
            CaracteristicasConsola.LimpiarAreaDeTrabajo(4, Console.WindowHeight - 2);
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 4, $"--- REGISTRO DE {entidadNombre.ToUpper()} ---");
            // Instrucción para salir
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 5, "Presione [ESC] para cancelar y volver al submenú.");

            do
            {
                error = false;
                // Limpiamos solo las líneas de input/error
                CaracteristicasConsola.BorrarLinea(7, 8, Console.WindowWidth - 10);
                CaracteristicasConsola.BorrarLinea(9, 15, 80);
                CaracteristicasConsola.BorrarLinea(9, 16, 80);

                // 2. Pedir DNI usando el nuevo método que detecta ESC
                string promptDni = $"Ingrese el DNI del {entidadNombre} ({MAX_DNI_LENGTH} dígitos): ";
                CaracteristicasConsola.EscribirEnPosicionSubmenu(INPUT_X, INPUT_Y, promptDni);

                string inputDni = CaracteristicasConsola.LeerInputConEscape(
                    INPUT_X + promptDni.Length, // Columna después del prompt
                    INPUT_Y,// Fila fija
                    MAX_DNI_LENGTH
                );

                // 3. VALIDACIÓN: Salida por ESC
                if (inputDni == null)
                {
                    CaracteristicasConsola.BorrarLinea(5, 5, Console.WindowWidth - 10);
                    return false; // Cancelado por el usuario (ESC presionado)
                }

                // 4. VALIDACIÓN: Formato (8 dígitos y numérico)
                if (inputDni.Length != MAX_DNI_LENGTH || !int.TryParse(inputDni, out DNI))
                {
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 16, $"Error: El DNI debe tener exactamente {MAX_DNI_LENGTH} dígitos numéricos.");
                    error = true;
                    Console.ReadKey(true);
                    continue;
                }

                // 5. VALIDACIÓN CRÍTICA: DNI Único en todo el sistema (Docentes y Estudiantes)
                bool yaExisteEnDocentes = Array.IndexOf(Arreglos.DniDocente, DNI) != -1;
                bool yaExisteEnEstudiantes = Array.IndexOf(Arreglos.DniEstudiante, DNI) != -1;

                if (yaExisteEnDocentes || yaExisteEnEstudiantes)
                {
                    string rolExistente = yaExisteEnDocentes ? "docente" : "estudiante";

                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 15,
                        $"Error: El DNI {DNI} ya está registrado en el sistema como {rolExistente}."
                    );
                    error = true;
                    Console.ReadKey(true);
                    continue;
                }

                // 6. Pedir Nombre
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y, Console.WindowWidth - 10);
                CaracteristicasConsola.EscribirEnPosicionSubmenu(INPUT_X, INPUT_Y, $"Ingrese el Nombre del {entidadNombre}: ");
                nombre = Console.ReadLine();
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y, Console.WindowWidth - 10);

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 15, $"Error: El nombre del {entidadNombre} no puede estar vacío.");
                    error = true;
                    Console.ReadKey(true);
                    continue;
                }

                // 7. Registro (Redimensionamiento y Guardado)
                int nuevoTamano = dniArray.Length + 1;
                Array.Resize(ref dniArray, nuevoTamano);
                Array.Resize(ref nombreArray, nuevoTamano);

                int indiceFinal = nuevoTamano - 1;

                dniArray[indiceFinal] = DNI;
                nombreArray[indiceFinal] = nombre;

                CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 15, $"¡{entidadNombre.ToUpper()} {nombre} (DNI: {DNI}) registrado correctamente!");
                CaracteristicasConsola.BorrarLinea(5, 5, Console.WindowWidth - 10); // Borra la instrucción ESC
                Console.ReadKey();
                return true; // Éxito

            } while (error);

            return false;
        }

        // ====================================================================
        // MÉTODOS PÚBLICOS DE REGISTRO (Ahora muy simples)
        // ====================================================================

        public static bool RegistrarDocente()
        {
            return RegistrarPersona(ref Arreglos.DniDocente, ref Arreglos.NomDocente, "docente");
        }

        public static bool RegistrarEstudiante()
        {
            return RegistrarPersona(ref Arreglos.DniEstudiante, ref Arreglos.NomEstudiante, "estudiante");
        }
        // --------------------------------------------------------------------

        /// <summary>
        /// Registra un nuevo Curso (la lógica de este método no se podía unificar).
        /// </summary>        
        public static bool RegistrarCurso()
        {
            string codigoCurso;
            string nombreCurso;
            double costo;
            bool error = true;
            const int MAX_CODIGO_LENGTH = 10;
            const int INPUT_X = 7;
            const int INPUT_Y_CODIGO = 8;
            const int INPUT_Y_NOMBRE = 9;
            const int INPUT_Y_COSTO = 10;

            CaracteristicasConsola.LimpiarAreaDeTrabajo(4, Console.WindowHeight - 2);
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 4, "--- REGISTRO DE CURSO ---");
            CaracteristicasConsola.EscribirEnPosicionSubmenu(5, 5, "Presione [ESC] para cancelar y volver al submenú.");

            do
            {
                // Limpiamos mensajes previos
                CaracteristicasConsola.BorrarLinea(9, 15, 80);
                CaracteristicasConsola.BorrarLinea(9, 16, 80);
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y_CODIGO, Console.WindowWidth - 10);
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y_NOMBRE, Console.WindowWidth - 10);
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y_COSTO, Console.WindowWidth - 10);

                // --- 1. Pedir y Validar Código de Curso (Detecta ESC) ---
                string promptCodigo = "Ingrese el Código del Curso (ej. C001): ";
                CaracteristicasConsola.EscribirEnPosicionSubmenu(INPUT_X, INPUT_Y_CODIGO, promptCodigo);

                codigoCurso = CaracteristicasConsola.LeerInputConEscape(
                    INPUT_X + promptCodigo.Length,
                    INPUT_Y_CODIGO,
                    MAX_CODIGO_LENGTH
                )?.ToUpper();

                // --- VALIDACIÓN: Salida por ESC ---
                if (codigoCurso == null)
                {
                    CaracteristicasConsola.BorrarLinea(5, 5, Console.WindowWidth - 10);
                    return false; // Cancelado
                }

                if (string.IsNullOrWhiteSpace(codigoCurso))
                {
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 15, "Error: El código de curso no puede estar vacío.");
                    Console.ReadKey(true);
                    error = true;
                    continue;
                }

                // VALIDACIÓN: Código Único
                if (Array.IndexOf(Arreglos.CodCurso, codigoCurso) != -1)
                {
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 15, "Error: El código " + codigoCurso + " ya está registrado.");
                    Console.ReadKey(true);
                    error = true;
                    continue;
                }

                // Esto borra el texto "Ingrese el Código del Curso (ej. C001): "
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y_CODIGO, Console.WindowWidth - 10);

                // --- 2. Pedir y Validar Nombre del Curso ---
                CaracteristicasConsola.EscribirEnPosicionSubmenu(INPUT_X, INPUT_Y_NOMBRE, "Ingrese el Nombre/Título del Curso: ");
                nombreCurso = Console.ReadLine() ?? string.Empty;
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y_NOMBRE, Console.WindowWidth - 10);

                if (string.IsNullOrWhiteSpace(nombreCurso))
                {
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 15, "Error: El nombre del curso no puede estar vacío.");
                    Console.ReadKey(true);
                    error = true;
                    continue;
                }

                // --- 3. Pedir y Validar Costo ---
                CaracteristicasConsola.EscribirEnPosicionSubmenu(INPUT_X, INPUT_Y_COSTO, "Ingrese el Costo del Curso (ej. 150.50): ");
                string inputCosto = Console.ReadLine();
                CaracteristicasConsola.BorrarLinea(INPUT_X, INPUT_Y_COSTO, Console.WindowWidth - 10);

                if (double.TryParse(inputCosto, out costo) && costo > 0)
                {
                    // Registro
                    int nuevoTamano = Arreglos.CodCurso.Length + 1;

                    Array.Resize(ref Arreglos.CodCurso, nuevoTamano);
                    Array.Resize(ref Arreglos.Curso, nuevoTamano);
                    Array.Resize(ref Arreglos.Costo, nuevoTamano);

                    int indiceFinal = nuevoTamano - 1;

                    Arreglos.CodCurso[indiceFinal] = codigoCurso;
                    Arreglos.Curso[indiceFinal] = nombreCurso;
                    Arreglos.Costo[indiceFinal] = costo;

                    int filaMensaje = 7;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $"¡Curso registrado correctamente!");
                    filaMensaje++;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $" ");
                    filaMensaje++;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $"  Nombre: {nombreCurso}");
                    filaMensaje++;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $" ");
                    filaMensaje++;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $"  Código: {codigoCurso}");
                    filaMensaje++;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $" ");
                    filaMensaje++;
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, filaMensaje, $"  Costo: {costo:C}");

                    error = false;
                }
                else
                {
                    CaracteristicasConsola.EscribirEnPosicionSubmenu(9, 16, "Error: Ingrese un costo numérico válido y positivo.");
                    Console.ReadKey(true);
                    error = true;
                }

            } while (error);

            CaracteristicasConsola.BorrarLinea(5, 5, Console.WindowWidth - 10); // Borra la instrucción ESC
            Console.ReadKey();
            return true;
        }
    }
}
