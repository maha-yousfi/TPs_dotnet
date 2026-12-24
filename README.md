# TP4 : architecture en couches, LINQ et Identity

Le compte rendu (réponses Q1 à Q11, SQL, captures) est dans [compte-rendu.pdf](TP4/compte-rendu.pdf).

## Lancer le projet

Le mot de passe du compte administrateur n'est pas dans le dépôt. Il faut le définir une fois :

```bash
cd TP4/MovieRental
dotnet user-secrets set "Admin:Password" "UnMotDePasse1"
```

Il doit avoir au moins 8 caractères, avec une majuscule, une minuscule et un chiffre. L'e-mail est `admin@movierental.local`. Sans ce secret, l'application démarre, mais sans compte administrateur.

Avec LocalDB et un MongoDB local :

```bash
dotnet run
```

Sans LocalDB, avec Docker :

```bash
cd TP4
docker compose up -d --wait
cd MovieRental
dotnet run --launch-profile docker
```

Application : http://localhost:5109. En développement, les migrations des trois contextes sont appliquées au démarrage.

## Organisation

`Controller → Service → Repository → DbContext`. Aucun contrôleur ne référence un `DbContext`.

| Dossier | Rôle |
|---|---|
| `Controllers` | reçoivent la requête et choisissent la vue |
| `Services` | règles métier et requêtes LINQ |
| `Repositories` | accès aux données (EF Core et MongoDB) |
| `Data` | contextes, seed et initialisation |
| `Areas/Identity` | inscription, connexion, déconnexion |

| Contexte | Base | Contenu |
|---|---|---|
| `CatalogDbContext` | `MovieCatalogDb` | films, genres |
| `RentalDbContext` | `MovieRentalDb` | clients, abonnements, locations |
| `AppIdentityDbContext` | `MovieIdentityDb` | comptes, rôles |

Les avis sont dans MongoDB (`MovieReviews`).

## Où trouver les requêtes LINQ

La page `/Linq` (administrateur) affiche le résultat des 12 requêtes et le SQL de la requête 4.

| Requêtes | Service |
|---|---|
| 1 à 5, 7 | `MovieService` |
| 6, 8 | `GenreService` |
| 9 à 12 | `RentalService` |

## Migrations

```bash
dotnet ef migrations add Nom --context CatalogDbContext --output-dir Migrations/Catalog
dotnet ef migrations add Nom --context RentalDbContext --output-dir Migrations/Rental
dotnet ef migrations add Nom --context AppIdentityDbContext --output-dir Migrations/Identity
```
