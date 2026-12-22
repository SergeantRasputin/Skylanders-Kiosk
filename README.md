# Welcome to the kiosk

This whole project is still being worked on and things will be improved. If you have any ideas feel free to tell me

This is a project we've been working on since March of this year and I'm surprised to see how far it has come. I'll explain all of the features in more detail bellow but I'll list the main things it can currently do.

-Play a demo video based off of what figure is currently on the portal
<img width="1906" height="1068" alt="image" src="https://github.com/user-attachments/assets/ea1f3a12-2420-4c69-9a02-6517aa705994" />

-Display the stats of the figure currently on the portal. What is displayed will change depending what type of figure is on the portal
<img width="949" height="881" alt="image" src="https://github.com/user-attachments/assets/5cb3eeb9-2223-4d38-aa2f-62651691be3f" />

-It allows you to edit the data on a figure
<img width="778" height="442" alt="image" src="https://github.com/user-attachments/assets/ecf8bc4b-bad6-4696-88a1-6be3ef0d4cbe" />

-It can display your collection
<img width="2488" height="1214" alt="image" src="https://github.com/user-attachments/assets/7dd674ab-976f-4e17-9c24-38615b758fb4" />

-You can attempt a Skylanders gacha\
<img width="757" height="489" alt="image" src="https://github.com/user-attachments/assets/e9a9b46a-fafa-441c-837e-2484d29d963e" />


I'll now go on to explain how the current features work

## Video Player

You may have noticed that each video is named in an odd way or if you know your stuff about the data on the figures you'll realise that the names are in the format characterID-variantID. For example the video for series 2 double trouble is 18-6145.
Each figure has a character ID and a variant ID which makes these two values ideal for determining which video to play for a figure along with any other peices of information we need about a figure that isn't stored on it like its element.


## Stat Displayer

After a figure has been placed on the portal and the handshake was successful the kiosk reads all of the blocks it needs to read and write to a figure. However all of the blocks that a read off of a figure are decrypted except for sector 0 as that is needed for the initial handshake.
Thanks to https://github.com/NefariousTechSupport/Runes/blob/master/Docs/SkylanderFormat.md I was able to read the important pieces of data off of a figure. This data is then displayed on the stats display window.


## Editor Window

This is probably the most complicated part of the kiosk currently. Now is probably the best time to explain that each figure is split into two areas. One area is always slightly behind the other. When it is time for the games to write to a figure it makes a copy of the most up to date area, edits it and then write it to
the other area. The game then updates the area sequence to show which area is the one that should be read now. To further complicate things each area has a region 1 and a region 2. Region 1 contains everything SSA needs such as the 2011 experience value and the gold value. It also contains the block that is needed to tell the game 
if region 2 is in use or not. Region 2 contains everything added in games after SSA such as the 2012 and 2013 experience values. When you try to write to a figure a checksum must be passed. If it fails then the figure may be corrupted or the write may not work at all. The kiosk will bail the write if the checksum fails to 
prevent any damage to the figure although i do plan on adding a way to allow for people to force the write to happen anyways. Currently on normal figure such as series 2 double trouble and be edited as other figures like traps or vehicles have a different data layout. Anything from Imaginators also has additional
encryption that currently cannot by bypassed.

## Collection Displayer

There's nothing complicated here. It just iterates thorugh your OwnedSkylanders JSON and then displays each figure in there as a image button

## Challenge Manager

After you've ticked some boxes and create your new run it searched through your OwnedSkylanders JSON to find all figures for the games you selected. initially all of them will be in the catagory of unobtained but after you roll a figure it'll be moved to obtained. when you roll it fist checks to see if you have enough money. If you do it'll take the correct amount from the figure on the portal and randomly pick a figure from unobtained.


## How to edit a figure using the editor window

Please remember that only normal figures can be edited currently. The kiosks shouldn't write to anything else anyways but please don't wrist it.

For this demonstration we'll assume a figure has just been placed on the portal and you opened the editor window after.
Each data field has a max value and a minimum value.

Max Gold: 65000\
Max Experience: 197500\
Mex Cumulative Time: 4,294,967,295\
Max Hat ID: 280\
Max Hero Points: 9999\
Max Times Owner Changed: 255\
Max Trinket Id: 33\
For any dates please use a normal date and you should be fine\

Step 1: Refresh the window\
<img width="777" height="409" alt="image" src="https://github.com/user-attachments/assets/1af1fe3a-f08a-46e9-b763-2a3f507d9ea1" />

Step 2: Enter the new value\
<img width="776" height="406" alt="image" src="https://github.com/user-attachments/assets/52709b04-a4b4-4479-b566-fe61b5af5261" />

Step 3: Press the save button next to that value\
<img width="776" height="406" alt="image" src="https://github.com/user-attachments/assets/9d666a07-b4a1-4162-9961-ec95ae2202c6" />

Step 4: When ready press the write button\
<img width="776" height="406" alt="image" src="https://github.com/user-attachments/assets/171e447d-4ab2-4d91-8909-e02228246015" />


