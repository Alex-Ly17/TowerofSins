# Granny Rampage
Prototype for a third-person beat 'em up game featuring melee combat, progressing difficulty, three unique AI enemies, with an arcade style score and timer. 

## Mechanics 
Melee Combat: 3-Hit Combo involving differing animations, and scaling damage.
<img width="1280" height="720" alt="MeleeCombat" src="https://github.com/user-attachments/assets/11f739d7-71f1-4f67-8e21-bf25c377f242" />

Score: Keep track of progress with a score, saved after every play-through. Try to beat your highscore!
<img width="1280" height="720" alt="Score" src="https://github.com/user-attachments/assets/7dc46128-e86c-428c-8740-c9fe631291f9" />

Progressing Difficulty: As player score increases, so does difficulty, leading to increasingly difficult NPCs that spawn, and more of them.
<img width="1280" height="720" alt="ProgressingDifficulty" src="https://github.com/user-attachments/assets/a1b3d158-f63c-47fe-b84b-8f6e82c5496f" />

Dodge: Roll to avoid damage. 
<img width="1280" height="720" alt="Dodge" src="https://github.com/user-attachments/assets/ea6ac93b-1c8c-4949-9737-6bac158fb2ee" />

Medicine Drop: Low on Health? Pick up the medicine drop to restore HP, and also gain score.
<img width="1280" height="720" alt="MedicineDrop" src="https://github.com/user-attachments/assets/07743acc-33fa-4a32-b9c2-9dc8b4bdc935" />

Normal Women: Passive NPC that flees upon taking damage.
<img width="1280" height="720" alt="NormalWomen" src="https://github.com/user-attachments/assets/3cc6c65e-7748-4a1d-bbb4-8b8ff8d92859" />

Normal Man: Neutral NPC that becomes hostile upon taking damage.
<img width="1280" height="720" alt="NormalMan" src="https://github.com/user-attachments/assets/8c46221a-9f80-4135-9c2a-6b90788d03d8" />

Medicine Man: Hostile NPC that attacks player. Also makes a beeline straight for medicine drops, stealing them from players and reducing their score as well.
<img width="1280" height="720" alt="MedicineMan" src="https://github.com/user-attachments/assets/74b9791e-71e4-4ab9-946d-7e68fabbdd21" />

## Architecture Summary
├── assets/             # Unity editor files

│   ├── Audio/          # Storage for all audio files

│   ├── Characters/     # Storage for all character models

│   ├── Models/         # Storage for environmental models and material

│   ├── Prefabs/        # Reusable prefabs for environment, enemies

│   ├── Scenes/         # Contains the two different game scenes

│   ├── Scripts/        # All scripts used for gameplay

│   ├──    ├── EnemyScripts/       # Scripts used for enemy logic

│   ├──    ├── GameScripts/        # Scripts used for game logic

│   ├──    ├── PlayerScripts/      # Scripts used for player logic

│   ├──    ├── PlayerInput/        # Script used for input system

│   ├── Shaders/        # Assets pertaining to the hit-flash shader

│   ├── User Interface/    # Storage for user interface assets

│   ├── Ground          # Data for the terrain component

│   ├── Input Actions   # Data for player input actions

│   ├── Player Character Animated Controller  # Data for player animations



## Instructions for Running
Download the Unity files, and create a build to download the exe. 



