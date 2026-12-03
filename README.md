<div align="center">

# 🚗 Roue Libre

**Un jeu d'aventure à la troisième personne : retrouve les pièces manquantes, répare la voiture et fuis avant la fin du temps.**

![Unity](https://img.shields.io/badge/Unity-6-black?logo=unity&logoColor=white)
![Render Pipeline](https://img.shields.io/badge/Pipeline-URP-blue)
![Langage](https://img.shields.io/badge/Langage-C%23-239120?logo=csharp&logoColor=white)
![Plateforme](https://img.shields.io/badge/Plateforme-Windows-0078D6?logo=windows&logoColor=white)
![Statut](https://img.shields.io/badge/Statut-Version%20finale-success)

</div>

---

## 📖 Table des matières

1. [Description](#-description)
2. [Aperçu du jeu](#-aperçu-du-jeu)
3. [Contrôles](#-contrôles)
4. [Les niveaux](#-les-niveaux)
5. [Fonctionnalités](#-fonctionnalités)
6. [Technologies](#-technologies)
7. [Structure du projet](#-structure-du-projet)
8. [Scripts principaux](#-scripts-principaux)
9. [Le système d'événements de collision (CES)](#-le-système-dévénements-de-collision-ces)
10. [Installation et lancement](#-installation-et-lancement)
11. [Générer le build Windows](#-générer-le-build-windows)
12. [Crédits et sources](#-crédits-et-sources)
13. [Utilisation d'outils d'IA](#-utilisation-doutils-dia)
14. [Licence](#-licence)
15. [Auteur](#-auteur)

---

## 🎮 Description

**Roue Libre** est un jeu 3D à la troisième personne réalisé dans le cadre du cours **Interactivité ludique** (Cégep). Le joueur incarne un survivant dans un monde post-apocalyptique. Sa voiture est en panne : il manque des pièces. Il doit explorer la carte, **retrouver toutes les pièces**, les rapporter à la voiture et la **réparer avant la fin du compte à rebours de 5 minutes**.

Le jeu compte **3 niveaux** de difficulté croissante : plus on avance, plus il y a de pièces à trouver.

> Ce projet est le prolongement du prototype **Protolude**, réalisé plus tôt dans la session.

---

## 🕹️ Aperçu du jeu

| Écran | Description |
|---|---|
| **Menu principal** | Fond animé avec défilement parallaxe, titre avec police personnalisée, boutons **JOUER**, **CRÉDITS** et **QUITTER**, musique d'ambiance en boucle. |
| **Niveau** | Personnage à la troisième personne, HUD avec compte à rebours, message d'introduction qui s'efface, compteur de pièces et invite d'interaction. |
| **Victoire** | Écran **VICTOIRE** avec un bouton **NIVEAU SUIVANT** (ou retour au menu après le dernier niveau). |
| **Défaite** | Écran **TU AS PERDU** quand le temps est écoulé, avec un bouton pour réessayer le niveau perdu et un bouton pour retourner au menu. |
| **Crédits** | Vidéo de crédits avec un bouton **RETOUR** vers le menu. |

---

## ⌨️ Contrôles

| Action | Touche |
|---|---|
| Se déplacer | `W` `A` `S` `D` |
| Regarder autour | Souris |
| Courir | `Shift` |
| Sauter | `Espace` |
| **Interagir** (ramasser une pièce, réparer la voiture) | **Maintenir `E`** |
| Cliquer sur les boutons des menus | Souris (clic gauche) |

> 💡 **Interaction « maintenir E »** : quand le joueur entre dans une zone, une invite apparaît. En maintenant `E`, un cercle se remplit autour de la touche. Quand il est complet, l'action se déclenche.

---

## 🗺️ Les niveaux

| Niveau | Ambiance | Pièces à trouver | Scène de victoire |
|:---:|---|:---:|---|
| **1** | Ville post-apocalyptique | **1** | `WinNiveau1` |
| **2** | Désert et épaves de voitures | **2** | `WinNiveau2` |
| **3** | Dernier défi | **3** | `WinNiveau3` |

**Boucle de jeu de chaque niveau :**

1. Un message d'introduction apparaît et s'efface après 15 secondes.
2. Le compte à rebours de **5 minutes** démarre. Un son d'horloge de 2 secondes marque le début.
3. Le joueur cherche les pièces (marquées par un cercle rouge lumineux).
4. Chaque pièce se ramasse en **maintenant `E`**, et le compteur du HUD augmente.
5. Quand toutes les pièces sont ramassées, le joueur retourne à la voiture et **maintient `E`** pour la réparer.
6. La scène de victoire se charge, puis le bouton **NIVEAU SUIVANT** mène au niveau suivant.
7. Si le temps tombe à zéro, la scène de défaite se charge et propose de **réessayer** le niveau.

---

## ✨ Fonctionnalités

- 🚶 Personnage à la troisième personne (Starter Assets) avec un modèle **Synty Studios** et la caméra **Cinemachine**.
- ⏱️ Compte à rebours de 5 minutes par niveau, avec fin de partie automatique.
- 🧰 Système d'inventaire : le nombre de pièces requises change selon le niveau.
- 🔴 Pièces marquées par un cercle rouge lumineux (émission HDR et effet *Bloom*).
- ✋ Système d'interaction **« maintenir E »** avec cercle de progression et invite de touche.
- 💬 Message d'introduction avec fondu, différent à chaque niveau (en français).
- 🎬 Scènes de victoire, de défaite et de crédits (avec vidéo).
- 🖼️ Menu animé avec fond en parallaxe et police personnalisée (TextMeshPro).
- 🔊 Ambiance sonore : musique de menu en boucle, son d'horloge au début des niveaux et son de défaite.
- 🧱 Niveaux construits avec un *greyboxing* puis habillés avec des packs d'assets.

---

## 🛠️ Technologies

| Outil | Utilisation |
|---|---|
| **Unity 6** (6000.5.9f1) | Moteur de jeu |
| **Universal Render Pipeline (URP)** | Rendu, matériaux, *Global Volume* et *Bloom* |
| **C#** | Scripts de gameplay |
| **Cinemachine 3** | Caméra à la troisième personne |
| **Input System** | Lecture des touches (`E`, déplacements) |
| **TextMeshPro** | Textes et polices du HUD et des menus |
| **Video Player** | Vidéos de crédits et de scènes de transition |
| **CES (Collider Event System)** | Système maison de déclencheurs par collision, vu en cours |

---

## 📁 Structure du projet

```text
Roue-Libre/
├── Assets/
│   ├── _/
│   │   └── Scripts/            ← Scripts C# du jeu
│   ├── Animations/
│   ├── Fonts/                  ← Polices et assets TextMeshPro
│   ├── Scenes/                 ← Menu, niveaux, victoire, défaite, crédits
│   ├── Sprites/                ← Fonds de menu et éléments d'interface
│   ├── Junk Car Parts/         ← Pièces de voiture (pack externe)
│   ├── SyntyStudios/           ← Packs Synty (ville, personnages…)
│   └── StarterAssets/          ← Contrôleur à la troisième personne
├── Packages/
├── ProjectSettings/
└── README.md
```

### Scènes (ordre dans le *Scene List*)

| # | Scène | Rôle |
|:---:|---|---|
| 0 | `main menu` | Menu principal |
| 1 | `credit_scene` | Crédits en vidéo |
| 2 | `map01` | Niveau 1 |
| 3 | `map02` | Niveau 2 |
| 4 | `map3` | Niveau 3 |
| 5–7 | `WinNiveau1`, `WinNiveau2`, `WinNiveau3` | Écrans de victoire |
| 8–10 | `GameOver1`, `GameOver2`, `GameOver3` | Écrans de défaite (un par niveau) |

---

## 🧩 Scripts principaux

| Script | Rôle |
|---|---|
| `Interaction.cs` | Zone d'interaction « maintenir `E` » : cercle de progression, invite, condition optionnelle (toutes les pièces) et événement `Quand Termine ()`. |
| `Inventaire.cs` | Compte les pièces ramassées, affiche le compteur `Pièces : x/y` et indique si l'inventaire est complet. |
| `ChangerScene.cs` | Charge une scène par son nom (boutons et déclencheurs). |
| `ChangerSceneDelai.cs` | Charge une scène après un délai (ex. 2 s après la réparation de la voiture). |
| `MessageDebut.cs` | Affiche un message au début du niveau avec un fondu, puis le cache. |
| `LibereCurseur.cs` | Libère et affiche la souris dans les menus et les écrans de fin. |
| `QuitterJeu.cs` | Ferme le jeu (et arrête le mode Play dans l'éditeur). |
| `DefilementFond.cs` | Fait défiler les calques du menu pour l'effet de parallaxe. |

### Exemple : le cœur de l'interaction

```csharp
// Extrait simplifié de Interaction.cs
bool permis = !requiertToutesLesPieces || inventaire.EstComplet;
bool appuie = permis && Keyboard.current.eKey.isPressed;

progression = appuie
    ? progression + Time.deltaTime / tempsMaintien
    : 0f;

anneau.fillAmount = progression;     // le cercle se remplit
if (progression >= 1f) quandTermine.Invoke(); // l'action se déclenche
```

---

## 🔔 Le système d'événements de collision (CES)

Le **Collider Event System** (vu en cours) permet de déclencher des actions sans écrire de script, grâce à des zones de collision. Chaque déclencheur est composé de :

- un **événement** (`Entry`, `Presence`, `Exit`) ;
- des **conditions** optionnelles (ex. une variable booléenne) ;
- des **actions** (changer de scène, activer un objet, modifier une variable, etc.).

Dans ce projet, le CES est utilisé pour les transitions de scène et les zones du jeu. Il ne peut pas lire une touche du clavier : c'est pour cela que le script `Interaction.cs` gère l'appui sur `E`.

---

## ▶️ Installation et lancement

### Prérequis

- **Unity Hub** et l'éditeur **Unity 6 (6000.5.9f1)** avec le module *Windows Build Support*.
- Le projet utilise le **Universal Render Pipeline** et le **nouveau Input System**.

### Étapes

1. Clone le dépôt :
   ```bash
   git clone https://github.com/8k1ko/Roue-Libre.git
   ```
2. Ouvre **Unity Hub**, clique sur **Add > Add project from disk** et choisis le dossier cloné.
3. Ouvre le projet avec la bonne version d'Unity et attends l'importation des assets (cela peut prendre quelques minutes la première fois).
4. Ouvre la scène `Assets/Scenes/main menu`.
5. Appuie sur **Play**.

> ⚠️ Si des objets apparaissent en rose ou en violet, ouvre **Window > Rendering > Render Pipeline Converter** et convertis les matériaux vers **URP**.

---

## 📦 Générer le build Windows

1. Ouvre **File > Build Profiles**.
2. Vérifie que **toutes les scènes** sont dans le *Scene List* et que `main menu` est en **première position**.
3. Choisis la plateforme **Windows** et clique sur **Build**.
4. Choisis un dossier de destination, puis lance le fichier `.exe` obtenu.

---

## 🙏 Crédits et sources

Merci aux créateurs dont le travail rend ce jeu possible.

### 🧱 Modèles 3D et environnements

| Asset | Auteur | Utilisation | Source |
|---|---|---|---|
| **POLYGON – City Pack** | Synty Studios | Décor de la ville, bâtiments, véhicules et accessoires | [Unity Asset Store](https://assetstore.unity.com/packages/3d/environments/urban/polygon-city-pack-95214) · [Synty Store](https://syntystore.com/products/polygon-city-pack) |
| **POLYGON – Adventure** *(pack Synty utilisé dans le projet)* | Synty Studios | Personnage et accessoires | [Synty Store](https://syntystore.com/) |
| **Junk Cars & Parts** | Dog Machine | Pièces de voiture à ramasser (piston, roue, radiateur…) | [Unity Asset Store](https://assetstore.unity.com/packages/3d/vehicles/junk-cars-parts-190223) |

### 🧍 Contrôleur et outils Unity

| Asset | Auteur | Utilisation | Source |
|---|---|---|---|
| **Starter Assets – ThirdPerson (URP)** | Unity Technologies | Contrôleur du personnage (déplacements, animations) | [Unity Asset Store](https://assetstore.unity.com/packages/essentials/starter-assets-thirdperson-urp-196526) |
| **Cinemachine** | Unity Technologies | Caméra à la troisième personne | [Documentation Unity](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html) |
| **TextMeshPro** | Unity Technologies | Textes du HUD et des menus | [Documentation Unity](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html) |

### 🖼️ Interface et images

| Asset | Auteur | Utilisation | Licence | Source |
|---|---|---|---|---|
| **Fantasy UI Borders** | Kenney | Cadres et boutons du menu | CC0 (domaine public) | [Kenney sur itch.io](https://kenney-assets.itch.io/fantasy-ui-borders) |
| **Free Pixel City Ruin Backgrounds** | Free Game Assets | Fond du menu et calques du défilement parallaxe | Gratuit (voir la page de l'auteur) | [itch.io](https://free-game-assets.itch.io/free-city-ruin-backgrounds-pixel-art) |

### 🔤 Polices

| Police | Auteur | Utilisation | Licence | Source |
|---|---|---|---|---|
| **Redaction 50 Bold** | MCKL (Jeremy Mickel) et Forest Young | Titres, textes du HUD et des écrans de fin | Police libre (voir la page de l'auteur) | [mckltype.com/redaction](https://mckltype.com/redaction) |

### 🔊 Sons et musique

| Son | Origine | Utilisation |
|---|---|---|
| `Horloge_2s.wav` | Créé pour le projet par synthèse sonore (Python et NumPy) | Tic-tac de 2 secondes au début de chaque niveau |
| `GameOver_4s.wav` | Créé pour le projet par synthèse sonore (Python et NumPy) | Son de défaite dans les scènes de fin |
| `Menu_Ambiance_24s.wav` | Créé pour le projet par synthèse sonore (Python et NumPy) | Musique d'ambiance du menu (en boucle) |

---

## 🤖 Utilisation d'outils d'IA

Conformément à une démarche transparente, voici les outils d'IA utilisés dans ce projet :

- **Claude (Anthropic)** : aide pas à pas pour configurer Unity, écrire et corriger des scripts C#, et créer des sons simples.
- Un **outil d'IA de génération vidéo** : vidéos des scènes de transition et de fin.

Tous les choix de conception, l'assemblage des niveaux et les tests ont été réalisés par l'auteur.

---

## 📄 Licence

Le **code original** de ce projet (scripts C# du dossier `Assets/_/Scripts`) est publié sous **licence MIT** (voir le fichier [`LICENSE`](LICENSE)).

Les **assets tiers** (Synty Studios, Kenney, Junk Car Parts, etc.) restent la propriété de leurs auteurs respectifs et sont soumis à **leurs propres licences**. Ils ne peuvent pas être redistribués séparément du projet.

---

## 👤 Auteur

**Karim Elchooueiri**  
GitHub : [@8k1ko](https://github.com/8k1ko)  
Cours : **Interactivité ludique**, Collège Montmorency  
Enseignant : Jean-François Cartier  
Session : Automne 2025

<div align="center">

⭐ *Merci d'avoir joué à Roue Libre !* ⭐

</div>
