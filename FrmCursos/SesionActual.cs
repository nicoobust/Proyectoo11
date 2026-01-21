using Datos;

namespace Presentacion
{
    public static class SesionActual
    {
        public static Usuario? Usuario { get; private set; }

        public static bool HaySesion => Usuario != null;

        public static void Iniciar(Usuario usuario)
        {
            Usuario = usuario;
        }

        public static void Cerrar()
        {
            Usuario = null;
        }
    }
}
