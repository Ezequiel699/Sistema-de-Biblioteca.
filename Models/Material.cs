namespace Biblioteca.Models
{
    public abstract class Material
    {
        public string Titulo { get; }
        protected int AnioPublicacion { get; }

        protected Material(string titulo, int anio)
        {
            Titulo = titulo;
            AnioPublicacion = anio;
        }

        public abstract string ObtenerDescripcion();
    }
}
