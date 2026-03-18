using System.Collections.Generic;

class Program
{
    static List<string> carrito = new List<string>();

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("=== BIENVENIDO AL SUPER SELECTUNICAES ===");
            Console.WriteLine("1. Iniciar sesión como Administrador");
            Console.WriteLine("2. Iniciar sesión como Comprador");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    LoginAdmin();
                    break;
                case 2:
                    MenuComprador();
                    break;
            }

        } while (opcion != 3);
    }

    // LOGIN ADMIN
    static void LoginAdmin()
    {
        Console.Clear();
        Console.WriteLine("=== LOGIN ADMINISTRADOR ===");

        Console.Write("Usuario: ");
        string user = Console.ReadLine();

        Console.Write("Contraseña: ");
        string pass = Console.ReadLine();

        if (user == "admin" && pass == "1234")
        {
            MenuAdmin();
        }
        else
        {
            Console.WriteLine("Credenciales incorrectas...");
            Console.ReadKey();
        }
    }

    // MENÚ ADMIN
    static void MenuAdmin()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ ADMINISTRADOR ===");
            Console.WriteLine("1. Ver productos disponibles");
            Console.WriteLine("2. Regresar");
            Console.Write("Seleccione: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    MostrarProductos();
                    break;
            }

        } while (opcion != 2);
    }

    // MENÚ COMPRADOR
    static void MenuComprador()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("= MENÚ COMPRADOR =");
            Console.WriteLine("1. Ver productos");
            Console.WriteLine("2. Agregar al carrito");
            Console.WriteLine("3. Eliminar del carrito");
            Console.WriteLine("4. Ver carrito");
            Console.WriteLine("5. Regresar");
            Console.Write("Seleccione: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    MostrarProductos();
                    break;
                case 2:
                    AgregarCarrito();
                    break;
                case 3:
                    EliminarCarrito();
                    break;
                case 4:
                    VerCarrito();
                    break;
            }

        } while (opcion != 5);
    }

    // PRODUCTOS
    static List<string> productos = new List<string>()
{
    "Pan",
    "Leche",
    "Huevos",
    "Arroz",
    "Frijoles"
    "Aceite",
    "Crema",
}

    // AGREGAR AL CARRITO
    static void MostrarProductos()
    {
        Console.Clear();
        Console.WriteLine("=== PRODUCTOS DISPONIBLES ===");

        for (int i = 0; i < productos.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + productos[i]);
        }

        Console.ReadKey();
    }

    // ELIMINAR DEL CARRITO
    static void EliminarCarrito()
    {
        Console.Clear();
        Console.WriteLine("=== ELIMINAR PRODUCTO ===");

        if (carrito.Count == 0)
        {
            Console.WriteLine("El carrito está vacío.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < carrito.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + carrito[i]);
        }

        Console.Write("Seleccione el número del producto a eliminar: ");

        if (int.TryParse(Console.ReadLine(), out int opcion))
        {
            if (opcion >= 1 && opcion <= carrito.Count)
            {
                carrito.RemoveAt(opcion - 1);
                Console.WriteLine("Producto eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Número fuera de rango.");
            }
        }
        else
        {
            Console.WriteLine("Solo se permiten números.");
        }

        Console.ReadKey();
    }

    // VER CARRITO
    static void VerCarrito()
    {
        Console.Clear();
        Console.WriteLine("=== CARRITO ===");

        if (carrito.Count == 0)
        {
            Console.WriteLine("El carrito está vacío.");
        }
        else
        {
            foreach (var item in carrito)
            {
                Console.WriteLine("- " + item);
            }
        }

        Console.ReadKey();
    }
}