# Cinéma (.NET)

Le projet cinéma réécrit en **C# / ASP.NET Core (.NET 10)** sur le framework **APJ .NET** (`../apj/dotnet-apj`).
Projet **vierge** : la connexion, le menu et la page d'accueil fonctionnent. Les classes métier et les pages sont à écrire.

- Base : Oracle 11g (conteneur Docker `oracle`), compte `cinema` / `cinema`
- Adresse : http://localhost:5234
- Connexion : `cinema` / `cinema`

## Lancer

```bash
cd /home/balou/S5/MrTahina/cinema-dotnet/src/Cinema
dotnet run
```

Puis ouvrir http://localhost:5234. `Ctrl+C` pour arrêter.
Avec `"Debug": true` dans `appsettings.json`, chaque requête SQL générée par l'APJ s'affiche dans le terminal.

## Structure

```
cinema-dotnet/
├── Cinema.slnx                  la solution (le cinéma + les projets APJ, pour voir leur code)
├── database/
│   └── 00_socle.sql             tables du socle APJ (utilisateurs, menu, historique...)
└── src/Cinema/
    ├── Program.cs               démarrage : branche l'APJ
    ├── appsettings.json         connexion Oracle (section "Apj")
    ├── Metier/                  les classes métier          (= cinema-ejb/src/java)
    ├── Controllers/             la logique des pages        (= le haut <% ... %> des JSP)
    ├── Views/                   le HTML des pages           (= le bas des JSP)
    │   ├── _ViewStart.cshtml    toutes les pages utilisent la mise en page APJ (en-tête + menu)
    │   └── Accueil/Index.cshtml
    └── wwwroot/                 tes propres CSS / JS / images (ceux de l'APJ sont déjà fournis)
```

## Ce qui vient de l'APJ, gratuitement

- `/connexion`, `/deconnexion` : la page de connexion et la sortie
- la mise en page : en-tête avec l'utilisateur, menu latéral lu dans `MENUDYNAMIQUE` / `USERMENU`
- `ApjController` : un contrôleur qui hérite de `ApjController` exige un utilisateur connecté (`Utilisateur` = le `UserEJB`)
- les pages : `PageInsert`, `PageInsertMultiple`, `PageConsulte`, `PageRecherche` (voir `../apj/dotnet-apj/README.md`)

## À savoir sur la base

Le compte Oracle `cinema` est celui du projet Java : les tables métier (FILM, SEANCE, SALLE, RESERVATION...),
les séquences et le menu y existent déjà. Le script `database/00_socle.sql` sert seulement à recréer le socle
dans un compte neuf.

Après la connexion, l'APJ ouvre la page d'accueil du rôle (table `USERHOMEPAGE`). Pour `dsi` et `dg` elle vaut
`reservation/reservation-saisie.jsp`, donc `/reservation/reservation-saisie` : **404 tant que cette page n'est pas faite**.
Il suffit d'aller sur http://localhost:5234/accueil. Les liens du menu font pareil, pour la même raison.

## Équivalences Java → .NET

| Projet Java | Ici |
|---|---|
| `cinema-ejb/src/java/film/Seance.java` | `src/Cinema/Metier/Film/Seance.cs` |
| `pages/reservation/reservation-saisie.jsp` | une action dans `Controllers/ReservationController.cs` + `Views/Reservation/Saisie.cshtml` |
| `module.jsp?but=caisse/caisse-etat.jsp` | une adresse, ex. `/caisse/etat` |
| `apj.properties` | `appsettings.json`, section `"Apj"` |
| `ant` + WildFly | `dotnet run` |
