# Changelog

Toutes les modifications notables de ce projet seront documentées dans ce fichier.

Le format est basé sur [Keep a Changelog](https://keepachangelog.com/fr/1.0.0/),
et ce projet adhère au [Semantic Versioning](https://semver.org/lang/fr/).

## [1.0.0] - 2025-01-03

### Ajouté
- Serveur TCP HL7 avec support du protocole MLLP (Minimum Lower Layer Protocol)
- Configuration de l'adresse IP et du port du serveur (par défaut 127.0.0.1:2575)
- Interface utilisateur Windows Forms avec onglets pour 4 trames HL7
- Possibilité de renommer chaque onglet de trame
- Réception et affichage des messages HL7 entrants
- Génération automatique d'ACK pour les messages reçus
- Envoi de trames HL7 personnalisables aux clients connectés
- Journal des messages avec horodatage complet
- Persistance de la configuration dans %APPDATA%\HL7Simulator\config.json
- Sauvegarde automatique de l'IP, du port, des 4 trames et des noms d'onglets
- Correction automatique des sauts de ligne (LF → CR) lors de l'envoi
- Support de plusieurs clients simultanés
- Notification de connexion/déconnexion des clients
- Bouton pour effacer le journal des messages

### Technique
- Développé en C# .NET 8.0 avec Windows Forms
- Utilisation de HL7-dotnetcore 2.39.1 pour le parsing des messages
- Architecture modulaire avec séparation Configuration/Serveur/UI
- Code suivant la notation hongroise pour les variables
- Support multi-threading pour la gestion des clients
- Gestion des erreurs avec affichage utilisateur
- Interface thread-safe avec Invoke pour les mises à jour UI

### Sécurité
- Validation des entrées utilisateur (port, adresse IP)
- Gestion des exceptions pour éviter les crashs
- Nettoyage propre des connexions à la fermeture

[1.0.0]: https://github.com/votre-username/HL7Simulator/releases/tag/v1.0.0
