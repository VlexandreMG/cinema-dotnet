# Metier

Les classes metier du cinema (l'equivalent de `cinema-ejb/src/java/`) : une classe par table,
qui herite de `ClassMAPTable`, `ClassMere` ou `ClassFille`.

Range-les par module, un dossier = un namespace :

```
Metier/
├── Salle/      Cinema.Metier.Salle    (Salle, Place, TypePlace...)
├── Film/       Cinema.Metier.Film     (Film, Seance...)
└── ...
```
