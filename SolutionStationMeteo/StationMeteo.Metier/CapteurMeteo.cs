using System.Xml.Linq;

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


        /// <summary>
        /// Propriété de l'attribut Nom 
        /// <execption>Ne peut pas être nul ou vide</execption>
        /// <exception>Ne doit pas contenir de chiffres</exception>
        /// </summary>
        public string Nom
        {
            get => _nom;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Ne peut pas être nul ou vide");
                }

                if (ContientDesChiffres(value))
                {
                    throw new ArgumentException("Ne doit pas contenir de chiffres");
                }
                _nom = value;
            }
        }

        /// <summary>
        ///  Propriété de l'attribut Temperature
        ///  bornée entre -60.0 et 60.0.
        /// </summary>
        public double Temperature
        {
            get => _temperature;
            private set
            {
                if (value < -60)
                {
                    value = -60;
                }

                if (value > 60)
                {
                    value = 60;
                }

                _temperature = value;
            }
        }

        /// <summary>
        ///  Propriété de l'attribut Humidite
        ///   <exception></exception>
        /// </summary>
        public int Humidite
        {
            get => _humidite;
            private set
            {
                if (value < 0|| value >100)
                {
                    throw new ArgumentOutOfRangeException("Doit être entre 0 et 100 %");
                }
                _humidite = value;
            }
        }



    }
}