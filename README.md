# 🕹️ 2D Platformer

A lightweight 2D platformer built in Unity to showcase core gameplay systems: player movement, scene management, and UI flow.

## 🎮 Overview

Jump, run, and dodge your way through a short level that ends in a win screen.  
The project was created as a coursework deliverable to demonstrate:

* Unity 2D workflows  
* Player character controllers  
* Menu navigation & state management  
* Basic sprite animation

## ✨ Features

* Smooth 2D movement & jumping  
* Start menu → Game → End-screen flow  
* Replay or quit from any game-over state  
* Walking & jumping animations  
* Clean, commented C# scripts

## 🕹️ Controls

| Action     | Key(s)                    |
|------------|---------------------------|
| Move Left  | `A` or `←`                |
| Move Right | `D` or `→`                |
| Jump       | `Space`                   |

## 🧩 Scenes

1. **MainMenu** – Play or Quit  
2. **GameScene-ALU** – Core gameplay  
3. **EndScene** – Win / Replay / Quit

## 🛠️ Tech Stack

* Unity 2021.3 LTS+  
* C# (MonoBehaviour)  

## 📁 Project Layout
Assets/
├── Scenes/
│   ├── MainMenu.unity
│   ├── GameScene-ALU.unity
│   └── EndScene.unity
├── Scripts/
│   ├── PlayerMovement.cs
│   ├── GameManager.cs
│   └── EndGameUI.cs
├── Prefabs/
├── Sprites/
└── UI/


## 🚀 Quick Start

1. Clone or download the repo.  
2. Open the folder as a Unity project (2021.3+).  
3. Press **Play** in the Editor, or build for your target platform.  
4. Use the controls above to reach the end of the level.

## 📜 Script Cheat-Sheet

| Script            | Responsibility |
|-------------------|----------------|
| PlayerMovement.cs | Walk, jump, flip sprite, animate |
| GameManager.cs    | Pause, restart, scene transitions |
| StartGameUI.cs    | “Play” button on MainMenu |
| EndGameUI.cs      | “Replay” / “Quit” buttons on EndScene |

## 👩🏽‍💻 Author

**Branice Kazira**  
Software Engineering Student | Game Developer  

*Created as coursework for [Institution / Course Name].*

## 🏁 Acknowledgments

Unity Docs, instructors, and classmates for feedback and debugging sanity checks.

## 📄 License

This project is provided as-is for educational purposes. Feel free to fork and extend—no external assets are restricted.