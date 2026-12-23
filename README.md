# QtCreator-Portable

Lanceur C# natif et guide pour rendre Qt Creator 100 % portable sous Windows.

## Fonctionnalités
* **Exécutable natif sans console :** Binaire graphique compilé via `csc.exe` sans ouverture d'invite de commandes (`/target:winexe`).
* **Configuration isolée :** Force `-settingspath` vers `Data\Settings\` et redirige `APPDATA`, `LOCALAPPDATA`, `XDG_*` et `TEMP` dans un dossier local `Data\`. Aucune trace laissée sur le PC hôte ni dans le Registre Windows.
* **Support du glisser-déposer :** Transmet automatiquement les fichiers ou projets glissés sur `QtCreator_Portable.exe`.

## Préparation

### 1. Récupérer les fichiers de Qt Creator (sans installation)
1. Rendez-vous sur la page des [Releases officielles de Qt Creator](https://github.com/qt-creator/qt-creator/releases).
2. Dans la section **Assets**, téléchargez l'archive `.7z` pour Windows (ex. `qtcreator-windows-x64-msvc-*.7z`).
3. Extrayez tout le contenu de cette archive (`bin\`, `lib\`, `share\`, etc.) dans un dossier nommé `App\`.

### 2. Structure des dossiers
Créez un dossier racine (ex. `QtCreator_Portable\`) et placez-y :
* `App\` : Les fichiers extraits de Qt Creator (contenant `bin\qtcreator.exe`).
* `launcher.cs` : Le code source du lanceur.
* `extract.cs` : L'utilitaire natif d'extraction de l'icône haute résolution.
* `build.bat` : Le script de compilation automatique (extrait l'icône directement depuis `qtcreator.exe`).

### 3. Compiler le lanceur `.exe`
Double-cliquez simplement sur **`build.bat`** pour générer **`QtCreator_Portable.exe`** avec son icône officielle intégrée.

Vous pouvez ensuite supprimer `launcher.cs`, `extract.cs` et `build.bat`.

