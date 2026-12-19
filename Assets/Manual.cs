// Summary
/*
This component consistents of a single script for a 3D character controller for the player.
Some requirements of the character controller are
an inputlist
and rigidbody on the player
The character controller allows for basic 3D movement and a basic jump. However these variables can customised through the unity interface.
*/

// Variables
/*
The list of modifiable and changeable variables are
rb (rigidbody) - Used for basic physics for the player
Speed (float) - Determines the player's horizontal speed
Jump (float) - Determines the jump height of the player
Max Jump (float) - Determines the maxium vertical velocity of a player
castDistance (float) - Determines the raycast distance for a player to jump
Ground Layer (Layermask) - Determines what layer is ground for the player jump from.
*/

// Functions
/*
Void start - Enables all actions that have a variable in the action list.
Void update - Checks for player inputs and the player's grounded state for movement and if the player can jump.
Isgrounded - A raycast function that determines if the player is grounded or not. (Requires the layer to be the one assigned as Ground.)
*/

// how to extend
/*
To extend this component, more actions can be added by simply adding a new InputAction variable and adding it to the start function, 
and writting said inputs in their own functions or in the start or update functions.
*/