using System;

class Cafeteria
{
    static int MAX = 20;

    // Vectores
    static int[] codigos = new int[MAX];
    static string[] nombres = new string[MAX];
    static double[] precios = new double[MAX];
    static int[] cantidades = new int[MAX];
    static string[] categorias = new string[MAX];

    static int contadorProductos = 0;
    static double totalVendido = 0;

    public static void MenuCafeteria()
    {
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("===== CAFETERIA UNIVERSITARIA =====");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Realizar venta");
            Console.WriteLine("3. Actualizar inventario");
            Console.WriteLine("4. Mostrar productos agotados");
            Console.WriteLine("5. Mostrar total vendido del dia");
            Console.WriteLine("6. Mostrar productos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarProducto();
                    break;

                case 2:
                    RealizarVenta();
                    break;

                case 3:
                    ActualizarInventario();
                    break;

                case 4:
                    MostrarAgotados();
                    break;

                case 5:
                    MostrarTotalVendido();
                    break;

                case 6:
                    MostrarProductos();
                    break;

                case 0:
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opcion invalida");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 0);
    }

    // PROCEDIMIENTO REGISTRAR PRODUCTO
    static void RegistrarProducto()
    {
        if (contadorProductos >= MAX)
        {
            Console.WriteLine("Inventario lleno");
            return;
        }

        Console.Write("Codigo: ");
        codigos[contadorProductos] = Convert.ToInt32(Console.ReadLine());

        Console.Write("Nombre: ");
        nombres[contadorProductos] = Console.ReadLine();

        Console.Write("Precio: ");
        precios[contadorProductos] = Convert.ToDouble(Console.ReadLine());

        Console.Write("Cantidad disponible: ");
        cantidades[contadorProductos] = Convert.ToInt32(Console.ReadLine());

        Console.Write("Categoria (Bebidas/Panaderia/Snacks): ");
        categorias[contadorProductos] = Console.ReadLine();

        contadorProductos++;

        Console.WriteLine("Producto registrado correctamente");
    }

    // FUNCION BUSCAR PRODUCTO
    static int BuscarProducto(int codigo)
    {
        for (int i = 0; i < contadorProductos; i++)
        {
            if (codigos[i] == codigo)
            {
                return i;
            }
        }

        return -1;
    }

    // PROCEDIMIENTO REALIZAR VENTA
    static void RealizarVenta()
    {
        Console.Write("Ingrese codigo del producto: ");
        int codigo = Convert.ToInt32(Console.ReadLine());

        int posicion = BuscarProducto(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado");
            return;
        }

        Console.Write("Cantidad a vender: ");
        int cantidadVenta = Convert.ToInt32(Console.ReadLine());

        // VALIDACION DE STOCK
        if (cantidadVenta > cantidades[posicion])
        {
            Console.WriteLine("No hay suficiente stock");
            return;
        }

        double subtotal = cantidadVenta * precios[posicion];

        cantidades[posicion] -= cantidadVenta;

        totalVendido += subtotal;

        Console.WriteLine("Venta realizada correctamente");
        Console.WriteLine("Total venta: $" + subtotal);
    }

    // PROCEDIMIENTO ACTUALIZAR INVENTARIO
    static void ActualizarInventario()
    {
        Console.Write("Ingrese codigo del producto: ");
        int codigo = Convert.ToInt32(Console.ReadLine());

        int posicion = BuscarProducto(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado");
            return;
        }

        Console.Write("Nueva cantidad: ");
        cantidades[posicion] = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Inventario actualizado");
    }

    // PROCEDIMIENTO MOSTRAR AGOTADOS
    static void MostrarAgotados()
    {
        bool hayAgotados = false;

        Console.WriteLine("=== PRODUCTOS AGOTADOS ===");

        for (int i = 0; i < contadorProductos; i++)
        {
            if (cantidades[i] == 0)
            {
                Console.WriteLine(nombres[i]);
                hayAgotados = true;
            }
        }

        if (!hayAgotados)
        {
            Console.WriteLine("No hay productos agotados");
        }
    }

    // PROCEDIMIENTO MOSTRAR TOTAL VENDIDO
    static void MostrarTotalVendido()
    {
        Console.WriteLine("Total vendido del dia: $" + totalVendido);
    }

    // PROCEDIMIENTO MOSTRAR PRODUCTOS
    static void MostrarProductos()
    {
        Console.WriteLine("=== LISTA DE PRODUCTOS ===");

        for (int i = 0; i < contadorProductos; i++)
        {
            Console.WriteLine(
                "Codigo: " + codigos[i] +
                " | Nombre: " + nombres[i] +
                " | Precio: $" + precios[i] +
                " | Cantidad: " + cantidades[i] +
                " | Categoria: " + categorias[i]
            );
        }
    }
}
