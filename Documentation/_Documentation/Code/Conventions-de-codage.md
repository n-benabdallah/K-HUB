# Conventions de codage

## Nommage d'objets
Les objets doivent être nommés en français.

Le pluriel sera utilisé en cas de liste d'objets.
Dans le cas de noms composés, le pluriel devra être mis sur chacun des nom.


_Exemple :_

`public class SignatureElectronique`

`public class ListeSignaturesElectroniques`

## Suppression logique
L'application utilise la suppression logique pour la totalité des entités supprimables à travers l'interface `ISupprimableEntity`.


Un intercepteur est utilisé pour surcharger la méthode `remove`, au niveau du `modelBuilder` de EF Core, pour remplacer l'état de l'entité par `modified` et y renseigner la date de suppression.

Pour inclure les éléments supprimés dans une requête, il suffit d'utiliser la méthode `IgnoreQueryFilters()`.