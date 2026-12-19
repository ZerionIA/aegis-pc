# Historique

## 1.0.0 — 20 décembre 2026

- **FPS et 1% low en direct dans le HUD** via streaming stdout de PresentMon 2.6.0 (ETW, sans injection DLL), tout en conservant le CSV complet et l’analyse de fin de session.
- **HUD entièrement personnalisable et synchronisé au thème** (`Forêt`, `Minuit`, `Clair`) : mode barre horizontale ou bloc vertical compact, choix des métriques affichées (FPS, CPU, GPU, RAM, VRAM, CPU °C, GPU °C, SSD °C, puissance CPU/GPU W).
- **Capteurs matériels étendus** : températures SSD/NVMe, ventilateurs et carte mère activables dans Réglages → Capteurs CPU.
- **Catalogue élargi à 50+ jeux PC** (Marvel Rivals, Helldivers 2, Path of Exile 2, Warzone, World of Warcraft, Tarkov, RDR2, etc.) + **sélecteur de fenêtre en 1 clic** pour ajouter n’importe quel jeu personnalisé.
- **Export de carte de session PNG (1200×630)** prête à partager sur Discord, Reddit ou X, et **rapports HTML enrichis d’une courbe SVG avec marqueurs**.
- **Installateur NSIS compressé en LZMA solide**, bilingue EN/FR, et génération automatisée des manifestes **Winget** et **Scoop** dans la pipeline de release.
- Vitrine GitHub bilingue (`README.md` EN + `README.fr.md`), feuille de route signature de code (SignPath / Microsoft Store) et kit de lancement.

## 0.8.0-beta.1 — 27 octobre 2026

- HUD visible au lancement par défaut ; fermeture par la croix vers la zone de notification et sortie explicite « Quitter Aegis ».
- Client LoL distingué de la partie ; recherche des jeux chaque seconde.

## 0.7.0-beta.2 — 27 octobre 2026

- Statistiques d’usage facultatives avec consentement explicite et bouton de retour utilisateur.

## 0.6.0-beta.1 — 26 octobre 2026

- PawnIO 2.2.0 officiel signé inclus, vérifié au packaging et à l’exécution par empreinte figée. Sources et licences jointes.
- Parcours d’installation avec option capteurs CPU complets, demande Windows explicite, réutilisation des installations compatibles et lancement proposé en fin d’assistant.
- Collecteur complet séparé avec autorisation administrateur ; interface non élevée. Refus de l’autorisation : collecteur basique avec diagnostic.
- Onglet Capteurs CPU pour configurer, appliquer ou relancer les lectures. Arrêt propre du collecteur par fermeture de canal, sans forcer le processus élevé.
- Aucun pilote ajouté silencieusement par les mises à jour ; aucun changement des protections Windows.


## 0.5.1-beta.1 — 26 octobre 2026

- HUD en barre horizontale fine, avec mesures et état sur une ligne.
- Positions en haut et en bas au centre ajoutées ; nouvelle configuration centrée en haut par défaut.
- Comportement passif sans prise de focus ni capture des clics conservé.


## 0.5.0-beta.1 — 25 octobre 2026

- Navigation sans numéros et réglages par onglets.
- HUD externe sans bordure, clics traversants et sans prise de focus ; quatre coins, opacité et taille. Températures CPU/GPU séparées.
- Détection locale des jeux et sessions automatiques, contrôle de lancement/arrêt, liste personnalisée et capture PresentMon facultative.
- Capteurs groupés par composant, filtres, recherche, valeurs disponibles en priorité et groupes repliés préservés.
- Packs d’interface français/anglais, menu système traduit et préférences persistées.


## 0.4.0-beta.1 — 25 octobre 2026

- Icône de marque près de l’horloge et menu des commandes de session.
- Raccourci global Ctrl+Alt+F8 avec gestion des conflits, sans injection.
- Démarrage discret avec Windows facultatif ; deuxième ouverture réactivant l’instance existante.
- Recherche de sessions, dernier bilan accessible directement et sauvegardes interrompues identifiées.
- Rapport support local minimal et confirmation avant perte de mesures non enregistrées.
- Correction des listes déroulantes et de l’application des thèmes au panneau compact.


## 0.3.0-beta.1 — 25 octobre 2026

- Suppression de l'assistant IA, de la transcription, de la synthèse vocale et de leurs dépendances.
- Nouvelle direction graphique Zerionia et thèmes Forêt, Minuit et Clair.
- Vérification et téléchargement des mises à jour depuis les releases GitHub ; installation confirmée après fermeture.
- Workflow de publication du paquet lors d'un tag de version.
- Espace Zerionia : studio, X, GitHub et contact public.
- Bibliothèque de sessions sélectionnant le dernier bilan sauvegardé.

## 0.2.0-beta.2 — 24 octobre 2026

Première bêta publique : panneau compact, alertes et corrections de sauvegarde. Les sessions restent compatibles.
