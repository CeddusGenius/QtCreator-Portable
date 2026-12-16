# QtCreator-Portable

Lanceur C# natif et guide pour rendre Qt Creator 100 % portable sous Windows.

## Fonctionnalités
* **Exécutable natif sans console :** Compilé en exécutable Windows via `csc.exe` (`/target:winexe`), sans aucune fenêtre CMD au démarrage.
* **Isolation complète :** Force `-settingspath` vers `Data\Settings\` et redirige `APPDATA`, `LOCALAPPDATA`, `XDG_*` et `TEMP` dans un dossier local `Data\`. Aucune trace laissée sur le PC hôte ni dans le Registre Windows.
* **Support du glisser-déposer :** Transmet automatiquement les fichiers ou projets glissés sur `QtCreator_Portable.exe`.

## Préparation

### 1. Récupérer les fichiers de Qt Creator (sans installation)
Téléchargez l'installateur officiel [Qt Creator](https://qt.io) ou récupérez directement les archives `.7z` brutes dans le sous-dossier `installer_source/` du serveur officiel, puis extrayez le contenu (`bin\`, `lib\`, `share\`, etc.) dans un dossier `App\`.

### 2. Structure des dossiers
Créez un dossier racine (ex. `QtCreator_Portable\`) et placez-y :
* `App\` : Les fichiers de Qt Creator (contenant `bin\qtcreator.exe`).
* `launcher.cs` : Le code source du lanceur.
* `build.bat` : Le script de compilation automatique (extrait l'icône directement depuis `qtcreator.exe`).

### 3. Compiler le lanceur `.exe`
Double-cliquez simplement sur **`build.bat`** pour générer **`QtCreator_Portable.exe`** avec son icône officielle intégrée.

Vous pouvez ensuite supprimer `launcher.cs` et `build.bat`.
