using System;

class PacienteUCI
{
    // Propiedades protegidas
    private int frecuenciaCardiaca;
    private int presionSistolica;
    private string estado;
    private int ciclosNormales;

    // Constructor
    public PacienteUCI()
    {
        estado = "En observacion";
        ciclosNormales = 0;
    }

    // Método para actualizar signos vitales
    public void ActualizarSignos(int fc, int ps)
    {
        frecuenciaCardiaca = fc;
        presionSistolica = ps;

        EvaluarEstado();
    }

    // Método para evaluar el estado del paciente
    public void EvaluarEstado()
    {
        if (frecuenciaCardiaca > 120)
        {
            if (presionSistolica < 90)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n¡ALERTA DE SHOCK CARDIOGENICO!");
                Console.ResetColor();

                estado = "Critico";
                ciclosNormales = 0;
            }
        }
        else if (frecuenciaCardiaca < 50)
        {
            if (presionSistolica > 140)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n¡ALERTA DE BRADICARDIA HIPERTENSIVA!");
                Console.ResetColor();

                estado = "Critico";
                ciclosNormales = 0;
            }
        }
        else if (frecuenciaCardiaca >= 60 &&
                 frecuenciaCardiaca <= 100 &&
                 presionSistolica >= 90 &&
                 presionSistolica <= 120)
        {
            ciclosNormales++;

            Console.WriteLine($"\nCiclos normales consecutivos: {ciclosNormales}");

            if (ciclosNormales >= 4)
            {
                estado = "Estable";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Paciente ESTABLE");
                Console.ResetColor();
            }
        }
        else
        {
            ciclosNormales = 0;
            estado = "En observacion";
        }

        Console.WriteLine($"Estado actual: {estado}");
    }
}

class Program
{
    static void Main()
    {
        PacienteUCI paciente = new PacienteUCI();

        int opcion = 0;

        while (opcion != 2)
        {
            Console.WriteLine("\n=================================");
            Console.WriteLine(" MONITOR DE SIGNOS VITALES UCI ");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Actualizar signos vitales");
            Console.WriteLine("2. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:

                    Console.Write("Ingrese FC (Frecuencia Cardiaca): ");
                    int fc = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Ingrese PS (Presion Sistolica): ");
                    int ps = Convert.ToInt32(Console.ReadLine());

                    paciente.ActualizarSignos(fc, ps);

                    break;

                case 2:

                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:

                    Console.WriteLine("Opcion invalida.");
                    break;
            }
        }
    }
}