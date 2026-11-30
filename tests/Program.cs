using System.Globalization;
using Calculatrice;

int verifications = 0;

VerifierEgalite(5m, Calculateur.Calculer(2m, "+", 3m), "addition");
VerifierEgalite(-7m, Calculateur.Calculer(-2m, "-", 5m), "soustraction négative");
VerifierEgalite(10m, Calculateur.Calculer(2.5m, "*", 4m), "multiplication décimale");
VerifierEgalite(2.5m, Calculateur.Calculer(5m, "/", 2m), "division décimale");
VerifierEgalite(0.3m, Calculateur.Calculer(0.1m, "+", 0.2m), "précision décimale");
VerifierEgalite(0m, Calculateur.Calculer(0m, "/", 5m), "numérateur nul");
VerifierEgalite(1m, Calculateur.Calculer(10m, "%", 3m), "reste de division");
VerifierEgalite(-1m, Calculateur.Calculer(-10m, "%", 3m), "reste négatif");
VerifierEgalite(0.5m, Calculateur.Calculer(5.5m, "%", 2.5m), "reste décimal");

VerifierException<DivideByZeroException>(() => Calculateur.Calculer(4m, "/", 0m), "division par zéro");
VerifierException<DivideByZeroException>(() => Calculateur.Calculer(4m, "%", 0m), "reste avec zéro");
VerifierException<OverflowException>(() => Calculateur.Calculer(decimal.MaxValue, "+", 1m), "dépassement en addition");
VerifierException<OverflowException>(() => Calculateur.Calculer(decimal.MinValue, "-", 1m), "dépassement en soustraction");
VerifierException<OverflowException>(() => Calculateur.Calculer(decimal.MaxValue, "*", 2m), "dépassement en multiplication");
VerifierException<OverflowException>(() => Calculateur.Calculer(decimal.MaxValue, "/", 0.1m), "dépassement en division");
VerifierException<ArgumentException>(() => Calculateur.Calculer(1m, "?", 2m), "opération inconnue");

// La saisie doit fonctionner de la même façon quelle que soit la langue de l'ordinateur.
foreach (string culture in new[] { "fr-FR", "en-US", "de-DE" })
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

    foreach (var (saisie, attendu) in new (string, decimal)[]
    {
        ("12,5", 12.5m), ("12.5", 12.5m), ("  -3,75  ", -3.75m),
        ("+8", 8m), ("0", 0m), (".5", 0.5m),
        ("79228162514264337593543950335", decimal.MaxValue),
        ("-79228162514264337593543950335", decimal.MinValue),
        ("0,0000000000000000000000000001", 0.0000000000000000000000000001m)
    })
    {
        Verifier(Calculateur.EssayerLireNombre(saisie, out decimal nombre), $"saisie acceptée : {saisie} ({culture})");
        VerifierEgalite(attendu, nombre, $"valeur lue : {saisie} ({culture})");
    }

    foreach (string saisie in new[] { "", " ", "abc", "NaN", "Infinity", "1,2.3", "1 000", "1.234.567", "--2", "2-", "1e3", "79228162514264337593543950336" })
        Verifier(!Calculateur.EssayerLireNombre(saisie, out _), $"saisie refusée : {saisie} ({culture})");

    Verifier(Calculateur.Formater(12.500m) == "12,5", $"affichage sans zéros superflus ({culture})");
    Verifier(Calculateur.Formater(0m) == "0", $"affichage de zéro ({culture})");
    Verifier(Calculateur.Formater(-0.25m) == "-0,25", $"affichage négatif ({culture})");
    Verifier(Calculateur.Formater(0.0000000000000000000000000001m) == "0,0000000000000000000000000001", $"affichage petit nombre ({culture})");
    Verifier(Calculateur.Formater(decimal.MaxValue) == "79228162514264337593543950335", $"affichage grand nombre ({culture})");
}

Console.WriteLine($"{verifications} vérifications réussies.");

void Verifier(bool condition, string nom)
{
    if (!condition)
        throw new InvalidOperationException($"Échec : {nom}");

    verifications++;
}

void VerifierEgalite(decimal attendu, decimal obtenu, string nom)
{
    Verifier(attendu == obtenu, $"{nom} : attendu {attendu}, obtenu {obtenu}");
}

void VerifierException<T>(Action action, string nom) where T : Exception
{
    try
    {
        action();
    }
    catch (T)
    {
        verifications++;
        return;
    }

    throw new InvalidOperationException($"Échec : {nom}, exception {typeof(T).Name} attendue.");
}
