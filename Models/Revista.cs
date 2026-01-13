namespace Biblioteca.Models
{
    public class Revista : Material
    {
        public int Numero { get; }

        public Revista(string titulo, int anio, int numero)
            : base(titulo, anio)
        {
            Numero = numero;
        }

        public override string ObtenerDescripcion()
        {
            return $"Revista: {Titulo}, Número: {Numero}, Año: {AnioPublicacion}";
        }
    }
}
