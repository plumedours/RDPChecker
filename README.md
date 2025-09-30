# RDP Checker

---

## 🇫🇷 Présentation (Français)

### 📌 Description
**RDP Checker** est une application Windows (WinForms, .NET 9) permettant de :
- Sélectionner un poste (par nom ou adresse IP) dans une liste gérée par l’utilisateur.
- Vérifier si une connexion RDP est déjà active sur ce poste.
- Afficher un message d’information clair : poste occupé ou disponible.
- Proposer un bouton **Se connecter en RDP** si le poste est libre.
- Gérer dynamiquement la liste des postes grâce à un fichier de configuration JSON (ajout, modification, suppression directement depuis l’application).
- Basculer l’interface entre plusieurs langues (FR/EN), avec possibilité d’ajouter d’autres traductions.

### ⚙️ Fonctionnalités principales
- **Vérification RDP** : indique si une session est active sur la machine choisie.  
- **Connexion RDP** : lance automatiquement le client Windows `mstsc.exe` si le poste est libre.  
- **Gestion des postes** : menu permettant d’ajouter, modifier et supprimer les adresses IP ou noms de poste.  
- **Traductions dynamiques** : menu “Langue” pour passer de FR à EN (ou autre).  

### 🛠️ Prérequis
- Windows 10 ou supérieur (x64).
- .NET 9 Desktop Runtime (si non inclus dans le package).
- Droits suffisants pour lancer une connexion RDP (via `mstsc.exe`).

### 📂 Installation
1. Télécharger la dernière version depuis la section [Releases](https://github.com/plumedours/RDPChecker/releases).  
2. Extraire l’archive `.zip` dans un dossier de votre choix.  
3. (Optionnel) Ajouter une exclusion antivirus si nécessaire.  
4. Lancer l’application avec **`RDPChecker.exe`**.

### ▶️ Utilisation
1. Ouvrir l’application.  
2. Choisir un poste dans la liste déroulante ou en créer une nouvelle via le menu.  
3. Cliquer sur **Vérifier** pour savoir si une connexion RDP est active.  
   - Si le poste est libre : message vert + bouton **Se connecter** activé.  
   - Si le poste est occupé : message rouge + bouton désactivé.  
4. Utiliser le menu **Outils** pour gérer la liste des adresses IP.  
5. Utiliser le menu **Langue** pour changer la langue de l’interface.  

---

## 📢 Auteur
Développé par **Maxime Bory**.  
GitHub : [https://github.com/plumedours](https://github.com/plumedours)  

---

### 💖 Me soutenir
Appréciez-vous mon travail ? Vous pouvez m’encourager en [m’offrant un café sur Ko-fi](https://ko-fi.com/borymaxime).
Merci beaucoup pour votre soutien ! ☕✨

---

## 🇬🇧 Presentation (English)

### 📌 Description
**RDP Checker** is a Windows application (WinForms, .NET 9) that allows you to:
- Select a workstation (by name or IP address) from a user-managed list.
- Check if an active RDP connection is already open on that workstation.
- Display clear information: whether the workstation is busy or available.
- Provide a **Connect via RDP** button if the workstation is available.
- Manage the workstation list dynamically via a JSON configuration file (add, edit, delete directly from the app).
- Switch the interface language between French and English, with support for adding custom translations.

### ⚙️ Key Features
- **RDP Check**: indicates if a remote session is active on the selected machine.  
- **RDP Connection**: automatically launches Windows `mstsc.exe` client if available.  
- **Workstation management**: menu options to add, edit and delete IP addresses or hostnames.  
- **Dynamic translations**: “Language” menu to switch between FR and EN (or more).  

### 🛠️ Requirements
- Windows 10 or higher (x64).
- .NET 9 Desktop Runtime (if not included in the package).
- Proper permissions to launch RDP connections (via `mstsc.exe`).

### 📂 Installation
1. Download the latest release from the [Releases](https://github.com/plumedours/RDPChecker/releases) section.  
2. Extract the `.zip` archive into a folder of your choice.  
3. (Optional) Add an antivirus exclusion if necessary.  
4. Run **`RDPChecker.exe`**.

### ▶️ Usage
1. Launch the application.  
2. Select a workstation from the dropdown list.  
3. Click **Check** to see if an RDP session is active.  
   - If available: green message + **Connect** button enabled.  
   - If busy: red message + button disabled.  
4. Use the **Tools** menu to manage workstation addresses.  
5. Use the **Language** menu to switch between interface languages.  

---

## 📢 Author
Developed by **Maxime Bory**.  
GitHub: [https://github.com/plumedours](https://github.com/plumedours)  

---

### 💖 Support me
Enjoying my work? You can support me by [buying me a coffee on Ko-fi](https://ko-fi.com/borymaxime).
Thank you so much for your support! ☕✨

---