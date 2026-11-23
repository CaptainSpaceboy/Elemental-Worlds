# Elemental Worlds
Link to itch.io page and download: [https://itch.io/jam/touhou-pride-4/rate/1590164](https://itch.io/jam/touhou-pride-4/rate/1590164))
## Synopsis
This was my submission for the [fourth Touhou Pride Jam](https://itch.io/jam/touhou-pride-4/). 

It is (or at least, was intended to be*) a precision platformer akin to Celeste.

*: If you look at the comments, a lot of people found it to be a rage game instead. Perhaps having a Celeste / Hollow Knight player as my main playtester was not a good idea

## Controls:
- WASD (A and D to move left / right)
- Space to Jump
- Left Click (with Hakkero): Dash in opposite direction of mouse cursor
- Right Click (with Hakkero): Shoot a projectile

# Competency Claims:

## Competency: Interaction Loops - Mastered

#### Evidence:
Main Coding Evidence: [LevelManager](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/LevelManager.cs), especially the Respawn(), Save(), and Load() functions

Demonstration: Youtuber’s playthrough of my game: https://youtu.be/HTjmFUme_6Q?si=kauC6OGbMuuPq8E9&t=768. (timestamps explained below)

Other Evidence: [Death](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/Death.cs), [PlatformManager](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/PlatformManager.cs)



#### Explanation:
For this game, I implemented a room-based respawn system (like Celeste) instead of a standard side scrolling platforming system. The room-based system gives the game a more segmented feel, with the player only having to overcome one obstacle each time instead of a long, difficult journey as seen in platformers like Mario or rage games like Getting Over It. The segmented feel also gives the player more satisfaction upon completing an obstacle, since the camera shifts when the room is complete. If it were a standard scrolling system, completing the obstacle may not feel as satisfying due to the lack of feedback.

The room-based respawn system also allows for easier save states. If the player is stuck on a room, they can leave the game for a bit (to calm down, etc) and reload it back on the same room.

I also did not have any death animation since I knew the player would die a lot, so adding a death animation may lead to more frustration.

Notable timestamps for demonstration: 
17:54 (https://youtu.be/HTjmFUme_6Q?si=g3nQgKIN-2JV9UkN&t=1074) Player repeatedly says “5 more attempts starting now”, showing that they recognize the difficulty and have a slight want to give up, with a greater want of wanting to complete it. 
19:00 (https://youtu.be/HTjmFUme_6Q?si=IEVftqkNGe8oHFtC&t=1140) Player, audibly frustrated, finally completes the level, and has a very happy clapping celebration during the stage transition audio.
19:36 (https://youtu.be/HTjmFUme_6Q?si=IEVftqkNGe8oHFtC&t=1176) Player sees a really hard obstacle, thinks it’s impossible, and then completes it within a few tries, showcasing how a room based system can help alleviate the difficulty of hard levels (can fail 1000 times, but you just have to do it once!)


## Competency: Interaction Design - Mastered (Writeup WIP)


