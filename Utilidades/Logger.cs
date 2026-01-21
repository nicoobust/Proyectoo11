using System;
using System.IO;

namespace Utilidades
{
    public static class Logger
    {
        private static readonly string RutaLog = "errores.log";

        public static void Log(Exception ex, string nombreClase, string nombreMetodo)
        {
            try
            {
                string linea = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] " +
                               $"Clase: {nombreClase} - Método: {nombreMetodo} - Error: {ex.Message}";

                File.AppendAllText(RutaLog, linea + Environment.NewLine);
            }
            catch
            {
                // Si el log falla, no se vuelve a lanzar la excepción.
                
            }
        }
    }
}

