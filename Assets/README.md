# SpeedPunk (Introduction to Game Programming – Project 1)

SpeedPunk is an endless runner that's an extension to an Unity's tutorial game. This document explains its usage and codebase.

## Table of Contents

1. [Quickstart](#quickstart)
2. [Features](#features)
    - [Controls](#controls)
    - [Options](#options)
    - [How To Play Screen](#how-to-play-screen)
    - [Menus](#menus)
      - [Main Menu](#main-menu)
      - [Pause Menu](#pause-menu)
      - [Game Over Menu](#game-over-menu)
    - [Difficulty](#difficulty)
    - [Collectibles](#collectibles)
      - [Coins](#coins)
      - [PowerUps](#powerups)
3. [Project Structure](#project-structure)
4. [Scripts](#scripts)
5. [What Could Be Improved?](#what-could-be-improved?)

## Features
### Controls

The controls in the tutorial were pretty – basic (duh!). As a hardcore platformer, this won't stand! The jumping was heavily modified in the following ways:

- The Unity's `InputManager` was switched to now recommended `InputSystem` approach.
- The jump now has a dynamic height, meaning the longer you press the jump, the higher the character can jump at maximum. This is implemented via Super Mario -style jump logic, where while jump is pressed, the gravity is lesser and when either the jump is released or the top arc has been reached, the gravity gets reset. There are small adjustments also on how the impulse is added with small additional forces: At the exact moment of jump there's a tiny bit of linear upward velocity in addition to the impulse. There's also another additional small amount of upward force that is applied when the jump is held.
- The jump is now buffered, meaning that you can activate a jump if you press slightly before hitting the ground, which makes it feel much better. This is implemented via a jump buffer timer.

### Options

There are now options that are used to adjust the game's music/sound. These are basically divided into toggles and sliders for `Master`, `Music` and `SFX`. The state of the options get saved to the player preferences, so the state of them remains when the game is rebooted.

### How To Play Screen

Just a very basic sceen with a lame story and basic controls. Well it's better than nothing, right? A proper screen would look nicer and would probably go much more into detail of what collectibles are, etc.

### Menus

Of course we need menus! This game has tree types of menus:

- Main Menu
- Pause Menu
- Game Over Menu

#### Main Menu

This gives you the options to:

- start the game (switches to the Gameplay-scene)
- view How To Play -screen
- enter Options-screen
- exit the game

#### Pause Menu

This gives you the options to:

- return to the game
- restart the game
- enter Options-screen
- return to the Main Menu

#### Game Over Menu

This gives you the options to:

- restart the game
- enter Options-screen
- return to the Main Menu

### Difficulty

Difficulty is dynamic and is controlled by the [SpawnManager][8]. The difficulty increases after every 10 obstacles in the following way:

- `GameplayManager:Speed` (initial `24`) gets increased by `2` by each level
- The minimum and maximum rate of the spawned objects gets reduced by `0.15 * difficulty` each level (minimum starts with `2` and the maximum `4`). A minimum rate has a floor of `1.3` and maximum `3`. These are in seconds. 
- The distance between the player and the spawned objects gets reduced by one metre per level (initial `35`, minimum `25`)

The objects that are spawned are controlled by a list of SpawnEntries that define the used prefab and its weight. The weight denotes how common the object is relative to others. The probability of spawning is roughly: 

$$
\frac{weight_{object}}{weight_{total}}
$$

Three different objects are spawned during gameplay:

- Obstacle (weight `4`)
- Coin (weight `5`)
- PowerUp (weight `1`)

### Collectibles
#### Coins

Adds a 100 points to your score. Spawns at variable height.

#### PowerUps (Heart)

Gives you a double jump. Does not stack so you'll only hold onto one at a time. Spawns at variable height.

## Quickstart

To get the game into a runnable state:

1. Import the SpeedPunk asset package from `Assets > Import Package > Custom Package` and select the SpeedPunk package from where you downloaded it to.
2. Set up the expected scene structure from `File > Build Profiles > Scene List` and remove the `SampleScene` if it exists in the list. Then add the `MainMenu` first and then `Gameplay` from the `Scenes`-folder. Make sure the `MainMenu` is the first scene on the list to ensure the correct UI-flow.
3. Run the game!

## Project Structure

All the relevant files will be imported into the `Assets`-folder. The names are self-explanatory:

```
├───Animations
├───Materials
├───Models 
├───Prefabs 
├───Scenes  
├───Scripts 
├───Settings
├───Sound
│   ├───Music
│   └───SFX
├───TextMesh Pro
│   ├───Fonts
│   ├───Resources
│   │   ├───Fonts & Materials
│   │   ├───Sprite Assets
│   │   └───Style Sheets
│   ├───Shaders
│   └───Sprites
└───Textures
```

## Scripts

The scripts are categorized in this table:

| Class Name                 | Description |
|----------------------------|-------------|
| [Utils][1]                 | a static class for common utilities |
| [MainMenuManager][2]       | a manager class for main menu's callbacks |
| [AudioManager][3]          | a singleton for containing/saving/loading a global state for audio options |
| [OptionsController][4]     | a controller for all the UI elements on the options screen |
| [SubMenuPanel][5]          | a reusable script for panels that can be opened from a parent panel |
| [BackBtn][6]               | a reusable script for buttons that lead back to the parent panel (used by `SubMenuPanel`) |
| [GameplayManager][7]       | a manager class for the gameplay scene (callbacks and state) |
| [SpawnManager][8]          | a manager class for bookkeeping the spawned objects according to the difficulty |
| [PlayerController][9]      | a controller for the player character |
| [MoveLeft][10]             | a general script for moving objects (collectibles, obstacles, background) left |
| [BackgroundController][11] | a script that resets background's location after moving over the bounds |
| [Obstacle][12]             | a script that bookkeeps the global count of obstacles (used for the obstacle indicator) |
| [Collectible][13]          | a script for rotating the collectibles |

## What Could Be Improved?

Of course this is a mini project – So a lot! – But the main things that nag me currently are:

- The collectibles do not stand out well enough against the background!
- There should be more powerups!
- The graphics and audio are all premade assets so the game lacks PERSONALITY and SOUL! 
- The algo on how the next object is spawned could be optimized (and mayyybe I'll get to that later, MWAHAHAHAHAHA!!!)
- I kinda wished for a live system, but maybe on the next iteration?
- Scenes could use transition effects
- The gamescreen behind the menu during pause and game over screens should go blurry, because the HUD text looks annoying in the background while in menus
- You can adjust music volume in the menu, but the menu does not have music playing while adjusting, so it's kinda difficult to do there. Same with SFX of course!


[1]:  ./Scripts/Utils.cs
[2]:  ./Scripts/MainMenuManager.cs
[3]:  ./Scripts/AudioManager.cs
[4]:  ./Scripts/OptionsController.cs
[5]:  ./Scripts/SubMenuPanel.cs
[6]:  ./Scripts/BackBtn.cs
[7]:  ./Scripts/GameplayManager.cs
[8]:  ./Scripts/SpawnManager.cs
[9]:  ./Scripts/PlayerController.cs
[10]: ./Scripts/MoveLeft.cs
[11]: ./Scripts/BackgroundController.cs
[12]: ./Scripts/Obstacle.cs
[13]: ./Scripts/Collectible.cs