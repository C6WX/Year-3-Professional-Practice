## Itch.io Link
https://c6wx.itch.io/bullet-hell-game-base

## How to run the game
1. Download the ZIP file from Itch.io
2. Extract the ZIP file
3. Open the Data-Driven Ability Prototype application file

## Controls
### Keyboard & Mouse
- Move: WASD
- Ability 1 (Shoot): RMB
- Ability 2 (Sword): LMB
- Dash: Spacebar

### Gamepad
- Move: Left Stick
- Ability 1 (Shoot): RT
- Ability 2 (Sword): LT
- Dash: Lower Button (A for Xbox)

## Status of each task
### Player Controller
To fulfill this task, my game includes player movement with a top down camera that follows, and a dash ability that activates when the player presses space, with a visible cooldown within the UI. All input within the game uses Unity's modern input systems. The game works on both mouse and keyboard as well as gamepad, with the controls for both shown above and in-game. The only thing that I couldn't make work was the final end screen menu which doesn't work on the gamepad. 
### Two Abilities
For this, I implemented a melee attack and a ranged attack. Both attacks use many variables that are easily changeable and accessible within the engine, however I was unable to find the time to make these work from a data asset. Currently it is possible to create a "third ability" from these but the code would have to be duplicated or an abilities values could be changed but then that would overwrite the ability, not create a new one.
### Enemy and Feedback
When the game starts, there is a base enemy in front of the player, with more enemies spawning from spawners over time. This enemy searches for and tracks/follows the player, dealing damage if they come into contact. Both the player and enemy share the same health script, with both accessing and using it in different ways. The two game-feel touches I added consisted of a camera shake, which triggers whenever a player is damaged, and a hit flash that occurs whenever the player or an enemy is damaged but not killed.
## Known issues
- The bullets spawn too far away from the player so they can spawn behind a close enemy.
- The controller is not able to use the game over menu's buttons to restart or quit the game.
- Both abilities could definitely have some balancing work done on them. I originally wanted the sword to be close range and powerful and the gun to be long range and weaker but they don't feel perfect in terms of balancing. 
- The border walls don't stop the player from leaving the designated play area.
- The dash bar won't stay central even with anchor set to lower centre.
- The abilities don't use a data asset as I couldn't find the time that I thought I would have to implement it after everything else I wanted was added.

## Asset Credits
Floor Material: https://assetstore.unity.com/packages/2d/textures-materials/stone/dungeon-floors-and-walls-20-free-samples-280741 <br>
Enemy Attack Sound Effect by <a href="https://pixabay.com/users/daviddumaisaudio-41768500/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=195712">David Dumais</a> from <a href="https://pixabay.com/sound-effects//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=195712">Pixabay</a> <br>
Damaged Sound Effect by <a href="https://pixabay.com/users/phatphrogstudio-54178146/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=544355">Lee</a> from <a href="https://pixabay.com/sound-effects//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=544355">Pixabay</a> <br>
Game Over Sound Effect by <a href="https://pixabay.com/users/freesound_community-46691455/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=6435">freesound_community</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=6435">Pixabay</a> <br>
Gun Sound Effect by <a href="https://pixabay.com/users/eaglaxle-53749042/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=530788">EAGLAXLE</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=530788">Pixabay</a> <br>
Sword Sound Effect by <a href="https://pixabay.com/users/freesound_community-46691455/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=36274">freesound_community</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=36274">Pixabay</a> <br>
Background Music by <a href="https://pixabay.com/users/mondamusic-54713575/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=512837">MondaMusic</a> from <a href="https://pixabay.com/music//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=512837">Pixabay</a>

## Time Spent
16/12/26: 4h 47m <br>
17/12/26: 6h 36m <br>
18/12/26: 20m
Total: 11h 23m


