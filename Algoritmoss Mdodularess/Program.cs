class Menu
{
    static void Main(string[] args)
    {
        int opciones;

        do
        {
            Console.WriteLine("\n===== MENU PRINCIPAL =====");
            Console.WriteLine("1. Sistema IPS");
            Console.WriteLine("2. Menu cafeteria");
            Console.WriteLine("3. Sistema Academico");
            Console.WriteLine("4. Salir");

            Console.Write("Seleccione una opcion: ");
            opciones = int.Parse(Console.ReadLine());

            switch (opciones)
            {
                case 1:
                    SistemaIPS.Menu();
                    break;
                case 2:
                    Cafeteria.MenuCafeteria();
                    break;
                case 3:
                        ProgramaAcademico.MenuSistemaAcademico();
                        break;
                    case 4:
                        Console.WriteLine("Programa finalizado.");
                        break;


                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                    }

        } while (opciones != 4);
    }
}

