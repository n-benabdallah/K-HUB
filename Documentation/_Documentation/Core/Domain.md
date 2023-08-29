# Domain

Cette couche contient toutes les entités, enums, exceptions, types et les logiques spécifiques au domaine.

Le projet est rangé de la même manière que la solution. De ce fait, les entités et enums d'un module se trouveront dans le dossier `Modules`, etc...

## Entités

Les entités devront être nommée en français et au singulier.

Les entités devront être suffixées par `Entity`.

_Exemple :_
Pour l'objet concernant une note, la classe se nommera `NoteEntity`


## Entités génériques

Les entités doivent hériter des classes suivantes si nécessaire :

`IAuditableEntity` : si l'entité doit être auditée

`ISupprimableEntity` : si l'entité peut être supprimée logiquement

`IBornableEntity` : si l'entité comporte des période de début et fin

`IOrdonnableEntity` : si l'entité comporte un ordre d'affichage spécifique

`IStatuableEntity` : si l'entité comporte un statut

`ITypableEntity` : si l'entité comporte un type

`IVersionnableEntity` : si l'entité comporte une version


## Enums

Les enums devont être nommée en français et au singulier.

Un enum ne peut pas être partagé par différentes entités.

Les enums devront être suffixées par `Enum`.

_Exemple : _
Pour l'enum concernant la visibilité d'une note, l'enum se nommera `VisibiliteEnum`

