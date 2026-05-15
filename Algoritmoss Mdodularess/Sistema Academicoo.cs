using System;

class ProgramaAcademico
{
    //1.Declaracion vectores
    static string[] nombres = new string[25];
    static int[] codigos = new int[25];
    static double[] nota1 = new double[25];
    static double[] nota2 = new double[25];
    static double[] nota3 = new double[25];
    static double[] asistencias = new double[25];
    static int contadorEstudiantes = 0;

    //2.registro estudiantes
    public static void MenuSistemaAcademico()
    {
        int opcion;
        do
        {
            Console.WriteLine("\n--- MENU DATOS ACADEMICOS ---");
            Console.WriteLine("1. Registrar Estudiante");
            Console.WriteLine("2. Mostrar Listado y Definitivas");
            Console.WriteLine("3. Ver Estadísticas del Grupo");
            Console.WriteLine("4. Volver al Menú Principal");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: RegistrarDatos(); break;
                case 2: MostrarListado(); break;
                case 3: MostrarEstadisticas(); break;
            }
        } while (opcion != 4);
    }


    //3. Validación de cupos 
    static void RegistrarDatos()
    {
        if (contadorEstudiantes < 25)


        {
            Console.Write("Ingrese Código: ");
            codigos[contadorEstudiantes] = int.Parse(Console.ReadLine());
            Console.Write("Ingrese Nombre: ");
            nombres[contadorEstudiantes] = Console.ReadLine();

            // Uso de función para validar que la nota esté entre 0 y 5 
            nota1[contadorEstudiantes] = LeerNotaValidada("Ingrese Nota Parcial 1: ");
            nota2[contadorEstudiantes] = LeerNotaValidada("Ingrese Nota Parcial 2: ");
            nota3[contadorEstudiantes] = LeerNotaValidada("Ingrese Nota Parcial 3: ");

            Console.Write("Ingrese % de Asistencia: ");
            asistencias[contadorEstudiantes] = double.Parse(Console.ReadLine());

            contadorEstudiantes++;
            Console.WriteLine("¡Estudiante registrado con éxito!");
        }
        else
        {
            Console.WriteLine("Error: Se ha alcanzado el límite de 25 estudiantes.");
        }
    }

    // 3. Validación de notas 
    static double LeerNotaValidada(string mensaje)
    {
        double nota;
        do
        {
            Console.Write(mensaje);
            nota = double.Parse(Console.ReadLine());
            if (nota < 0.0 || nota > 5.0)
            {
                Console.WriteLine("¡ERROR! La nota debe estar entre 0,0 y 5,0");
            }
        } while (nota < 0.0 || nota > 5.0);
        return nota;
    }

    // 4. Funciones de cálculo 
    static double CalcularDefinitiva(int i)
    {
        return (nota1[i] + nota2[i] + nota3[i]) / 3;
    }

    static string ObtenerEstado(double definitiva)
    {
        if (definitiva >= 3.0) return "Aprobado";
        if (definitiva >= 2.0) return "Habilita";
        return "Reprueba";
    }

    // 5. la salida 
    static void MostrarListado()
    {
        Console.WriteLine("\nCÓDIGO\tNOMBRE\tDEFINITIVA\tESTADO");
        for (int i = 0; i < contadorEstudiantes; i++)
        {
            double def = CalcularDefinitiva(i);
            Console.WriteLine($"{codigos[i]}\t{nombres[i]}\t{def:F1}\t\t{ObtenerEstado(def)}");
        }
    }

    static void MostrarEstadisticas()
    {
        if (contadorEstudiantes == 0) return;

        double sumaTotal = 0;
        int mejorEst = 0;

        for (int i = 0; i < contadorEstudiantes; i++)
        {
            double def = CalcularDefinitiva(i);
            sumaTotal += def;
            if (def > CalcularDefinitiva(mejorEst)) mejorEst = i;
        }

        Console.WriteLine($"\nPromedio General: {(sumaTotal / contadorEstudiantes):F1}");
        Console.WriteLine($"Mejor Estudiante: {nombres[mejorEst]} con {CalcularDefinitiva(mejorEst):F1}");
    }
}