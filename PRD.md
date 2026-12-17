# PC Health Center — Product Requirements Document (PRD)

**Type :** application desktop Windows, gratuite, destinée à être open source  
**Statut :** périmètre simplifié validé par le développeur ; validation technique à réaliser  
**Date :** 17 décembre 2026

## 1. Vision

PC Health Center aide un utilisateur à surveiller, diagnostiquer, entretenir et réparer son ordinateur. C’est un centre de maintenance préventive, privilégiant des mesures compréhensibles et des recommandations adaptées plutôt que des opérations systématiques et risquées. L’objectif n’est pas de reproduire un utilitaire commercial existant.

Application locale, sans compte distant, publicité, abonnement ni service cloud obligatoire. Les diagnostics locaux restent accessibles hors connexion. Le code sera publié sur GitHub sous une licence open source choisie avant diffusion ; la compatibilité des licences des dépendances et des données de test doit être revue.

Le premier produit cible une complexité moyenne relative en commençant par la surveillance et le diagnostic en lecture seule. L’entretien et les réparations sont ajoutés par opérations isolées après validation. Aucun compromis sur la sécurité des fichiers, du système et des données personnelles.

## 2. Utilisateurs et situation de référence

Public : utilisateurs Windows non spécialistes qui souhaitent comprendre un ralentissement, un espace insuffisant ou une anomalie ; utilisateurs avancés nécessitant des diagnostics reproductibles ; contributeurs du projet.

Exemple : un disque se remplit. L’utilisateur voit la capacité, l’espace utilisable, la date et la source. Le logiciel constate une baisse durable, explique ce que cela signifie, propose d’analyser les fichiers et laisse l’utilisateur décider. Si le disque est retiré, son état devient indisponible ; les autres modules continuent de fonctionner.

## 3. Réduction de complexité

| Fonctionnalité | Première version | Évolution après tests |
|---|---|---|
| Système cible | Windows 11, droits utilisateur standard | Windows 10 selon matrice de support et tests |
| Interface | Tableau de bord et pages simples | Tray, réglages avancés |
| Mesures | CPU, RAM, stockage, batterie si disponible, informations Windows | GPU, températures, SMART et autres capteurs compatibles |
| Diagnostic | Règles explicables et historique | Corrélations et analyses plus avancées |
| Nettoyage | Analyse et aperçu, aucun changement système | Nettoyage ciblé validé, réversible si possible |
| Pilotes | Inventaire et recommandations | Vérifications Windows Update et fabricants, assistance au rollback vérifié |
| Windows | Affichage de l’état, liens vers outils natifs | Diagnostics et réparations guidées à privilège ciblé |
| Planification | Actualisation pendant l’ouverture | Tray opt-in puis tâches planifiées |
| Données | Stockage local, export volontaire expurgé | Paramètres de rétention plus fins, sans cloud obligatoire |

Pas de service Windows permanent, pilote noyau personnalisé, mise à jour automatique des pilotes, IA cloud, « score santé » magique, stress tests avancés, agent distant ou optimisation agressive au départ. Ne pas tenter de réimplémenter les mécanismes natifs Windows. Les outils qui modifient le système nécessitent une conception et des tests distincts.

## 4. Tableau de bord

| Domaine | Indicateurs visés | Périmètre et limites |
|---|---|---|
| CPU | Charge, fréquence, température si exposée | Mesures à intervalle raisonnable ; température facultative |
| GPU | Charge, mémoire vidéo, fréquence, température | Extension : dépend du matériel et du pilote |
| RAM | Capacité, utilisation, tendances | Charge élevée ne signifie pas erreur matérielle |
| Stockage | Capacité, espace disponible, type de volume ; usure SMART et température si lisibles | Distinguer volumes logiques et disques physiques ; SMART en extension |
| Batterie | Charge, capacité et autonomie si disponibles | Non applicable sur un PC sans batterie |
| Windows | Version, disponibilité de mises à jour, stabilité signalée | Une mesure indirecte ne prouve pas l’intégrité |
| Pilotes | Inventaire, erreurs signalées | Pas de mise à jour automatique |
| Protection | État déclaré antivirus et pare-feu | Une source inaccessible est inconnue |
| Réseau | État de connexion ; latence à la demande | Pas de collecte permanente du trafic |
| Entretien | Espace potentiellement récupérable, démarrage, applications à examiner | Estimation, jamais suppression automatique des fichiers personnels |

États lisibles en texte et couleur : Bon, À surveiller, Intervention conseillée, Inconnu. Préciser non applicable, accès refusé, échec, dernière valeur valide et ancienneté. Mesure avec unité, horodatage, source, disponibilité et durée. Ne jamais inventer une température ou afficher zéro lorsque la sonde échoue. Aucun score global arbitraire ne masque un risque local. Seuils justifiés par modèle/support ; inconnus en cas de manque de référence.

## 5. Parcours et interface

1. Lancer l’application comme utilisateur standard.
2. Afficher les cartes disponibles sans bloquer l’interface. Les erreurs d’une sonde ne bloquent pas les autres.
3. Sélectionner une carte pour consulter valeur, source, historique et explication.
4. Lancer un diagnostic à la demande, interrompable.
5. Consulter les recommandations et, si applicable, un aperçu des actions permises.
6. Exporter un rapport local expurgé uniquement sur demande.

Écrans : tableau de bord, matériel, stockage, Windows et sécurité, recommandations, historique, paramètres et aide. Navigation clavier, contrastes, échelle d’affichage, pas de message alarmiste. Afficher clairement le mode, l’état des mesures et la disponibilité des fonctions.

## 6. Diagnostic et règles

Le moteur de diagnostic reçoit des mesures normalisées et applique des règles testables, indépendantes du matériel. Une recommandation contient observation, seuil ou contexte, ancienneté, incertitude, action possible et limites. Distinguer un événement isolé d’une tendance durable.

| Observation | Recommandation possible |
|---|---|
| Espace libre faible et confirmé | Examiner l’usage disque et les fichiers candidats |
| Température élevée pour un capteur documenté | Vérifier la charge, le refroidissement et les conditions |
| Batterie signalant une baisse de capacité | Consulter l’historique et les indications du fabricant |
| Disque signalant une dégradation | Prioriser une sauvegarde de données et une vérification |
| Processus consommateur | Montrer son usage et suggérer une vérification, pas le tuer automatiquement |
| Pilote signalé en erreur | Présenter le périphérique et orienter vers les canaux officiels |
| Protection inconnue | Indiquer l’impossibilité de vérifier, pas une infection présumée |

Les règles ne diagnostiquent pas une panne matérielle avec certitude. Les diagnostics lourds de mémoire, CPU ou GPU ne sont pas automatiques et restent à étudier ; utiliser les outils compatibles et informer sur les interruptions.

## 7. Maintenance et réparation graduelles

### Première version : analyse et aide

- Mesurer le stockage et analyser des emplacements explicitement autorisés.
- Signaler fichiers volumineux, applications installées ou éléments de démarrage quand les données sont fiables.
- Produire des listes et estimations sans supprimer ni modifier.
- Ouvrir sur demande l’outil Windows pertinent ; ne pas détourner une action de navigation en exécution silencieuse.
- Nettoyer uniquement, si souhaité, l’historique interne de PC Health Center selon sa rétention.

### Extensions après validation

Nettoyage ciblé de caches temporaires explicitement autorisés ; identification de doublons (comparaison fiable, aucune suppression automatique) ; gestion du démarrage ; analyse d’intégrité Windows et assistance à la réparation via outils natifs ; optimisation HDD/SSD laissée aux mécanismes appropriés de Windows ; inventaire et assistance pilotes via Windows Update et fabricants officiels.

Chaque opération possède un contrat :
1. Afficher la cible, l’effet prévu, les risques, les droits et la réversibilité réelle.
2. Générer un aperçu sans modification. Valider les cibles à nouveau avant action ; respecter les limites de chemins et refuser les changements hors périmètre.
3. Demander le consentement explicite et élever uniquement l’opération nécessaire. Ne pas exécuter de commande arbitraire saisie ou générée.
4. Préparer une sauvegarde pertinente et vérifier la possibilité de récupération lorsque disponible. Un point de restauration ne remplace pas une sauvegarde de données personnelles.
5. Journaliser résultat, échecs et effet réel. Proposer l’annulation lorsqu’elle a été conçue et testée.

Interdictions permanentes : suppression automatique de fichiers personnels, nettoyage agressif du registre, désactivation arbitraire de protections, services ou processus, pilotes provenant de sources non vérifiées, installation silencieuse de firmware/BIOS. BIOS et firmware restent manuels. Ne jamais promettre la restauration universelle d’une suppression.

## 8. Modes et programmation

| Mode | Description |
|---|---|
| Surveillance | Par défaut, lecture seule, mesures, historique et recommandations |
| Automatique sécurisé | Extension optionnelle, uniquement opérations à faible risque définies, désactivables et auditées |
| Expert | Diagnostics approfondis, actions encadrées et confirmations explicites |

Les modes expert et automatique ne sont pas requis pour la première diffusion. Au départ, les mesures périodiques tournent seulement pendant l’ouverture de l’application, sans service externe. Cadences configurables, intervalle raisonnable, une seule exécution à la fois et annulation. Extension : tray facultatif avec suspendre/quitter, lancement au démarrage opt-in, puis planificateur Windows si l’usage le justifie. Les diagnostics coûteux sont à la demande. Les jobs suspendus ou manqués ne déclenchent pas un rattrapage agressif.

Cadences de référence, à mesurer : métriques légères régulières, vérification quotidienne de stockage/protection, examen hebdomadaire des caches et disques, revue mensuelle de Windows/pilotes. Ne pas promettre des mesures temps réel de chaque capteur.

## 9. Données et vie privée

Stockage local dans les données du compte utilisateur, pas dans Git ni le dossier exécutable. Entités : sonde, instantané, mesure, état, recommandation, historique d’action et paramètres. Éviter numéros de série, chemins ou noms personnels inutiles ; logs limités, rétention configurable et purge contrôlée. Aucun transfert de diagnostics par défaut. Rapport exporté à l’initiative de l’utilisateur, avec aperçu et retrait des données sensibles.

L’application doit rester utile même si la base est inaccessible : signaler le défaut et continuer les mesures quand possible. Tester base verrouillée, corruption simulée, rétention, migration, sauvegarde et récupération. Ne pas effacer silencieusement une base existante.

## 10. Contraintes de réalisation

Séparer l’interface, les règles, les adaptateurs de collecte et le stockage local. Les sondes doivent pouvoir être remplacées par des sources simulées pour tester les valeurs absentes et les erreurs. La collecte asynchrone est bornée et annulable, sans verrouiller l’interface. Ne jamais solliciter des privilèges élevés pour les opérations de lecture standard ; isoler et tester chaque éventuelle opération sensible. Aucune architecture distribuée ou dépendance cloud obligatoire. La sélection des bibliothèques et composants appartient à un document technique séparé.

## 11. Releases et évolution

| Phase | Résultat vérifiable |
|---|---|
| 1 | Prototype console : lecture d’un volume, unité et état d’erreur |
| 2 | Fenêtre : une carte réelle, séparation des responsabilités, actualisation |
| 3 | CPU, RAM, stockage, Windows, batterie selon disponibilité et règles testées |
| 4 | Historique local, export expurgé et recommandations |
| 5 | Première release open source en lecture seule, documentation, compatibilité, distribution testée |
| 6 | Extensions capteurs et tray, sur matériel testé |
| 7 | Analyses de nettoyage, puis opérations ciblées validées ; pilote/Windows guidés |
| 8 | Maintenance planifiée et mode expert seulement après tests adaptés |

Windows 11 cible initiale. Windows 10 souhaité en extension avec statut de support, éditions/builds et tests distincts ; ne promettre aucune compatibilité non démontrée. Matrice avec matériel, compte standard/admin, version d’OS, hors connexion, architecture et capteurs ; VM pour tests reproductibles, matériel réel pour confirmer les sondes.

## 12. Critères de validation et maintenance libre

- Mesure réelle cohérente avec une source documentée, valeurs manquantes et anciennes visibles.
- Échec d’une sonde : les autres continuent ; aucune interface bloquée.
- Application utilisable avec compte standard et sans Internet.
- Consommation CPU/mémoire au repos, temps d’ouverture et taille d’historique mesurés ; objectifs à fixer après baseline.
- Tests des limites, absence, annulation et fuite de données ; base temporaire pour intégration.
- Aucune modification système dans la première release. Tests de cible, aperçu, consentement, privilège, échec et récupération pour chaque future action.
- Installation, mise à jour, désinstallation, sauvegarde/restauration et retour de version vérifiés. Distribution par GitHub Releases, signature ou empreintes et documentation selon faisabilité ; ne pas confondre empreinte et signature.
- Licence open source choisie, avis de tiers, guides de contribution, issues reproductibles sans données personnelles, canal privé pour sécurité, politique de support claire.
- Maintenir les dépendances, la matrice de compatibilité et le changelog. Chaque correction liée à un test. Les rapports doivent être anonymisés.

## 13. Questions ouvertes

Licence (MIT, Apache-2.0 ou autre après revue des dépendances), versions Windows et matériel réellement supportés, sondes fiables, seuils, fréquences, ressources maximales, conditionnement/signature, rétention, liste précise de maintenance autorisée et restauration. Aucun diagnostic ou traitement n’est déclaré opérationnel à ce stade.

Développer avec l’IA une petite tâche à la fois, en comprenant le mécanisme, la preuve attendue et les tests avant d’accepter les modifications. La première version stable doit être utile en surveillance seule. Les futures actions sensibles peuvent rester désactivées si elles ne démontrent pas une sécurité suffisante.

## Langues et apparence — décision validée

Le produit est bilingue français/anglais. Il propose un sélecteur FR/EN et trois thèmes : Light, Dark et System. Par défaut, utiliser la langue de l’appareil si elle est prise en charge (anglais sinon) et le thème système. L’utilisateur peut changer les préférences à tout moment ; elles sont mémorisées localement, sans imposer une colonne en base ni un redémarrage. Les menus, libellés, messages, états et formats localisés sont cohérents dans les deux langues. L’interface doit respecter la lisibilité, les contrastes et les préférences d’accessibilité dans chaque thème.

Les menus, indicateurs, recommandations, rapports et erreurs produites par l’application sont disponibles en français et en anglais. Les messages natifs Windows peuvent rester dans leur langue d’origine, identifiés comme tels. Les valeurs et seuils techniques restent indépendants de la langue. Le thème système respecte les préférences Windows et les contrastes élevés ; aucune préférence n’exige un compte ou une connexion.

Les préférences sont conservées sur le poste. L’application ne modifie jamais les paramètres Windows pour changer son propre thème.

**Recette obligatoire :** tester FR/EN dans les pages publiques/privées pertinentes, les erreurs, la navigation et les actions ; tester Light, Dark et System, changement de thème du système pendant une session et conservation après fermeture/réouverture ; vérifier contrastes, absence de texte tronqué, dates/nombres et champs non traduisibles ; s’assurer que les changements de langue et thème ne modifient aucune donnée métier ni aucun droit. Les tests sont à réaliser sur le futur produit, non des résultats acquis.

**Document associé :** [RESUME.md](RESUME.md).
