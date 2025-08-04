using System;
namespace ejerciciosDiagnosticos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Fibonacci
            Console.WriteLine("Ingrese la cantidad de numeros que desea para la serie fibonacci: ");
            int cantidad = int.Parse(Console.ReadLine());
            ImprimirPrimosFibonacci(cantidad);

            // Segundos a formato hora
            Console.WriteLine("Ingrese la cantidad de segundos que desea convertir a formato hora: ");
            int segundos = int.Parse(Console.ReadLine());
            Console.WriteLine(SegundosAFormatoHora(segundos));

            // Calcular premio de lotería (generado aleatorio)
            Console.WriteLine("Ingrese el número apostado (4 cifras): ");
            int numeroApostado = int.Parse(Console.ReadLine());
            int numeroGanador = Random.Shared.Next(1000, 10000);
            Console.WriteLine($"Número ganador: {numeroGanador}");

            // Calcular premio de lotería (con el numero ganador)
            //int numeroApostado = 1234;
            //int numeroGanador = 1234;

            int premio = CalcularPremio(numeroApostado, numeroGanador, 1000);
            Console.WriteLine($"Premio: ${premio}");

            new MessageManager().Run();
        }

        static void ImprimirPrimosFibonacci(int n)
        {
            int a = 0, b = 1;
            for (int i = 1; i <= n; i++)
            {
                if (EsPrimo(a))
                    Console.WriteLine(a);
                int temp = a + b;
                a = b;
                b = temp;
            }
        }

        static bool EsPrimo(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i * i <= num; i++)
                if (num % i == 0) return false;
            return true;
        }

        static string SegundosAFormatoHora(int segundos)
        {
            int horas = segundos / 3600;
            int minutos = (segundos % 3600) / 60;
            int segs = segundos % 60;
            return $"{horas:D2}:{minutos:D2}:{segs:D2}";
        }

        static int CalcularPremio(int numeroApostado, int numeroGanador, int montoApostado)
        {
            string apostado = numeroApostado.ToString("D4");
            string ganador = numeroGanador.ToString("D4");

            // 4 cifras en orden
            if (apostado == ganador)
                return 4500 * montoApostado;

            // 4 cifras en desorden
            char[] apostadoArr = apostado.ToCharArray();
            char[] ganadorArr = ganador.ToCharArray();
            Array.Sort(apostadoArr);
            Array.Sort(ganadorArr);
            if (new string(apostadoArr) == new string(ganadorArr))
                return 200 * montoApostado;

            // Últimas 3 cifras en orden
            if (apostado.Substring(1) == ganador.Substring(1))
                return 400 * montoApostado;

            // Últimas 2 cifras en orden
            if (apostado.Substring(2) == ganador.Substring(2))
                return 50 * montoApostado;

            // Última cifra
            if (apostado[3] == ganador[3])
                return 5 * montoApostado;

            // No ganó
            return 0;
        }
    }
}

// Clase abstracta
public abstract class AbstractSample
{
    private string message;

    public AbstractSample(string message)
    {
        this.message = message;
    }

    public abstract void PrintMessage(string msg);

    public virtual void InvertMessage(string msg)
    {
        char[] arr = msg.ToCharArray();
        Array.Reverse(arr);
        message = new string(arr);
        Console.WriteLine(message);
    }

    protected string GetMessage()
    {
        return message;
    }

    protected void SetMessage(string msg)
    {
        message = msg;
    }
}

// Clase que imprime un mensaje normal
public class NormalSample : AbstractSample
{
    public NormalSample(string message) : base(message) { }

    public override void PrintMessage(string msg)
    {
        SetMessage(msg);
        Console.WriteLine(GetMessage());
    }
}

// Imprime el mensaje con mayúsculas y minúsculas invertidas
public class InvertedCaseSample : AbstractSample
{
    public InvertedCaseSample(string message) : base(message) { }

    public override void PrintMessage(string msg)
    {
        SetMessage(msg);
        string swapped = "";
        foreach (char c in GetMessage())
        {
            swapped += char.IsUpper(c) ? char.ToLower(c) : char.ToUpper(c);
        }
        Console.WriteLine(swapped);
    }

    // Sobreescribe InvertMessage para invertir y cambiar mayúsculas/minúsculas
    public override void InvertMessage(string msg)
    {
        char[] arr = msg.ToCharArray();
        Array.Reverse(arr);
        string inverted = new string(arr);
        string swapped = "";
        foreach (char c in inverted)
        {
            swapped += char.IsUpper(c) ? char.ToLower(c) : char.ToUpper(c);
        }
        SetMessage(swapped);
        Console.WriteLine(GetMessage());
    }
}

// Clase que instancia y usa los métodos de AbstractSample
public class MessageManager
{
    public void Run()
    {
        AbstractSample normal = new NormalSample("Hola Mundo");
        AbstractSample inverted = new InvertedCaseSample("Hola Mundo");

        Console.WriteLine("NormalSample PrintMessage:");
        normal.PrintMessage("Hola Mundo");

        Console.WriteLine("InvertedCaseSample PrintMessage:");
        inverted.PrintMessage("Hola Mundo");

        Console.WriteLine("NormalSample InvertMessage:");
        normal.InvertMessage("Hola Mundo");

        Console.WriteLine("InvertedCaseSample InvertMessage:");
        inverted.InvertMessage("Hola Mundo");
    }
}
