using StationMeteo.Metier;

namespace StationMeteo.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CapteurMeteo c = new CapteurMeteo("Capteur_Nord",12.5, -10);
            Console.WriteLine(c.Nom + " "+ c.Temperature+ " " +c.Humidite);
            Console.WriteLine($"{c.Nom} {c.Temperature} {c.Humidite}");
        }
    }
}
