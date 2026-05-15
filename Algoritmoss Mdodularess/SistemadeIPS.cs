using System;

class SistemaIPS
{
    // Variables
    static string[] documentos = new string[30];
    static string[] nombres = new string[30];
    static int[] edades = new int[30];
    static string[] tipos = new string[30];
    static int[] prioridades = new int[30];
    static int contador = 0;

    // Menú IPS
    public static void Menu()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n===== SISTEMA IPS =====");
            Console.WriteLine("1. Registrar Paciente");
            Console.WriteLine("2. Mostrar Pacientes");
            Console.WriteLine("3. Buscar Paciente");
            Console.WriteLine("4. Cantidad por Tipo");
            Console.WriteLine("5. Mayor Prioridad");
            Console.WriteLine("6. Volver");

            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Registrar();
                    break;
                case 2:
                    Mostrar();
                    break;
                case 3:
                    Buscar();
                    break;
                case 4:
                    CantidadTipos();
                    break;
                case 5:
                    MayorPrioridad();
                    break;
            }
        } while (opcion != 6);

    }
    // Registrar pacientes
    static void Registrar()
    {
        if (contador < 30)
        {
            Console.Write("\nDocumento: ");
            documentos[contador] = Console.ReadLine();
            Console.Write("Nombre: ");
            nombres[contador] = Console.ReadLine();
            Console.Write("Edad: ");
            edades[contador] = int.Parse(Console.ReadLine());

            Console.WriteLine("Tipo de la Urgencia");
            Console.WriteLine("1. Urgencias");
            Console.WriteLine("2. Consulta General");
            Console.WriteLine("3. Prioritaria");
            Console.Write("Seleccione tipo: ");
            int opTipo = int.Parse(Console.ReadLine());
            switch (opTipo)
            {
                case 1:
                    tipos[contador] = "Urgencias";
                    break;
                case 2:
                    tipos[contador] = "Consulta";
                    break;
                case 3:
                    tipos[contador] = "Prioritaria";
                    break;
            }

            do
            {
                Console.Write("Nivel prioridad (1-5): ");
                prioridades[contador] =
                    int.Parse(Console.ReadLine());
            } while (prioridades[contador] < 1 ||
                     prioridades[contador] > 5);
            contador++;
            Console.WriteLine("Paciente registrado.");
        }
        else
        {
            Console.WriteLine("No hay cupos disponibles.");
        }

    }
    // Mostrar pacientes
    static void Mostrar()
    {
        Console.WriteLine("\nDOCUMENTO - NOMBRE - EDAD - TIPO - PRIORIDAD");

        for (int i = 0; i < contador; i++)
        {
            Console.WriteLine(documentos[i] + " - " + nombres[i] + " - " + edades[i] + " - " + tipos[i] + " - " + prioridades[i]);
        }
    }

    // Buscar paciente
    static void Buscar()
    {
        Console.Write("\nDocumento a buscar: ");
        string buscar = Console.ReadLine();
        bool encontrado = false;

        for (int i = 0; i < contador; i++)
        {
            if (documentos[i] == buscar)
            {
                Console.WriteLine("\nPACIENTE ENCONTRADO");
                Console.WriteLine("Nombre: " + nombres[i]);
                Console.WriteLine("Edad: " + edades[i]);
                Console.WriteLine("Tipo: " + tipos[i]);
                Console.WriteLine("Prioridad: " + prioridades[i]);
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("El paciente no fue encontrado.");
        }
    }

    // Cantidad por tipo de la cita
    static void CantidadTipos()
    {
        int urgencias = 0;
        int consulta = 0;
        int prioritaria = 0;

        for (int i = 0; i < contador; i++)
        {
            if (tipos[i] == "Urgencias")
            {
                urgencias++;
            }
            else if (tipos[i] == "Consulta")
            {
                consulta++;
            }
            else if (tipos[i] == "Prioritaria")
            {
                prioritaria++;
            }
        }

        Console.WriteLine("\nUrgencias: " + urgencias);
        Console.WriteLine("Consulta: " + consulta);
        Console.WriteLine("Prioritaria: " + prioritaria);
    }

    // Pacientes con mayor prioridad
    static void MayorPrioridad()
    {
        int pacienteMayorPrioridad = 0;

        for (int i = 1; i < contador; i++)
        {
            if (prioridades[i] < prioridades[pacienteMayorPrioridad])
            {
                pacienteMayorPrioridad = i;
            }
        }

        Console.WriteLine("\nPACIENTE CON MAYOR PRIORIDAD");

        Console.WriteLine("Documento: " + documentos[pacienteMayorPrioridad]);
        Console.WriteLine("Nombre: " + nombres[pacienteMayorPrioridad]);
        Console.WriteLine("Edad: " + edades[pacienteMayorPrioridad]);
        Console.WriteLine("Tipo: " + tipos[pacienteMayorPrioridad]);
        Console.WriteLine("Prioridad: " + prioridades[pacienteMayorPrioridad]);
    }
}