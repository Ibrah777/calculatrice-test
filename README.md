# Calculatrice C#

Une calculatrice en console, en français. Elle prend en charge les nombres négatifs et décimaux, garde l'historique de la session et permet de reprendre le dernier résultat.

## Lancer le projet

Installer le [SDK .NET 10](https://dotnet.microsoft.com/fr-fr/download/dotnet/10.0), puis ouvrir un terminal :

```bash
git clone https://github.com/Ibrah777/calculatrice-test.git
cd calculatrice-test
dotnet run --project src
```

Si le projet a été téléchargé en ZIP, le décompresser et lancer `dotnet run --project src` depuis son dossier.

Le projet fonctionne sous Windows, Linux et macOS. Dans Visual Studio, ouvrir `Calculatrice.sln` et choisir `Calculatrice` comme projet de démarrage.

## Utilisation

Choisir une opération, puis saisir les deux nombres.

| Commande | Action |
| --- | --- |
| `+` | Addition |
| `-` | Soustraction |
| `*` | Multiplication |
| `/` | Division |
| `%` | Reste de division, par exemple `10 % 3 = 1` |
| `h` | Afficher l'historique |
| `c` | Effacer l'historique et le dernier résultat |
| `q` | Quitter, y compris pendant la saisie d'un nombre |

Les nombres peuvent s'écrire avec une virgule ou un point : `12,5` et `12.5` donnent la même valeur. Pour réutiliser le dernier résultat, saisir `r` à la place d'un des deux nombres.

Exemple :

```text
Opération : +
Premier nombre : 12,5
Deuxième nombre : 7.5
12,5 + 7,5 = 20

Opération : *
Premier nombre : r
Valeur reprise : 20
Deuxième nombre : 3
20 * 3 = 60
```

Une saisie incorrecte est redemandée. Une division par zéro ou un résultat trop grand affiche un message sans fermer le programme ni remplacer le dernier résultat.

Les calculs utilisent `decimal` : `0,1 + 0,2` donne `0,3`. La précision reste limitée à celle de ce type, environ 28 à 29 chiffres significatifs ; les divisions non exactes sont arrondies. La notation scientifique et les séparateurs de milliers ne sont pas acceptés. L'historique reste en mémoire et disparaît à la fermeture.

## Code et vérifications

- `src/Program.cs` : menu, saisie et historique.
- `src/Calculateur.cs` : opérations et conversion des nombres.
- `tests/Program.cs` : vérifications des calculs, des erreurs et de la saisie dans plusieurs langues système.

```bash
dotnet build Calculatrice.sln --configuration Release
dotnet run --project tests --configuration Release
```

Les tests sont un petit programme console sans dépendance externe. Une vérification échouée termine avec un code d'erreur.
