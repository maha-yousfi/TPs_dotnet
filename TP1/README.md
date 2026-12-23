# TP1 : ASP.NET Core MVC et systèmes de routage

```bash
cd TP1/ASPCoreFirstApp
dotnet run
```

Application : http://localhost:5109

## URL à tester

| URL | Résultat |
|---|---|
| `/Movie` | liste des films |
| `/Movie/Details/1` | détails d'un film |
| `/Movie/Edit/1` | `Test Id1` |
| `/Movie/released/2020/03` | `Films sortis en 03/2020` |
| `/Movie/released/2020` | `Films sortis en 2020` |
| `/Movie/released/2020/13` | 404 (mois hors de 1 à 12) |
| `/Movie/released/20/03` | 404 (année sur 2 chiffres) |
| `/MovieConventionnel/released/2020/03` | même action, routage conventionnel |
| `/MovieCustomer/Index/1` | un film et ses clients |
| `/MovieCustomer/CustomerDetails/2` | `Sarra` |
| `/MovieCustomer/CustomerDetails/99` | `Client introuvable` |

## Réponses aux questions

**1. ByRelease.** La version conventionnelle est déclarée dans `Program.cs` (route `MovieByRelease`), avant la route `default`. La version par attributs est dans `MovieController`.

**2. URL sans le mois.** Avec `released/{year}/{month}`, `/Movie/released/2020` renvoie une erreur 404. La route attend un segment `month`, et la route `default` cherche alors une action `released` qui n'existe pas. On rend le paramètre optionnel avec `?` dans la route (`{month?}`) et le type `int?` dans l'action.

**3. Contraintes.** La route devient `{year:int:length(4)}/{month:int:range(1,12)?}`. Si une contrainte n'est pas respectée, la route ne correspond pas et on obtient une 404. L'action n'est pas exécutée.

**4. Attributs et `MapControllers()`.**

- `MapControllers()` enregistre uniquement les routes définies par attributs.
- `MapControllerRoute()` ajoute une route conventionnelle et enregistre aussi les contrôleurs à attributs. Il n'est donc pas nécessaire d'ajouter `MapControllers()` dans ce projet. Il le serait dans une application sans route conventionnelle, comme une API.
- Une action qui a une route par attribut n'est plus accessible par la route conventionnelle.

| Critère | Conventionnel | Attributs |
|---|---|---|
| Lisibilité | toutes les règles au même endroit | la route est visible à côté de l'action |
| Granularité | une règle générale, peu adaptée aux cas particuliers | contrôle précis de chaque URL et de chaque verbe HTTP |
| Maintenance | peu de code, mais l'ordre des routes compte | plus de code, et des URL à modifier contrôleur par contrôleur |
| Usage | sites avec des vues | API REST |

**5. ViewModel.** Une vue Razor n'accepte qu'une seule directive `@model`, car elle est compilée en une classe qui hérite de `RazorPage<TModel>` avec un seul type. `MovieCustomerViewModel` regroupe le film et la liste des clients dans un seul objet typé. On évite ainsi `ViewBag`, qui n'est pas vérifié à la compilation, et on ne modifie pas les classes du domaine pour les besoins d'une page.
