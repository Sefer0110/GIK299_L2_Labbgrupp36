namespace GIK299_L2_Labbgrupp36;

class Program
{
    static void Main(string[] args)
    {
        // Skapa ett objekt av vår klass. Konstruktorn fyller då arrayen.
        Temperaturmatning maj = new Temperaturmatning();

        // Anropa metoden via objektet
        maj.SkrivUtAlla();
        Console.WriteLine($"Medeltemperatur: {maj.BeraknaMedel():F1} grader");
    }
}