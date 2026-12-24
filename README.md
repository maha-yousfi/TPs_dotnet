# TP2 : Entity Framework Core et CRUD

## Lancer le projet

Avec LocalDB, comme dans l'énoncé :

```bash
cd TP2/ASPCoreFirstApp
dotnet run
```

Sans LocalDB, avec Docker (SQL Server et MongoDB) :

```bash
cd TP2
docker compose up -d --wait
cd ASPCoreFirstApp
dotnet run --launch-profile docker
```

Application : http://localhost:5109. En développement, les migrations des deux contextes sont appliquées au démarrage et quelques films sont ajoutés si la base est vide.

## Migrations

| Contexte | Migration | Contenu |
|---|---|---|
| `ApplicationDbContext` | `InitialCreate` | tables `Movies` et `Genres` |
| | `SeedGenres` | Action, Drame, Comédie |
| | `AddGenreToMovie` | colonne `GenreId` et clé étrangère |
| | `AddIsAvailableToMovie` | colonne `IsAvailable` |
| `RentalDbContext` | `InitialRental` | tables `rental.Customers` et `rental.Rentals` |

Avec deux contextes, il faut toujours préciser lequel utiliser :

```bash
dotnet ef migrations add NomMigration --context ApplicationDbContext
dotnet ef migrations add NomMigration --context RentalDbContext --output-dir Migrations/RentalDb
```

Deux valeurs par défaut ont été choisies à la main dans les migrations, pour les films déjà présents dans la table :

- `AddGenreToMovie` : `GenreId` vaut 1 au lieu de 0, car aucun genre n'a l'Id 0 et la clé étrangère échouerait.
- `AddIsAvailableToMovie` : `IsAvailable` vaut `true` au lieu de `false`. Le `= true` de la classe C# ne concerne que les nouveaux objets.

## Ce qu'EF Core envoie à la base

Les requêtes SQL s'affichent dans la console.

- `Index` : `Include(m => m.Genre)` produit une jointure. Sans `Include`, `Genre` reste `null`.
- Tri et pagination : `OrderBy`, `Skip` et `Take` deviennent `ORDER BY ... OFFSET ... FETCH NEXT`. Seuls les films de la page sont lus.
- `Edit` : l'entité est suivie par le contexte, donc l'`UPDATE` ne contient que les colonnes modifiées.
- `AsNoTracking()` est utilisé pour les lectures seules, car le suivi n'y sert à rien.

## Deux DbContext

- Chaque contexte a sa base, ses migrations et son propre suivi des entités.
- On ne peut pas faire de jointure LINQ entre deux contextes. `RentalController.Index` fait deux requêtes, puis assemble les résultats en mémoire.
- `Rental.MovieId` est un simple entier : il n'y a pas de clé étrangère vers une autre base. L'application vérifie elle-même qu'un film loué n'est pas supprimé.
- Louer un film écrit dans les deux bases avec deux `SaveChanges` indépendants. Si la deuxième écriture échoue, la première est annulée par le code. Si l'application s'arrête entre les deux, les bases restent incohérentes.

## MongoDB : quels changements ?

| | SQL Server et EF Core | MongoDB |
|---|---|---|
| Schéma | fixe, défini par les tables | souple : chaque avis peut avoir des champs différents |
| Migrations | `dotnet ef migrations` | aucune : la collection est créée à la première insertion, et le code doit gérer les anciens documents |
| Relations | clés étrangères et `Include` | pas de clé étrangère : `MovieId` est un simple champ |
| Listes | table supplémentaire en général | tableau dans le document (`Tags`) |
| Transactions | automatiques dans `SaveChanges` | écriture atomique sur un document ; les transactions sur plusieurs documents demandent un replica set |
| Écriture | suivi des entités puis `SaveChanges` | envoi immédiat avec `InsertOneAsync` |
| Injection | `DbContext` en Scoped | `MongoClient` en Singleton |

`Comment` et `Tags` ne sont pas enregistrés quand ils sont vides, et `[BsonExtraElements]` récupère les champs non prévus par la classe.
