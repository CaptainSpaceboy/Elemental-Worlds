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

Demonstration: Youtuber’s playthrough of my game: [https://youtu.be/HTjmFUme_6Q?si=kauC6OGbMuuPq8E9&t=768](https://youtu.be/HTjmFUme_6Q?si=eoCeB1RhJXSgdALm&t=768). (timestamps explained below)

Other Evidence: [Death](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/Death.cs), [PlatformManager](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/PlatformManager.cs)



#### Explanation:
For this game, I implemented a room-based respawn system (like Celeste) instead of a standard side scrolling platforming system. The room-based system gives the game a more segmented feel, with the player only having to overcome one obstacle each time instead of a long, difficult journey as seen in platformers like Mario or rage games like Getting Over It. The segmented feel also gives the player more satisfaction upon completing an obstacle, since the camera shifts when the room is complete. If it were a standard scrolling system, completing the obstacle may not feel as satisfying due to the lack of feedback.

The room-based respawn system also allows for easier save states. If the player is stuck on a room, they can leave the game for a bit (to calm down, etc) and reload it back on the same room.

I also did not have any death animation since I knew the player would die a lot, so adding a death animation may lead to more frustration.

Notable timestamps for demonstration: 
17:54 (https://youtu.be/HTjmFUme_6Q?si=g3nQgKIN-2JV9UkN&t=1074) Player repeatedly says “5 more attempts starting now”, showing that they recognize the difficulty and have a slight want to give up, with a greater want of wanting to complete it. 
19:00 (https://youtu.be/HTjmFUme_6Q?si=IEVftqkNGe8oHFtC&t=1140) Player, audibly frustrated, finally completes the level, and has a very happy clapping celebration during the stage transition audio.
19:36 (https://youtu.be/HTjmFUme_6Q?si=IEVftqkNGe8oHFtC&t=1176) Player sees a really hard obstacle, thinks it’s impossible, and then completes it within a few tries, showcasing how a room based system can help alleviate the difficulty of hard levels (can fail 1000 times, but you just have to do it once!)


## Competency: Interaction Design - Mastered

#### Evidence: 
- [Jump function](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/7a8d488a190e6c1a01a1c81eb8e5372c8528d216/Assets/Scripts/PlayerController.cs#L266) and [Jump Region](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/7a8d488a190e6c1a01a1c81eb8e5372c8528d216/Assets/Scripts/PlayerController.cs#L85) in [Player Controller](github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/PlayerController.cs)
- [Spark Region](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/7a8d488a190e6c1a01a1c81eb8e5372c8528d216/Assets/Scripts/PlayerController.cs#L179) in [Player Controller](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/PlayerController.cs)
- [CompleteLevel.cs](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/CompleteLevel.cs)
- [RotateAround](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/RotateAround.cs)

Demonstration: Youtuber's Playthrough: [https://youtu.be/HTjmFUme_6Q?si=eoCeB1RhJXSgdALm&t=1129](https://youtu.be/HTjmFUme_6Q?si=eoCeB1RhJXSgdALm&t=1129)

#### Explanation:

I wanted to have most actions the player made to have clear feedback and for the player to have precise yet forgiving controls. For feedback, most player actions like shooting, jumping, and "sparking" (dashing) have sounds. I chose to make the spark shake the screen slightly, since it's supposed to be the most impactful of the three actions. Sparks also emit more obvious particles than jumping, since I wanted to make it clear that that is the meat of the game's movement.

In addition to particles and sounds giving game juice, I also implemented a few forgiving mechanics to make the game less of a rage game, with the most notable one being [CoyoteTime](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/7a8d488a190e6c1a01a1c81eb8e5372c8528d216/Assets/Scripts/PlayerController.cs#L106), allowing the player to still make a normal jump and not consume their double jump if they slightly mistime it.

A few other elements were implemented for feedback and game juice, like the Hakkero [rotating around](https://github.com/CaptainSpaceboy/Elemental-Worlds/blob/main/Assets/Scripts/RotateAround.cs) the player to indicate where they would shoot / dash from and the game pausing slightly and a happy jingle playing when the player completes a level. The demonstration perfectly shows the latter, as the player is able to take their hands off the game and clap, as it is clear they beat the level through the feedback. I think that if this sequence weren't in the game, it would be a lot less satisfying to finish the level (the biggest problem is that the player wouldn't have any downtime to celebrate), so I do think that it was a good decision to add; even in a relatively unpolished state (no text, simply just pausing + a melody), it still gave room for the player to have a positive reaction.

## Competency: Evaluation and Iteration - Mastered

#### Evidence:
- Demonstration: https://youtu.be/HTjmFUme_6Q?si=PiNEtl_gfeskby64&t=1350 (Player quits on this level)
- Comments from the Jam: https://itch.io/jam/touhou-pride-4/rate/1590164
- Notably:
  -  Positive Comments:
    - "The core mechanic is pretty rad. The levels are perfectly tailored too so that was a good challenge."
    - "it's nice. rough around the edges in almost every way, but it's got that flash game charm. the mini-hakkero being mouse based reminds me a bit of the platforming in No Time to Explain, with the player controlling closer to Celeste. a nice foundation."
  - Negative Comments:
    - Many complaints on how you can backtrack rooms on accident
    - "It feels like the game expects me to pull quick trick shot maneuvers with it while in reality it is a really imprecise feeling control scheme because of how long it takes to actually maneuvar, both in general and to keep up with the players current position."
    - "I also couldn't get past the final room of the Metal Element room, as it required far too many precise mouse movements far too quickly for me to handle."
    - "If you were making a rage game, thumbs up, goals met and the above issues are likely intended. If you werent, please take mind to the above."

##### Explanation:

From feedback, it is clear that the players found the game much more challenging than I intended. I wanted the game to be "tutorial-less", beyond controls being given in the tutorial room. The first room was intended to teach the player wall jumping and double jumping (succeeded, 13:20 in the video). A room after was intended to teach the player that preplacing cursor can help a lot (succeeded, 15:14 in the video)

However, I don't think it was clear that both dashing and getting on orb resets double jumps, and the rooms that I thought would teach that were simply challenging obstacles. Thus, if I were to iterate again, I think I would add either in-depth tutorials or more well-designed levels to teach specific mechanics implicitly.

For the feedback on the controls, I think potential iterations on it face a dilemma: both positive and negative comments exist for the control scheme and mechanic. For potential iterations, I think I would add the following:
- A control scheme selector for PC. Some people liked the mouse based system, while other's would've preferred if the hakkero stayed fixed until the mouse moves. A control scheme selector allows for a middle ground where both playstyles can be enjoyed
- **Controller Support**: Upon reading the comments on the controls being unruly, I thought that the controls may be a lot easier using dual sticks as opposed to keyboard and mouse. This would make the inconvenience of swinging your cursor across the screen irrelevant. I originally didn't want it to be controller-based, since I was worried the game would become "Celeste but you dash opposite your input direction." Now, I do think I would add it, since the later levels would still support the more hectic flick-based gameplay that I wanted (i.e, levels where you need to shoot in one direction, but dash in the same direction would require a 180 turn with the hakkero with both control schemes).

