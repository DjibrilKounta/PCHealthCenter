# PC Health Center — Résumé du projet

**Type :** application desktop Windows gratuite et destinée à être open source.  
**Statut :** périmètre simplifié validé par le développeur ; validation technique à réaliser.  
**Date :** 17 décembre 2026.

PC Health Center est un centre de maintenance préventive qui permet de comprendre la santé d’un ordinateur, de diagnostiquer les anomalies, d’être guidé dans l’entretien et d’envisager une réparation adaptée.

Le projet repose sur quatre fonctions : **surveiller, diagnostiquer, entretenir et réparer**. Il fonctionne localement, hors connexion pour les diagnostics locaux, sans publicité, abonnement ni compte distant.

## Première version : surveillance en lecture seule

- Tableau de bord avec CPU, RAM, stockage, informations Windows et batterie si disponible.
- Indicateurs Bon, À surveiller, Intervention conseillée et Inconnu, avec source et date.
- Historique local et recommandations fondées sur des règles compréhensibles.
- Analyse du stockage sans modification, export facultatif expurgé.
- Fonctionnement avec les droits standard, sans service permanent.
- Windows 11 en priorité ; compatibilité Windows 10 à éprouver séparément.

Les températures, GPU, SMART, usure, pilotes, sécurité et réseau sont ajoutés progressivement selon les sources réellement disponibles et le matériel testé.

## Extensions

| Phase | Fonction |
|---|---|
| Capteurs avancés | GPU, températures, santé disques, batterie |
| Entretien | Analyse des caches, fichiers volumineux et doublons, aperçu puis nettoyage ciblé |
| Diagnostic Windows | Inventaire pilotes, erreurs et orientations vers les outils Windows |
| Maintenance guidée | Opérations natives testées, consentement, privilèges ciblés |
| Automatisation | Tray opt-in, tâches programmées légères, historique |

Pas de suppression automatique de fichiers personnels, nettoyage agressif du registre, désactivation arbitraire de protections ou installation automatique de pilotes/firmware. Ne jamais promettre un diagnostic certain ni une restauration impossible. Les opérations sensibles sont reportées tant qu’elles ne sont pas vérifiées.

## Trois modes cibles

Surveillance (par défaut, lecture seule), Automatique sécurisé (extension volontaire à faible risque), Expert (extension à confirmation et privilège ciblé). Au départ, actualisation uniquement pendant l’ouverture du logiciel ; planification et arrière-plan viennent ensuite.

## Projet libre et maintenance

Les sondes compatibles, les outils natifs de maintenance et la planification seront éprouvés avant activation. Aucun backend, compte cloud ou serveur de base de données requis.

Le code sera publié dans un dépôt personnel public sous une licence open source à choisir. Tests, documentation, matrice de compatibilité, signalement de sécurité, sauvegarde/restauration de la base locale et maintenance continue.

## Objectif de complexité

Une première version de complexité moyenne relative, réellement utile sans modifier Windows. La difficulté des réparations avancées et des capteurs variés reste plus élevée. L’IA accompagne le développeur par petites tâches comprises et testées ; elle n’effectue pas de modifications du système utilisateur.

**Document de référence proposé :** PRD.md.

## Langues et apparence — décision validée

Le produit est bilingue français/anglais. Il propose un sélecteur FR/EN et trois thèmes : Light, Dark et System. Par défaut, utiliser la langue de l’appareil si elle est prise en charge (anglais sinon) et le thème système. L’utilisateur peut changer les préférences à tout moment ; elles sont mémorisées localement, sans imposer une colonne en base ni un redémarrage. Les menus, libellés, messages, états et formats localisés sont cohérents dans les deux langues. L’interface doit respecter la lisibilité, les contrastes et les préférences d’accessibilité dans chaque thème.

Les menus, indicateurs, recommandations, rapports et erreurs produites par l’application sont disponibles en français et en anglais. Les messages natifs Windows peuvent rester dans leur langue d’origine, identifiés comme tels. Les valeurs et seuils techniques restent indépendants de la langue. Le thème système respecte les préférences Windows et les contrastes élevés ; aucune préférence n’exige un compte ou une connexion.

**Document associé :** [PRD.md](PRD.md).
