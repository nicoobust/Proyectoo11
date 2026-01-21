using System;
using System.Collections.Generic;
using System.IO;             
using System.Text.Json;
using System.Threading.Tasks;
using Utilidades;            

namespace Negocio
{
    public class JsonRepositorio<T> : IRepositorio<T>
    {
        private readonly string _ruta;

        // Constructor
        public JsonRepositorio(string ruta)   // es mejor que el parámetro no se llame igual que el campo
        {
            _ruta = ruta;
        }

        public List<T> ObtenerTodos()
        {
            try
            {
                if (!File.Exists(_ruta))
                    return new List<T>();

                string json = File.ReadAllText(_ruta);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<T>();

                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (FileNotFoundException ex)
            {
                // Archivo no encontrado => lo registramos y devolvemos lista vacía
                Logger.Log(ex, nameof(JsonRepositorio<T>), nameof(ObtenerTodos));
                return new List<T>();
            }
            catch (JsonException ex)
            {
                // Error al deserializar JSON (formato corrupto)
                Logger.Log(ex, nameof(JsonRepositorio<T>), nameof(ObtenerTodos));
                return new List<T>();
            }
            catch (Exception ex)
            {
                // Cualquier otro error inesperado
                Logger.Log(ex, nameof(JsonRepositorio<T>), nameof(ObtenerTodos));
                return new List<T>();
            }
            finally
            {
                // Aquí se podría cerrar streams si se los abriera manualmente
            }
        }

        public void GuardarTodos(List<T> entidades)
        {
            try
            {
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(entidades, opciones);
                File.WriteAllText(_ruta, json);
            }
            catch (UnauthorizedAccessException ex)
            {
                // No hay permisos para escribir en la ruta
                Logger.Log(ex, nameof(JsonRepositorio<T>), nameof(GuardarTodos));
                throw; // se vuelve a lanzar para que la UI/servicio avise al usuario
            }
            catch (IOException ex)
            {
                // Problema de E/S (disco lleno, archivo bloqueado, etc.)
                Logger.Log(ex, nameof(JsonRepositorio<T>), nameof(GuardarTodos));
                throw;
            }
            catch (Exception ex)
            {
                // Error inesperado
                Logger.Log(ex, nameof(JsonRepositorio<T>), nameof(GuardarTodos));
                throw;
            }
            finally
            {
                // De nuevo, si hubiera recursos que liberar, sería aquí
            }
        }
    }
}
