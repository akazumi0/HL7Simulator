# Simulateur HL7 Serveur

Application Windows Forms en C# .NET 8 permettant de simuler un serveur HL7 avec support du protocole MLLP (Minimum Lower Layer Protocol).

## Fonctionnalités

- Serveur TCP HL7 avec IP et port configurables (IP par défaut: 127.0.0.1, port par défaut: 2575)
- Réception et affichage des messages HL7 entrants
- Génération automatique d'ACK pour les messages reçus
- Interface par onglets pour 4 trames HL7 personnalisables
- Possibilité de renommer chaque onglet
- Correction automatique des LF supplémentaires lors de l'envoi
- Persistance de la configuration (IP, port, trames, noms d'onglets) entre les lancements
- Journal des messages avec horodatage
- Notation hongroise appliquée pour les variables

## Utilisation

### Démarrage du serveur

1. Configurez l'adresse IP (par défaut: 127.0.0.1)
2. Configurez le port (par défaut: 2575)
3. Cliquez sur "Démarrer le serveur"

### Configuration des trames

L'interface utilise des onglets pour faciliter la saisie et la visualisation des trames. Chaque onglet contient :
- Une zone de texte multiligne pour saisir ou coller votre trame HL7
- Un bouton "Envoyer cette trame" pour transmettre le message
- Un bouton "Renommer l'onglet" pour personnaliser le nom

Exemple de trame HL7 :
```
MSH|^~\&|SendingApp|SendingFac|ReceivingApp|ReceivingFac|20250103120000||ADT^A01|MSG00001|P|2.5
PID|1||123456||Doe^John||19800101|M|||123 Main St^^Paris^^75001^FR|||||||
PV1|1|I|ICU^101^01||||123456^Smith^John|||||||||||V123456|||||||||||||||||||||||||20250103120000
```

**Important**: L'application corrige automatiquement les sauts de ligne pour éviter d'envoyer des LF (`\n`) supplémentaires. Seuls les CR (`\r`) sont conservés.

### Renommer les onglets

1. Cliquez sur le bouton "Renommer l'onglet" dans l'onglet souhaité
2. Saisissez le nouveau nom dans la boîte de dialogue
3. Le nom est automatiquement sauvegardé et restauré au prochain lancement

### Envoi de messages

1. Assurez-vous que le serveur est démarré
2. Assurez-vous qu'un client est connecté
3. Allez dans l'onglet de la trame souhaitée
4. Cliquez sur "Envoyer cette trame"

### Journal des messages

Le journal affiche :
- Les messages reçus des clients
- Les messages envoyés
- Les événements du serveur (connexion/déconnexion des clients)
- Les erreurs éventuelles

## Compilation

```bash
cd HL7Simulator
dotnet build
```

## Exécution

```bash
cd HL7Simulator
dotnet run
```

Ou directement depuis Visual Studio en appuyant sur F5.

## Configuration

La configuration est automatiquement sauvegardée dans :
```
%APPDATA%\HL7Simulator\config.json
```

Cette configuration contient :
- L'adresse IP du serveur
- Le port d'écoute
- Les 4 trames personnalisées
- Les noms personnalisés des onglets

## Protocole MLLP

Le serveur utilise le protocole MLLP standard avec :
- Caractère de début de bloc (SOB): `0x0B`
- Caractère de fin de bloc (EOB): `0x1C`
- Caractère de retour chariot (CR): `0x0D`

Format: `<SOB>message HL7<EOB><CR>`

## Bibliothèques utilisées

- .NET 8.0
- Windows Forms
- HL7-dotnetcore 2.39.1

## Architecture

- **Configuration.cs**: Gestion de la configuration et persistance JSON (inclut noms d'onglets)
- **HL7Server.cs**: Serveur TCP avec support MLLP et parsing HL7
- **WinMain.cs**: Interface utilisateur avec onglets et logique d'application (notation hongroise)
- **Program.cs**: Point d'entrée de l'application

## Code Style

Le code utilise la notation hongroise pour les variables :
- `m_` : Membres de classe (ex: `m_server`, `m_config`)
- `str` : String (ex: `strMessage`, `strFrameName`)
- `int` : Integer (ex: `intPort`, `intTabNumber`)
- `btn` : Button (ex: `btnStartServer`)
- `txt` : TextBox (ex: `txtIpAddress`)
- `lbl` : Label (ex: `lblPort`)
- `grp` : GroupBox (ex: `grpConnection`)
- `tab` : TabControl (ex: `tabFrames`)
- `tbp` : TabPage (ex: `tbpFrame1`)
