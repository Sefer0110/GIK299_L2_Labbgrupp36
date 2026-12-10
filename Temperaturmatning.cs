namespace GIK299_L2_Labbgrupp36;

public class Temperaturmatning
{
    // Array med maj-temperaturerna. Plats 0 är 1 maj, plats 30 är 31 maj.
    private int[] temperaturer;

    // Konstruktorn fyller arrayen när ett nytt objekt skapas.
    public Temperaturmatning()
    {
        // Vi valde fasta värden så att vi kan räkna fram rätt svar för hand.
        // Vissa temperaturer finns på flera dagar med flit, för att testa
        // när flera dagar delar högsta, lägsta eller vanligaste värde.
        temperaturer = new int[]
        {
            8, 10, 12, 9, 11, 14, 15, 13, 12, 10,
            16, 18, 17, 15, 14, 19, 21, 20, 18, 16,
            22, 21, 19, 17, 20, 22, 18, 15, 13, 8,
            12
        };
    }
    
    // User story 1: skriver ut temperaturen för varje dag i maj.
    public void SkrivUtAlla()
    {
        Console.WriteLine("Temperaturer i maj:");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            // i börjar på 0, men dagarna börjar på 1, därför i + 1
            Console.WriteLine($"  {i + 1} maj: {temperaturer[i]} grader");
        }
    }
    
    
    // User story 2: räknar ut medeltemperaturen för maj.
    public double BeraknaMedel()
    {
        int summa = 0;

        // Gå igenom alla temperaturer och lägg ihop dem
        for (int i = 0; i < temperaturer.Length; i++)
        {
            summa = summa + temperaturer[i];
        }

        // (double) behövs så att svaret får decimaler.
        return (double)summa / temperaturer.Length;
    }
    
    // User story 3: visar dagen/dagarna med högst temperatur.
    // Två loopar: först hitta högsta värdet, sen skriva ut alla dagar med det värdet.
    public void SkrivUtHogsta()
    {
        int hogsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > hogsta)
            {
                hogsta = temperaturer[i];
            }
        }

        Console.WriteLine($"Högsta temperatur: {hogsta} grader, uppmätt:");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
            {
                Console.WriteLine($"  {i + 1} maj");
            }
        }
    }
}