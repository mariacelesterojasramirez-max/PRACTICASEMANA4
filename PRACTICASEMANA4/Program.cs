using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaBiblioteca
{
    class Libro
    {
        public string ISBN { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponible { get; set; } = true;
    }

    class Usuario
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public List<string> Historial { get; set; } = new List<string>();
    }

    class Prestamo
    {
        public string IdPrestamo { get; set; }
        public string UsuarioId { get; set; }
        public string ISBN { get; set; }
        public string Estado { get; set; } = "Activo";
    }

    class Program
    {
        static List<Libro> libros = new List<Libro>()
        {
            new Libro{ISBN="9780307474728", Titulo="Cien años de soledad", Autor="Gabriel García Márquez", Disponible=true},
            new Libro{ISBN="9789505471742", Titulo="Rayuela", Autor="Julio Cortázar", Disponible=false},
            new Libro{ISBN="9788437604947", Titulo="La ciudad y los perros", Autor="Mario Vargas Llosa", Disponible=true},
            new Libro{ISBN="9788437602950", Titulo="Fervor de Buenos Aires", Autor="Jorge Luis Borges", Disponible=true},
            new Libro{ISBN="9788420471839", Titulo="Los detectives salvajes", Autor="Roberto Bolaño", Disponible=true},
            new Libro{ISBN="9786070728791", Titulo="Pedro Páramo", Autor="Juan Rulfo", Disponible=false},
            new Libro{ISBN="9788497932769", Titulo="La casa de los espíritus", Autor="Isabel Allende", Disponible=true},
            new Libro{ISBN="9789875665677", Titulo="Santa Evita", Autor="Tomás Eloy Martínez", Disponible=true},
            new Libro{ISBN="9788497930017", Titulo="Arráncame la vida", Autor="Ángeles Mastretta", Disponible=true},
            new Libro{ISBN="9789507312180", Titulo="El amor en los tiempos del cólera", Autor="Gabriel García Márquez", Disponible=true},
        };

        static Dictionary<string, Usuario> usuarios = new Dictionary<string, Usuario>()
        {
            {"U001", new Usuario{Id="U001", Nombre="Ana Torres"}},
            {"U002", new Usuario{Id="U002", Nombre="Juan Pérez", Historial=new List<string>{"Rayuela"}}},
            {"U003", new Usuario{Id="U003", Nombre="Sofía Ramírez"}},
            {"U004", new Usuario{Id="U004", Nombre="Carlos Méndez", Historial=new List<string>{"Pedro Páramo"}}},
            {"U005", new Usuario{Id="U005", Nombre="Laura González"}},
            {"U006", new Usuario{Id="U006", Nombre="Diego Fernández"}},
            {"U007", new Usuario{Id="U007", Nombre="María Celeste Rojas"}},
            {"U008", new Usuario{Id="U008", Nombre="Andrés Castillo"}},
            {"U009", new Usuario{Id="U009", Nombre="Fernanda Morales"}},
            {"U010", new Usuario{Id="U010", Nombre="Luis Herrera"}},
        };

        static List<Prestamo> prestamos = new List<Prestamo>()
        {
            new Prestamo{IdPrestamo="P001", UsuarioId="U002", ISBN="9789505471742", Estado="Activo"},
            new Prestamo{IdPrestamo="P002", UsuarioId="U004", ISBN="9786070728791", Estado="Activo"},
        };

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("\n===== SISTEMA DE GESTIÓN DE BIBLIOTECA =====");
                Console.WriteLine("1. Listar libros");
                Console.WriteLine("2. Buscar libro");
                Console.WriteLine("3. Prestar libro");
                Console.WriteLine("4. Devolver libro");
                Console.WriteLine("5. Listar préstamos activos");
                Console.WriteLine("6. Historial de usuario");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: ListarLibros(); break;
                    case 2: BuscarLibro(); break;
                    case 3: PrestarLibro(); break;
                    case 4: DevolverLibro(); break;
                    case 5: ListarPrestamos(); break;
                    case 6: HistorialUsuario(); break;
                    case 0: Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

            } while (opcion != 0);
        }

        static void ListarLibros()
        {
            Console.WriteLine("\n--- LISTA DE LIBROS ---");
            foreach (var libro in libros)
            {
                string estado = libro.Disponible ? "Disponible" : "No disponible";
                Console.WriteLine($"{libro.Titulo} - {libro.Autor} ({estado})");
            }
        }

        static void BuscarLibro()
        {
            Console.Write("\nIngrese título, autor o ISBN: ");
            string criterio = Console.ReadLine().ToLower();
            var resultados = libros.Where(l =>
                l.Titulo.ToLower().Contains(criterio) ||
                l.Autor.ToLower().Contains(criterio) ||
                l.ISBN.Contains(criterio)).ToList();

            if (resultados.Count > 0)
            {
                foreach (var libro in resultados)
                {
                    string estado = libro.Disponible ? "Disponible" : "No disponible";
                    Console.WriteLine($"{libro.Titulo} - {libro.Autor} ({estado})");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron resultados.");
            }
        }

        static void PrestarLibro()
        {
            Console.Write("Ingrese ID de usuario: ");
            string userId = Console.ReadLine();
            Console.Write("Ingrese ISBN del libro: ");
            string isbn = Console.ReadLine();

            var libro = libros.FirstOrDefault(l => l.ISBN == isbn);
            if (libro != null && libro.Disponible)
            {
                libro.Disponible = false;
                usuarios[userId].Historial.Add(libro.Titulo);
                prestamos.Add(new Prestamo { IdPrestamo = $"P{prestamos.Count + 1:000}", UsuarioId = userId, ISBN = isbn });
                Console.WriteLine($"📚 Libro '{libro.Titulo}' prestado a {usuarios[userId].Nombre}");
            }
            else
            {
                Console.WriteLine("❌ No disponible para préstamo.");
            }
        }

        static void DevolverLibro()
        {
            Console.Write("Ingrese ID de usuario: ");
            string userId = Console.ReadLine();
            Console.Write("Ingrese ISBN del libro a devolver: ");
            string isbn = Console.ReadLine();

            var libro = libros.FirstOrDefault(l => l.ISBN == isbn);
            if (libro != null && !libro.Disponible)
            {
                libro.Disponible = true;
                var prestamo = prestamos.FirstOrDefault(p => p.UsuarioId == userId && p.ISBN == isbn && p.Estado == "Activo");
                if (prestamo != null)
                {
                    prestamo.Estado = "Devuelto";
                    Console.WriteLine($"✅ Libro '{libro.Titulo}' devuelto por {usuarios[userId].Nombre}");
                }
            }
            else
            {
                Console.WriteLine("❌ No se encontró préstamo activo.");
            }
        }

        static void ListarPrestamos()
        {
            Console.WriteLine("\n--- PRÉSTAMOS ACTIVOS ---");
            foreach (var p in prestamos.Where(x => x.Estado == "Activo"))
            {
                var libro = libros.First(l => l.ISBN == p.ISBN);
                Console.WriteLine($"{usuarios[p.UsuarioId].Nombre} tiene '{libro.Titulo}'");
            }
        }

        static void HistorialUsuario()
        {
            Console.Write("Ingrese ID de usuario: ");
            string userId = Console.ReadLine();

            if (usuarios.ContainsKey(userId))
            {
                Console.WriteLine($"Historial de {usuarios[userId].Nombre}:");
                foreach (var titulo in usuarios[userId].Historial)
                {
                    Console.WriteLine($"- {titulo}");
                }
            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }
        }
    }
}
