using System;

class Program
{
    const int cantidadEstudiantes = 50;
    static string[] carnetAlumno = new string [cantidadEstudiantes];
    static string[] nombreAlumno = new string[cantidadEstudiantes];
    static string[] facultad = new string[cantidadEstudiantes];
    static string[] carrera = new string[cantidadEstudiantes];
    static int total = 0;
static void Main(string[] args)
    {
        int opcion = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("  SISTEMA DE CONTROL ACADÉMICO UNICAES ");
            Console.WriteLine("menu");
            Console.WriteLine("1. Registrar estudiante");
            Console.WriteLine("2. Mostrar estudiantes");
            Console.WriteLine("3. Buscar estudiante");
            Console.WriteLine("4. Modificar notas y asistencia");
            Console.WriteLine("5. Eliminar estudiante");
            Console.WriteLine("6. Reportes y estadísticas");
            Console.WriteLine("7. Salir");
            Console.Write("\nSeleccione una opción:");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1: RegistrarEstudiantes(); break;
                case 2: MostrarEstudiantes(); break;
                case 3: BuscarEstudiantes(); break;
                case 4: ModificarEstudiantes(); break;
                case 5: EliminarEstudiantes(); break;
                case 6: ReporteEstudiantes(); break;
                case 7: Console.WriteLine("\n¡Hasta luego!"); break;
                default: Console.WriteLine("\nOpción no válida."); break;
            }

            if (opcion != 7)
            {
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }

        } while (opcion != 7);
    }
    static double[] nota1 = new double[cantidadEstudiantes];
    static double[] nota2 = new double[cantidadEstudiantes];
    static double[] nota3 = new double[cantidadEstudiantes];
    static double[] asistencia = new double[cantidadEstudiantes];

    static void RegistrarEstudiantes()
    {
        if (total >= cantidadEstudiantes)
        {
            Console.WriteLine("\nYa se alcanzó el límite de 50 estudiantes.");
            return;
        }

        Console.WriteLine("\n--- NUEVO REGISTRO ---");

        Console.Write("Carnet: ");
        carnetAlumno[total] = Console.ReadLine();

        Console.Write("Nombre completo: ");
        nombreAlumno[total] = Console.ReadLine();

        Console.Write("Facultad: ");
        facultad[total] = Console.ReadLine();

        Console.Write("Carrera: ");
        carrera[total] = Console.ReadLine();

        Console.Write("Nota 1: ");
        double.TryParse(Console.ReadLine(), out nota1[total]);

        Console.Write("Nota 2: ");
        double.TryParse(Console.ReadLine(), out nota2[total]);

        Console.Write("Nota 3: ");
        double.TryParse(Console.ReadLine(), out nota3[total]);

        Console.Write("Asistencia: ");
        double.TryParse(Console.ReadLine(), out asistencia[total]);

        total++;
        Console.WriteLine("\n¡Estudiante guardado exitosamente!");
    }
    static void MostrarEstudiantes()
    {
        if (total == 0)
        {
            Console.WriteLine("\nNo hay estudiantes registrados.");
            return;
        }

        Console.WriteLine("\n--- LISTA DE ESTUDIANTES ---");
        for (int i = 0; i < total; i++)
        {
            double prom = (nota1[i] + nota2[i] + nota3[i]) / 3.0;

            Console.WriteLine($"\n[{i + 1}] Carnet: {carnetAlumno[i]} | Nombre: {nombreAlumno[i]}");
            Console.WriteLine($" Facultad: {facultad[i]} | Carrera: {carrera[i]}");
            Console.WriteLine($" Notas: {nota1[i]}, {nota2[i]}, {nota3[i]} | Promedio: {prom:F2}");
            Console.WriteLine($" Asistencia: {asistencia[i]}%");
        }
    }
    static void BuscarEstudiantes()
    {
        Console.Write("\nIngrese el carnet a buscar: ");
        string busqueda = Console.ReadLine();
        int pos = BuscarIndice(busqueda);

        if (pos != -1)
        {
            double prom = (nota1[pos] + nota2[pos] + nota3[pos]) / 3.0;
            Console.WriteLine($"\nEncontrado: {nombreAlumno[pos]} ({carrera[pos]})");
            Console.WriteLine($"Notas: {nota1[pos]}, {nota2[pos]}, {nota3[pos]} | Promedio: {prom:F2}");
            Console.WriteLine($"Asistencia: {asistencia[pos]}%");
        }
        else
        {
            Console.WriteLine("\nEstudiante no encontrado.");
        }
    }
    static void ModificarEstudiantes()
    {
        Console.Write("\nIngrese el carnet del alumno a modificar: ");
        string busqueda = Console.ReadLine();
        int pos = BuscarIndice(busqueda);

        if (pos != -1)
        {
            Console.WriteLine($"\nModificando notas para: {nombreAlumno[pos]}");

            Console.Write("Nueva Nota 1: ");
            double.TryParse(Console.ReadLine(), out nota1[pos]);

            Console.Write("Nueva Nota 2: ");
            double.TryParse(Console.ReadLine(), out nota2[pos]);

            Console.Write("Nueva Nota 3: ");
            double.TryParse(Console.ReadLine(), out nota3[pos]);

            Console.Write("Nueva Asistencia (%): ");
            double.TryParse(Console.ReadLine(), out asistencia[pos]);

            Console.WriteLine("\n¡Datos actualizados!");
        }
        else
        {
            Console.WriteLine("\nEstudiante no encontrado.");
        }
    }
    static void EliminarEstudiantes()
    {
        Console.Write("\nIngrese el carnet del alumno a eliminar: ");
        string busqueda = Console.ReadLine();
        int pos = BuscarIndice(busqueda);

        if (pos != -1)
        {
            for (int i = pos; i < total - 1; i++)
            {
                carnetAlumno[i] = carnetAlumno[i + 1];
                nombreAlumno[i] = nombreAlumno[i + 1];
                facultad[i] = facultad[i + 1];
                carrera[i] = carrera[i + 1];
                nota1[i] = nota1[i + 1];
                nota2[i] = nota2[i + 1];
                nota3[i] = nota3[i + 1];
                asistencia[i] = asistencia[i + 1];
            }

            total--; 
            Console.WriteLine("\n¡Estudiante eliminado correctamente!");
        }
        else
        {
            Console.WriteLine("\nEstudiante no encontrado.");
        }
    }

    static void ReporteEstudiantes()
    {
        if (total == 0)
        {
            Console.WriteLine("\nNo hay datos para generar estadísticas.");
            return;
        }

        double sumaPromedios = 0;
        int aprobados = 0;
        int reprobados = 0;

        for (int i = 0; i < total; i++)
        {
            double prom = (nota1[i] + nota2[i] + nota3[i]) / 3.0;
            sumaPromedios += prom;

            if (prom >= 6.0 && asistencia[i] >= 75)
            {
                aprobados++;
            }
            else
            {
                reprobados++;
            }
        }

        double promGeneral = sumaPromedios / total;
        double porcAprobados = (aprobados * 100.0) / total;
        double porcReprobados = (reprobados * 100.0) / total;

        Console.WriteLine("\n--- REPORTES Y ESTADÍSTICAS ---");
        Console.WriteLine($"Promedio General de la Facultad/Carrera: {promGeneral:F2}");
        Console.WriteLine($"Aprobados: {aprobados} ({porcAprobados:F1}%)");
        Console.WriteLine($"Reprobados: {reprobados} ({porcReprobados:F1}%)");
    }
    static int BuscarIndice(string carnetBuscado)
    {
        for (int i = 0; i < total; i++)
        {
            if (carnetAlumno[i] == carnetBuscado)
            {
                return i;
            }
        }
        return -1; 
    }
}
