# PC Health Center — Stack simplifiée

[Résumé](RESUME.md) · [Exigences](PRD.md)

## Environnement de développement

Développer et compiler WPF sous Windows 11 avec Visual Studio. Vérifier l’installation dans Windows Sandbox et les mises à jour persistantes dans Hyper-V. Contrôler les mesures matérielles sur le PC physique.

[Guide commun](../ENVIRONMENT.md) · Depuis Ubuntu après migration, consulter `/mnt/c/Codex/Projects/ENVIRONMENT.md`.

## CI/CD Windows prévue

GitHub Actions sur Windows restaure les paquets, compile en Release et lance xUnit sur chaque pull request et push sur `main`. Dependabot suit NuGet et Actions. Utiliser des sondes simulées en CI et vérifier les capteurs sur un PC réel. WPF reste natif, sans Docker. Sur tag de version validé, préparer une GitHub Release en brouillon avec le paquet Windows et sa somme SHA-256. Publier après recette manuelle.

## Socle local

- Windows 11, C# sur .NET LTS, WPF et XAML. CommunityToolkit.Mvvm pour les propriétés observables et les commandes.
- Ressources RESX pour FR/EN et ressources WPF pour les thèmes clair, sombre et système. Vérifier le contraste élevé Windows.
- API Windows et System.Management selon les mesures disponibles. Une sonde remplaçable par source avec collecte asynchrone, délai maximal et annulation.
- SQLite avec EF Core dans le dossier local de l'utilisateur. Conserver source, date et unité avec chaque mesure. Limiter la rétention et tester la restauration.
- xUnit pour les règles de diagnostic et les sondes simulées.

## Progression

1. Relier une vue WPF à un ViewModel avec mesures fictives. Tester les quatre états du diagnostic.
2. Brancher CPU, RAM, stockage, informations Windows et batterie. Une donnée inaccessible reste inconnue. Tester un PC sans batterie et une sonde lente.
3. Ajouter l'historique et les recommandations explicables. Actualiser uniquement pendant l'ouverture du logiciel.
4. Analyser le stockage en lecture seule. Tester les dossiers inaccessibles, l'annulation et l'aperçu expurgé avant export.

Le premier livrable fonctionne hors connexion avec un compte standard, sans service permanent ni backend distant.

**À différer** — capteurs avancés après tests matériels, Windows 10, planification et réparations. Isoler les futures actions privilégiées et demander un consentement ciblé.
