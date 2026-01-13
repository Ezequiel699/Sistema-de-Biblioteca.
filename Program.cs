using Biblioteca.Models;

Console.WriteLine("=== Biblioteca ===");

Console.Write("Título del libro: ");
string tituloLibro = Console.ReadLine()!;

Console.Write("Autor del libro: ");
string autor = Console.ReadLine()!;

Console.Write("Año de publicación: ");
int anioLibro = int.Parse(Console.ReadLine()!);

Material libro = new Libro(tituloLibro, anioLibro, autor);

Console.Write("Título de la revista: ");
string tituloRevista = Console.ReadLine()!;

Console.Write("Número de la revista: ");
int numero = int.Parse(Console.ReadLine()!);

Console.Write("Año de publicación: ");
int anioRevista = int.Parse(Console.ReadLine()!);

Material revista = new Revista(tituloRevista, anioRevista, numero);

Console.WriteLine();
Console.WriteLine(libro.ObtenerDescripcion());
Console.WriteLine(revista.ObtenerDescripcion());
