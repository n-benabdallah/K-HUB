# Conventions de code sur Hoken Hub

## Soft delete
L'application utilise le soft delete sur la plupart de ces entitiés
à travers l'interface `ISoftDeletableEntity`.
Par la suite, des filtres sont implémenter aux niveau du `modelBuilder` de EF Core
pour retirer tous les éléments supprimer des requêtes.

Pour les ignorer lors d'une requête spécifique, simplement utiliser la
méthode `.IgnoreQueryFilters()`.