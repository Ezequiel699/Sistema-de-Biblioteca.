namespace Biblioteca.Models
{
    public class Libro : Material
    {
        public string Autor { get; }

        public Libro(string titulo, int anio, string autor)
            : base(titulo, anio)
        {
            Autor = autor;
        }

        public override string ObtenerDescripcion()
        {
            return $"Libro: {Titulo}, Autor: {Autor}, Año: {AnioPublicacion}";
        }
    }
}
