namespace StationMeteo.Metier
{
    /// <summary>
    ///Classe Metier pour l'app de la météo
    ///Avec les attributs nom, temperature et humidité.
    /// </summary>
    public class CapteurMeteo
    {
        private string _nom;
        private double _temperature;
        private int _humidite;



        /// <summary>
        /// Methode qui retourne true si la chaîne passée en 
        /// paramètre contient au moins un chiffre
        /// </summary>
        /// <param name="texte">le string passée en paramètre </param>
        /// <returns>true ou false</returns>
        private bool ContientDesChiffres(string texte)
        {
            foreach (var c in texte)
            {
                if (char.IsDigit(c))
                {
                    return true;
                }             
            }
            return false;

        }

    }
}