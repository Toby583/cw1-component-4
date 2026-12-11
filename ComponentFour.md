**COMPONENT FOUR - DIALOGUE**

Creator: Toby Edney

**Overview**

This component provides a simple working dialogue ui that you can use to interact with NPCs. You provide what the line is, your response, and what happens depending on your response.

## How It Works

This component uses one script: `Dialogue`. - 

Uses if statements and a coroutine to present an NPC dialogue line and the ability to choose (within the initial code) yes or no.

## Setup & Usage

This component requires TMPro installed.

Place the `Dialogue Canvas` into the Hierarchy
- The dialogue script requires the UI (`"Dialogue"`), and Respond (`"Respond"`)
- The dialogue script requires the Text Component (`"Line"`), and Response (`"Response"`)

The lines allows you to add different lines for each NPC interaction. 
The text speed allows you to change the speed the words appear.

Change each key to your preference within the start of the code:

`Positive` = (Initially `Q`)
`Negative` = (Initially `E`)
`startDialogue` = (Initially `F`)

When using the component, (if you dont change the keybinds provided), ``F`` starts the dialogue, ``Q`` presents YES, ``E`` presents NO.

Within the area that checks your response, it currently shows text at the top of the screen of "Help the man find his fish!", this can be changed to whatever you want to happen after you agree to the 
dialogue. Same for if you say no below, you can make something happen if you refuse.

## Design Decisions & Reflection



## Extending the component



## Example of what this code achieves

