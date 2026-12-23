# TP3 : relations, seed data et DbContext

Suite du TP2. Le projet utilise ses propres bases (`CinemaDbTP3`, `RentalDbTP3`, `CinemaReviewsTP3`), le TP2 reste donc utilisable.

## Lancer le projet

Avec LocalDB et un MongoDB local :

```bash
cd TP3/ASPCoreFirstApp
dotnet run
```

Sans LocalDB, avec Docker :

```bash
cd TP3
docker compose up -d --wait
cd ASPCoreFirstApp
dotnet run --launch-profile docker
```

Application : http://localhost:5109. En développement, les migrations des deux contextes sont appliquées au démarrage. Le fichier Docker utilise les mêmes ports que celui du TP2 : arrêter l'un (`docker compose down`) avant de lancer l'autre.

## 1. Bases de données et relations

| Contexte | Migration | Contenu |
|---|---|---|
| `ApplicationDbContext` | `CatalogV2` | `Genre.Id` en `Guid`, longueurs maximales, `RowVersion`, suppression `Restrict` |
| | `SeedCatalog` | 3 genres (lus dans `genres.json`) et 3 films |
| `RentalDbContext` | `RentalV2` | `MembershipTypes`, `Email`, relation avec `Customers` |
| | `SeedRental` | 3 abonnements et 2 clients |

- `Customer` n'était déjà plus dans le catalogue à la fin du TP2 : il n'y avait rien à supprimer.
- **`CatalogV2` a été corrigée à la main.** Le seed demandé utilise des `Guid`, alors que `Genre.Id` était un `int` auto-incrémenté. La migration générée échoue avec « To change the IDENTITY property of a column, the column needs to be dropped and recreated ». Les colonnes sont donc recréées, et les anciennes lignes supprimées, car leurs clés n'ont plus de sens.
- **`DeleteBehavior.Restrict`** remplace `Cascade` sur les trois relations. Avec `Cascade`, supprimer un genre supprimerait tous ses films, et supprimer un client effacerait ses locations.
- La relation `Movie`-`Genre` est écrite avec l'API Fluent. La clé de la relation `Customer`-`Rental` (`CustomerId`) est trouvée par convention, seul le `DeleteBehavior` est précisé.

## 2. Clients : Include ou Select

La page `/Customer` utilise `Select`, `/Customer?useInclude=true` utilise `Include`. Chacune affiche son SQL (`ToQueryString()`).

Avec `Include` :

```sql
SELECT [c].[Id], [c].[Email], [c].[MembershipTypeId], [c].[Name], [m].[Id], [m].[DiscountPercent], [m].[Name]
FROM [rental].[Customers] AS [c]
INNER JOIN [rental].[MembershipTypes] AS [m] ON [c].[MembershipTypeId] = [m].[Id]
ORDER BY [c].[Name]
```

Avec `Select` :

```sql
SELECT [c].[Name], [c].[Email], [m].[Name] AS [MembershipName], [m].[DiscountPercent]
FROM [rental].[Customers] AS [c]
INNER JOIN [rental].[MembershipTypes] AS [m] ON [c].[MembershipTypeId] = [m].[Id]
ORDER BY [c].[Name]
```

- La jointure est la même (`INNER JOIN`, car `MembershipTypeId` est obligatoire). `Include` lit toutes les colonnes des deux tables, `Select` seulement les quatre affichées. `Select` crée la jointure tout seul, sans `Include`.
- `AsNoTracking()` ne change pas le SQL. Il change ce que fait EF Core après la lecture : les entités ne sont pas suivies, ce qui économise de la mémoire et du temps. Les modifier puis appeler `SaveChanges` n'aurait donc aucun effet. Il est inutile avec `Select` vers un ViewModel, qui n'est jamais suivi.

### ModelState

Si le formulaire est envoyé avec un nom vide, l'e-mail `abc` et du texte à la place de l'abonnement, `ViewBag.Errors` contient :

- Le nom est obligatoire. (validation, `[Required]`)
- L'adresse e-mail n'est pas valide. (validation, `[EmailAddress]`)
- La valeur « texte » n'est pas valide pour Type d'abonnement. (liaison : la conversion en `int` a échoué)
- Choisissez un type d'abonnement. (ajoutée par le contrôleur)

Le code rassemble les erreurs de tous les champs dans une seule liste. `asp-validation-for` affiche les mêmes, mais à côté de chaque champ. La vérification du contrôleur est nécessaire : un identifiant d'abonnement inexistant passe la validation, puis provoque une erreur de clé étrangère.

## 3. Seed data

- `Science-fiction` n'est pas un nom de variable valide en C# : la variable de l'énoncé s'appelle `scienceFiction`.
- `genres.json` est copié dans `bin/` grâce au `.csproj`. Il est lu à chaque construction du modèle, mais seules les valeurs copiées dans la migration arrivent dans la base : modifier le fichier demande une nouvelle migration.

## 4. Louer un film : deux bases

`RentalService.RentAsync` écrit dans deux bases, avec deux `SaveChanges` sans transaction commune :

1. **Réserver le film** (`IsAvailable = false`, catalogue). `Movie.RowVersion` protège contre deux locations simultanées : l'`UPDATE` contient `WHERE Id = ... AND RowVersion = ...`. Si un autre client est passé avant, aucune ligne n'est modifiée et EF Core lève `DbUpdateConcurrencyException`.
2. **Créer la location** (base de location). Si cette écriture échoue, le film est remis disponible : c'est la compensation.

Le film est réservé en premier, car c'est cette écriture qui détecte le conflit : le perdant est refusé avant qu'une location soit créée.

Limite : si l'application s'arrête entre les deux étapes, la compensation ne s'exécute pas et le film reste indisponible sans location.

Tests effectués :

| Test | Résultat |
|---|---|
| 8 demandes de location simultanées pour le même film | une seule location ; les autres reçoivent « déjà loué » ou « vient d'être modifié ou loué » |
| Table `Rentals` rendue inaccessible pendant une location | message d'erreur, et le film est de nouveau disponible |

`IsAvailable` ne figure pas dans le `[Bind]` du formulaire d'ajout : un utilisateur ne peut pas l'envoyer lui-même.

## 5. Avis dans MongoDB

`ReviewService` récupère les avis d'un film, en ajoute un, et calcule la moyenne. Le calcul est fait par MongoDB (`$match` puis `$group`) : les avis ne sont pas tous chargés pour cela.

Un avis contient toujours `MovieId`, `Rating` et `CreatedAt`. Le commentaire, les étiquettes, la langue et la mention « spoiler » ne sont enregistrés que s'ils sont remplis.

`MovieController.Details` charge le film (SQL Server), puis ses avis et sa moyenne (MongoDB), dans un `MovieDetailsViewModel`. Si MongoDB ne répond pas, le film s'affiche quand même.

| | Deux `DbContext` SQL Server | MongoDB |
|---|---|---|
| Schéma | fixe, vérifié par la base | libre, vérifié par le code |
| Relations | clés étrangères dans une même base, aucune entre deux bases | aucune |
| Transactions | par base, avec `SaveChanges` | par document |
| Migrations | un historique par contexte | aucune |
| Outils | `dotnet ef` avec `--context` | aucun outil EF : la collection est créée à la première insertion |
