using System.Text;

namespace Calculatrice;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var historique = new List<string>();
        decimal? dernierResultat = null;

        Console.WriteLine("Calculatrice");
        Console.WriteLine("Saisis r à la place d'un nombre pour reprendre le dernier résultat.");
        Console.WriteLine("Tu peux quitter à tout moment avec q.");

        while (true)
        {
            AfficherMenu();
            string? choix = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (choix is null or "q")
                break;

            if (choix == "h")
            {
                AfficherHistorique(historique);
                continue;
            }

            if (choix == "c")
            {
                historique.Clear();
                dernierResultat = null;
                Console.WriteLine("Historique et dernier résultat effacés.");
                continue;
            }

            if (choix is not ("+" or "-" or "*" or "/" or "%"))
            {
                Console.WriteLine("Choix inconnu. Utilise +, -, *, /, %, h, c ou q.");
                continue;
            }

            decimal? gauche = LireNombre("Premier nombre : ", dernierResultat);
            if (gauche is null)
                break;

            decimal? droite = LireNombre("Deuxième nombre : ", dernierResultat);
            if (droite is null)
                break;

            try
            {
                decimal resultat = Calculateur.Calculer(gauche.Value, choix, droite.Value);
                string calcul = $"{Calculateur.Formater(gauche.Value)} {choix} {Calculateur.Formater(droite.Value)} = {Calculateur.Formater(resultat)}";

                Console.WriteLine(calcul);
                historique.Add(calcul);
                dernierResultat = resultat;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Impossible de diviser par zéro ou de calculer un reste avec zéro.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Le résultat dépasse la capacité de la calculatrice. Essaie avec des nombres plus petits.");
            }
        }

        Console.WriteLine("À bientôt !");
    }

    private static void AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("+ Addition       - Soustraction       * Multiplication");
        Console.WriteLine("/ Division       % Reste de division");
        Console.WriteLine("h Historique     c Effacer la mémoire  q Quitter");
        Console.Write("Opération : ");
    }

    private static decimal? LireNombre(string message, decimal? dernierResultat)
    {
        while (true)
        {
            Console.Write(message);
            string? saisie = Console.ReadLine()?.Trim();

            if (saisie is null || saisie.Equals("q", StringComparison.OrdinalIgnoreCase))
                return null;

            if (saisie.Equals("r", StringComparison.OrdinalIgnoreCase))
            {
                if (dernierResultat.HasValue)
                {
                    Console.WriteLine($"Valeur reprise : {Calculateur.Formater(dernierResultat.Value)}");
                    return dernierResultat.Value;
                }

                Console.WriteLine("Aucun résultat en mémoire pour le moment.");
                continue;
            }

            if (Calculateur.EssayerLireNombre(saisie, out decimal nombre))
                return nombre;

            Console.WriteLine("Nombre invalide ou trop grand. Exemple : -12,5 ou 3.75.");
        }
    }

    private static void AfficherHistorique(List<string> historique)
    {
        if (historique.Count == 0)
        {
            Console.WriteLine("Aucun calcul dans l'historique.");
            return;
        }

        Console.WriteLine("Historique de la session :");
        for (int i = 0; i < historique.Count; i++)
            Console.WriteLine($"{i + 1}. {historique[i]}");
    }
}
