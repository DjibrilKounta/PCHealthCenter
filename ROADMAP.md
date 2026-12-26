# PC Health Center — Blocs GitHub Projects

[Résumé](RESUME.md) · [PRD](PRD.md) · [Stack](STACK.md) · [Méthode commune](../AGENTS.md) · [Plan global](../ROADMAP.md)

Chaque titre numéroté donne l’objectif et le titre de la carte. Copier les trois lignes qui suivent dans sa description. L’ordre est conseillé. Le développeur choisit le bloc actif et gère son statut dans GitHub Projects.

**Déroulement du bloc.** Annoncer les décisions métier, les outils et le chemin de chaque fichier avant d’agir. Montrer les manipulations sur le produit réel. Demander un accord explicite avant toute opération invisible. Vérifier les critères ensemble, présenter le diff et les limites, puis demander si les notions sont comprises. Approfondir sur demande et attendre la validation avant le bloc suivant.

## De la console à une fenêtre Windows 11

### PC01 — Créer le collecteur de volume en C#

- **Vérification DevOps** — Activer la CI Windows et vérifier qu’un test xUnit en échec bloque la livraison.

- **Décision métier** — La lecture fonctionne avec un compte Windows standard.
- **Technique à expliquer** — DriveInfo, octets, conversions et gestion des exceptions.
- **Critères d’acceptation** — Comparer la valeur à celle de Windows dans la même unité. Simuler un volume absent sans afficher zéro.

### PC02 — Afficher une carte WPF reliée au collecteur

- **Vérification DevOps** — Ajouter la compilation WPF en Release au contrôle Windows.

- **Décision métier** — La carte doit distinguer valeur et indisponibilité.
- **Technique à expliquer** — XAML, liaison de données et ViewModel avec CommunityToolkit.Mvvm.
- **Critères d’acceptation** — Remplacer la source fictive par la lecture précédente sans changer la vue.

### PC03 — Actualiser sans figer la fenêtre

- **Décision métier** — Fermer la fenêtre arrête les relevés.
- **Technique à expliquer** — Task, annulation et délai maximal.
- **Critères d’acceptation** — Simuler une sonde lente, déplacer la fenêtre, annuler puis fermer sans collecte résiduelle.

## Version locale en lecture seule

### PC04 — Mesurer la mémoire et le CPU

- **Décision métier** — Les mesures indiquent leur source et leur unité.
- **Technique à expliquer** — Compteurs Windows et échantillonnage.
- **Critères d’acceptation** — Comparer les relevés aux valeurs Windows et simuler une lecture indisponible.

### PC05 — Ajouter les informations Windows et la batterie

- **Décision métier** — Une batterie absente ne déclenche aucune alerte.
- **Technique à expliquer** — Interface C#, API Windows et valeurs facultatives.
- **Critères d’acceptation** — Sur un compte standard, comparer les mesures et simuler une batterie absente. Les autres sondes restent disponibles.

### PC06 — Calculer les états et recommandations

- **Décision métier** — Un diagnostic inconnu ne vaut jamais un état sain.
- **Technique à expliquer** — Fonctions pures, seuils et tests paramétrés xUnit.
- **Critères d’acceptation** — Tester juste avant, sur et après un seuil. Une donnée manquante donne « Inconnu » avec la raison.

### PC07 — Conserver les mesures localement

- **Décision métier** — L’historique reste sur le poste.
- **Technique à expliquer** — SQLite, migration EF Core et durée de conservation.
- **Critères d’acceptation** — Redémarrer hors connexion et retrouver source, unité et date. Tester une purge sur une base fictive.

### PC08 — Analyser le stockage

- **Décision métier** — L’analyse ne modifie aucun fichier.
- **Technique à expliquer** — Parcours annulable et gestion des accès refusés.
- **Critères d’acceptation** — Comparer le dossier avant et après et interrompre un parcours.

### PC09 — Exporter un rapport expurgé

- **Décision métier** — L’utilisateur décide de l’export après aperçu.
- **Technique à expliquer** — Parcours annulable, accès refusé et minimisation des données.
- **Critères d’acceptation** — Comparer le dossier avant et après. Vérifier dans l'aperçu puis le fichier que les chemins personnels sont masqués.

## Première diffusion

### PC10 — Préparer la première version libre

- **Vérification DevOps** — Vérifier le paquet du brouillon de release et sa somme SHA-256. Tester hors ligne en compte standard dans Sandbox et vérifier la mise à jour dans Hyper-V avant publication.

- **Décision métier** — La première diffusion reste en lecture seule.
- **Technique à expliquer** — Ressources RESX, contraste élevé, licence, distribution et matrice de compatibilité.
- **Critères d’acceptation** — Installer sur Windows 11 avec droits standard. Tester FR/EN, les trois thèmes, la restauration locale et la fermeture complète. Documenter le matériel réellement testé.

## Extensions après validation

### PC11 — Tester un capteur avancé

- **Décision métier** — Extension limitée au matériel vérifié.
- **Technique à expliquer** — Adaptateur de sonde.
- **Critères d’acceptation** — Un capteur incompatible affiche un état inconnu.

### PC12 — Proposer la zone de notification

- **Décision métier** — Activation volontaire uniquement.
- **Technique à expliquer** — Adaptateurs matériels et cycle de vie en arrière-plan.
- **Critères d’acceptation** — Désactiver le mode volontaire et vérifier l'arrêt des mesures. Un matériel non reconnu conserve un état inconnu.

### PC13 — Prototyper l'entretien guidé sur des fichiers fictifs

- **Décision métier** — Aucune suppression automatique de fichier personnel.
- **Technique à expliquer** — Séparation entre aperçu et exécution, consentement et droits ciblés.
- **Critères d’acceptation** — Annuler sans changement. Vérifier sur un dossier de test que seuls les éléments sélectionnés sont touchés. Reporter planification et mode expert jusqu'à validation des opérations.
