using System.Globalization;

namespace Calculatrice;

public static class Calculateur
{
    public static decimal Calculer(decimal gauche, string operation, decimal droite)
    {
        return operation switch
        {
            "+" => gauche + droite,
            "-" => gauche - droite,
            "*" => gauche * droite,
            "/" => gauche / droite,
            "%" => gauche % droite,
            _ => throw new ArgumentException("Opération inconnue.", nameof(operation))
        };
    }

    public static bool EssayerLireNombre(string saisie, out decimal nombre)
    {
        // Le point et la virgule servent de séparateur décimal, jamais de séparateur de milliers.
        string texte = saisie.Trim().Replace(',', '.');
        return decimal.TryParse(
            texte,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out nombre);
    }

    public static string Formater(decimal nombre)
    {
        return nombre.ToString("0.############################", CultureInfo.GetCultureInfo("fr-FR"));
    }
}
