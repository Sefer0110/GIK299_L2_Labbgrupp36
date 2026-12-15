namespace GIK299_L2_Labbgrupp36;

class Program
{
    static void Main(string[] args)
    {
        // Skapar objektet maj. Konstruktorn laddar in temperaturerna direkt.
        Temperaturmatning maj = new Temperaturmatning();

        // Kör analyserna genom att använda objektets metoder
        maj.SkrivUtAlla();
        Console.WriteLine($"Medeltemperatur: {maj.BeraknaMedel():F1} grader");
        maj.SkrivUtHogsta();
        maj.SkrivUtLagsta();
        Console.WriteLine($"Median: {maj.BeraknaMedian():F1} grader");
        // User story 6: användaren väljer sorteringsordning.
        Console.WriteLine("1. Stigande ordning");
        Console.WriteLine("2. Fallande ordning");

        string val = Console.ReadLine() ?? "";

        if (val == "1")
        {
            maj.SorteraTemperaturer(true);
        }
        else if (val == "2")
        {
            maj.SorteraTemperaturer(false);
        }
        else
        {
            Console.WriteLine("Ogiltigt val.");
        }
        // User story 7: användaren anger ett tröskelvärde.
        Console.WriteLine("Ange en temperatur att filtrera över:");

        if (int.TryParse(Console.ReadLine(), out int grans))
        {
            maj.FiltreraTemperaturer(grans);
        }
        else
        {
            Console.WriteLine("Ogiltig temperatur.");
        }
    }
}