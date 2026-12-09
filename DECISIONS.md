# DECISIONS.md





# A short log of the main changes and fixes made during development.

# 

# 2026-11-18 Fixed the on-screen jump button. The input was reset before the player could read it, so I moved the reset to the point where the jump is used.

# 

# 2026-11-18 Fixed the player falling through the goal. The player now stops and enters the level-complete state when reaching it.

# 

# 2026-11-18 Added enemy damage. The player can now defeat enemies by jumping on them, while touching them from the side still causes damage.

# 

# 2026-11-18 Fixed repeated damage from enemies and hazards. They can now damage the player again after the invulnerability period ends.

# 

# 2026-11-18 Fixed enemy patrol settings. LevelSpawner now applies each enemy's patrol radius when it is created.

# 

# 2026-11-18 Added spike hazards and a new coin pickup. Removed the old placeholder fruit.

# 

# 2026-11-19 Added new sprites for the three enemy types. Coins no longer spawn too close to stationary enemies.

# 

# 2026-11-20 Added game sounds for winning, losing, jumping, taking damage, enemy attacks, collecting items and UI clicks. Added pause music control and created the Audio Mixer.

# 

# 2026-11-29 Added visual effects for hits, pickups, death, landing and winning. Added hit-stop, camera shake, sprite flashes and screen effects.

# 

# 2026-12-02 Fixed missing game audio. Added an AudioListener to the Main Camera in both menu and gameplay scenes.

# 

# 2026-12-02 Added Google Mobile Ads support. Banners appear in the menu, interstitial ads can appear after a level, and rewarded ads can give the player a bonus.

# 

# 2026-12-02 Added English, Russian and Kazakh localization. Added a separate font for Kazakh letters because the original pixel font did not support them.

# 

# 2026-12-02 Added keystore files and settings to .gitignore to avoid uploading signing data.

# 

# 2026-12-03 Added a button to watch an ad for a score bonus on the level-complete screen.

# 

# 2026-12-03 Reviewed the main player, enemy, hazard and camera scripts. Removed an unused check from PlayerController2D.

# 

# 2026-12-04 Added a ranged attack for the player. Added a fire button for mobile and keyboard controls, new projectile logic and a shooting sound.

# 

# 2026-12-04 Expanded all three levels with more platforms, pickups and hazards. Also adjusted the level lengths and enemy settings.

# 

# 2026-12-04 Made score useful during gameplay. The player now gets one heart for every 200 points earned.

# 

# 2026-12-04 Reverted the extra enemies after feedback. Kept the longer levels and added platforms, pickups and hazards.

# 

# 2026-12-04 Fixed enemies walking off platforms. They now check for ground ahead before moving.

# 

# 2026-12-04 Changed the Brute's attack into a danger zone that grows, becomes active and then disappears.

# 

# 2026-12-04 Added toxic projectiles for the Brute and kept the Sentinel as the enemy that chases the player.

# 

# 2026-12-04 Fixed weak player attacks. The damage value in PlayerStats was too low, so I updated the attack settings. Also improved projectile collision detection.

# 

# 2026-12-04 Made the player's projectile smaller and changed it to a cyan diamond-shaped effect.

# 

# 2026-12-04 Changed enemy roles: the Sentinel now charges at the player, the Turret creates a danger zone, and the Brute shoots toxic projectiles.

# 

# 2026-12-04 Adjusted enemy attack ranges and cooldowns to match their new roles.

# 

# 2026-12-04 Fixed enemy positions on all levels. Some enemies were placed too close to platform edges, which limited their movement.

# 

# 2026-12-04 Improved the Brute's player detection and attack range so it can notice and shoot the player more reliably.

# 

# 2026-12-04 Increased the movement speed of the Sentinel and Brute.

# 

# 2026-12-04 Fixed the Brute not firing after its aiming animation. It no longer cancels the attack because the player moved during the aiming time.

# 

# 2026-12-04 Fixed the Brute's projectile disappearing immediately. It was spawning inside the Brute, so I moved its spawn position forward.

# 

# 2026-12-08 Changed the Turret's danger zone to work on its own timer. It now appears and disappears regularly, without depending on the player's position or the Turret's direction.

# 

# 2026-12-08 Made two platforms wider and moved the Turrets so the player has enough safe space to land.

# 

# 2026-12-08 Moved a coin away from spikes so the player can collect it safely.

# 

# 2026-12-08 Added moving platforms to all three levels to create extra parkour routes.

# 

# 2026-12-08 Fixed low platforms blocking the player's head. Raised several platforms and moved their pickups and enemies to match.

# 

# 2026-12-08 Moved moving platforms away from spikes and created parkour routes with two platforms and bonus coins.

# 

# 2026-12-08 Changed the rewarded ad on the game-over screen into a revive. The player can watch an ad to get one extra chance per level attempt.

# 

# 2026-12-08 Made menu music and level music sound different. Removed the old shared music loop and created separate themes.

# 

# 2026-12-08 Added a short story to the game menu and level start.

# 

# 2026-12-08 Replaced the short level captions with a full-screen intro sequence. Added a skip button and made the intro play only once per save.

# 

# 2026-12-08 Added a final story sequence and a results screen with the run score and best score.

# 

# 2026-12-08 Added a total score for the full run. It now keeps adding points while the player moves from one level to the next.

# 

# 2026-12-08 Added Memory Fragments as optional collectibles and created an Archive screen in the main menu.

# 

# 2026-12-08 Removed the ticking sound from the level music because it became annoying during longer play sessions.

# 

# 2026-12-08 Removed the ending cutscene. The final level now uses the same completion panel as the other levels, with the final results still shown.

# 

# 2026-12-08 Fixed the final level button label. It now says MENU instead of NEXT LEVEL when there is no next level.

# 

# 2026-12-08 Improved the Archive screen with a scrollbar and a dark background so the text is easier to read.

# 

# 2026-12-09 Fixed moving platforms getting stuck on Level 1. They were colliding with each other, so I changed the passenger check and adjusted the platform movement.

# 

# 2026-12-09 Removed the Memory Fragment and Archive feature completely, including its collectibles, scripts, UI and saved data.

# 

# 2026-12-09 Added a new ending. The player must collect all 25 coins across the three levels to launch the ship into space.

# 

# 2026-12-09 Replaced the old ending art with a rocket, flame, launch area and space background.

# 

# 2026-12-09 Added coin tracking across all levels. The ending now checks the actual collected coins instead of the score, so ad bonuses cannot unlock it.

# 

# 2026-12-09 Added a rocket launch sequence with captions, animation and a skip button. Players who do not collect every coin see a message showing their progress instead.

# 

# 2026-12-09 Replaced the hand-drawn ship, engine flame and space background with licensed CC0 pixel-art assets. Updated the scene layout to fit the new sprites.

# 

# 2026-12-09 Fixed the ship and space images not showing correctly. Recreated the sprite references and updated them in the scenes.

