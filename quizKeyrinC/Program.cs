using System;

class ProgramaPrincipal
{
    // metodo que calcula los salarios usando un arreglo de tasas
    public static (double salarioOrdinario, double aumento, double salarioBruto, double deduccionCCSS, double salarioNeto)
        CalcularSalario(double horas, double precioHora, int tipoEmpleado, double[] tasaAumento)
    {
        double salarioOrdinario = horas * precioHora;                 // salario base
        double aumento = salarioOrdinario * tasaAumento[tipoEmpleado]; // aumento según tipo
        double salarioBruto = salarioOrdinario + aumento;              // suma del aumento
        double deduccionCCSS = salarioBruto * 0.0917;                  // deducción CCSS
        double salarioNeto = salarioBruto - deduccionCCSS;             // salario final
        return (salarioOrdinario, aumento, salarioBruto, deduccionCCSS, salarioNeto);
    }

    // metodo para registrar un empleado en los arreglos
    public static void RegistrarEmpleado(
        string[] cedulas, string[] nombres, int[] tipos,
        double[] horas, double[] preciosHora, double[] salariosNetos,
        int[] counts, double[] acum, double[] tasaAumento,
        ref int indice)
    {
        Console.WriteLine("\n=== Registro de Empleado ===");

        // lectura y almacenar de cédula
        Console.Write("Digite la cédula: ");
        cedulas[indice] = Console.ReadLine();

        // lectura y almacenar de nombre
        Console.Write("Digite el nombre del empleado: ");
        nombres[indice] = Console.ReadLine();

        //calculo del tipo
        int tipoEmpleado;
        while (true)
        {
            Console.Write("Digite el tipo de empleado (1-Operario, 2-Técnico, 3-Profesional): ");
            if (int.TryParse(Console.ReadLine(), out tipoEmpleado) && tipoEmpleado >= 1 && tipoEmpleado <= 3)
                break;
            Console.WriteLine("Entrada inválida. Ingrese 1, 2 o 3.");
        }
        tipos[indice] = tipoEmpleado;

        // calculo de horas
        double horasTrab;
        while (true)
        {
            Console.Write("Digite la cantidad de horas laboradas: ");
            if (double.TryParse(Console.ReadLine(), out horasTrab) && horasTrab >= 0)
                break;
            Console.WriteLine("Entrada inválida. Ingrese un número válido (>= 0).");
        }
        horas[indice] = horasTrab;

        // calculo del precio por hora
        double precioHora;
        while (true)
        {
            Console.Write("Digite el precio por hora: ");
            if (double.TryParse(Console.ReadLine(), out precioHora) && precioHora >= 0)
                break;
            Console.WriteLine("Entrada inválida. Ingrese un número válido (>= 0).");
        }
        preciosHora[indice] = precioHora;

        // calcula del salario usando el metodo
        var (_, _, _, _, salarioNeto) = CalcularSalario(horasTrab, precioHora, tipoEmpleado, tasaAumento);
        salariosNetos[indice] = salarioNeto;

        // actualiza las estadisticas
        counts[tipoEmpleado]++;
        acum[tipoEmpleado] += salarioNeto;

        Console.WriteLine($"\nEmpleado registrado exitosamente.");

        //  pasa al siguiente indice del arreglo
        indice++;
    }

    // muestra estadisticas recorriendo los arreglos de acumuladores y contadores
    public static void MostrarEstadisticas(int[] counts, double[] acum)
    {
        Console.WriteLine("\n=== ESTADÍSTICAS ===");
        string[] nombresTipo = { "N/A", "Operarios", "Técnicos", "Profesionales" };

        for (int i = 1; i <= 3; i++)
        {
            int cantidad = counts[i];
            double total = acum[i];
            double promedio = (cantidad > 0) ? total / cantidad : 0;

            Console.WriteLine($"{i}) Tipo: {nombresTipo[i]}");
            Console.WriteLine($"   Cantidad de empleados: {cantidad}");
            Console.WriteLine($"   Acumulado salario neto: {total}");
            Console.WriteLine($"   Promedio salario neto: {promedio}\n");
        }
    }

    // muestra todos los empleados registrados hasta el momento
    public static void MostrarEmpleados(string[] cedulas, string[] nombres, int[] tipos, double[] salariosNetos, int cantidad)
    {
        Console.WriteLine("\n=== LISTA DE EMPLEADOS ===");
        string[] nombresTipo = { "N/A", "Operario", "Técnico", "Profesional" };

        if (cantidad == 0)
        {
            Console.WriteLine("No hay empleados registrados aún.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"Cédula: {cedulas[i]} | Nombre: {nombres[i]} | Tipo: {nombresTipo[tipos[i]]} | Salario Neto: {salariosNetos[i]}");
        }
    }

    // MAIN del programa
    static void Main()
    {
        const int MAX = 10; // capacidad max de empleados

        // arreglos para almacenar la informacion
        string[] cedulas = new string[MAX];
        string[] nombres = new string[MAX];
        int[] tipos = new int[MAX];
        double[] horas = new double[MAX];
        double[] preciosHora = new double[MAX];
        double[] salariosNetos = new double[MAX];

        // arreglos para estadisticas (índices 1 a 3)
        int[] counts = new int[4];
        double[] acum = new double[4];
        double[] tasaAumento = { 0.0, 0.15, 0.10, 0.05 }; // % por tipo de empleado

        int indice = 0; //controla la posicion en los arreglos
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Registrar empleado");
            Console.WriteLine("2. Ver estadísticas finales");
            Console.WriteLine("3. Listar empleados registrados");
            Console.WriteLine("4. Salir");
            Console.WriteLine("======================");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida. Presione una tecla para continuar...");
                Console.ReadKey();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    if (indice < MAX)
                    {
                        RegistrarEmpleado(cedulas, nombres, tipos, horas, preciosHora, salariosNetos,
                                          counts, acum, tasaAumento, ref indice);
                    }
                    else
                    {
                        Console.WriteLine("Capacidad máxima alcanzada. No se pueden registrar más empleados.");
                    }
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                    break;

                case 2:
                    MostrarEstadisticas(counts, acum);
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                    break;

                case 3:
                    MostrarEmpleados(cedulas, nombres, tipos, salariosNetos, indice);
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 4);
    }
}
