# Welcome to the kiosk

This whole project is still being worked on and things will be improved. If you have any ideas feel free to tell me

This is a project we've been working on since March of this year and I'm surprised to see how far it has come. I'll explain all of the features in more detail bellow but I'll list the main things it can currently do.

-Play a demo video based off of what figure is currently on the portal
<img width="1906" height="981" alt="image" src="https://github.com/user-attachments/assets/fdcb9b6e-dbd4-409d-97c7-cf3071bbc7e2" />

-Display the stats of the figure currently on the portal. What is displayed will change depending what type of figure is on the portal
<img width="1897" height="1038" alt="image" src="https://github.com/user-attachments/assets/8f0706ef-530e-4723-b897-a8d43e38affd" />

-It allows you to edit the data on a figure including traps and vehicles
<img width="1127" height="691" alt="image" src="https://github.com/user-attachments/assets/f7009631-60eb-4fdc-a47f-7b8d65075f83" />

-It can display your collection
<img width="2488" height="1214" alt="image" src="https://github.com/user-attachments/assets/7dd674ab-976f-4e17-9c24-38615b758fb4" />

-You can attempt a Skylanders gacha\
<img width="1897" height="1036" alt="image" src="https://github.com/user-attachments/assets/ba6b58cf-a630-4c90-9643-5d9d69786b9a" />

I'll now go on to explain how the current features work

## Video Player

You may have noticed that each video is named in an odd way or if you know your stuff about the data on the figures you'll realise that the names are in the format characterID-variantID. For example the video for series 2 double trouble is 18-6145.
Each figure has a character ID and a variant ID which makes these two values ideal for determining which video to play for a figure along with any other peices of information we need about a figure that isn't stored on it like its element.


## Stat Displayer

After a figure has been placed on the portal and the handshake was successful the kiosk reads all of the blocks it needs to read and write to a figure. However all of the blocks that a read off of a figure are decrypted except for sector 0 as that is needed for the initial handshake.
Thanks to https://github.com/NefariousTechSupport/Runes/blob/master/Docs/SkylanderFormat.md I was able to read the important pieces of data off of a figure. This data is then displayed on the stats display window. If the data being displayed is an ID that isn't in the advanced section, 
a function is used to determine the name that would go with that item.


## Editor Window

This is what I'd consider to be that most advanced part of the kiosk currently. It works by editing a copy of all of the blocks in the area currently be read by the game. When you press the save button any changes you made are applied to this copy. When you press the write button the
kiosk determines how it should write to the figure. Currently it can write to normal figures, vehicles and traps. Senseis might work although I'm not sure so write to them at your own risk. The main things that you can't write to currently are creation crystals. If I figure out how to write to them
that'll most likely be the next release (the most recent version as I'm writing this is Vb3). When the kiosk has determined how to write to a figure, it will verify if the write is valid. If it isn't nothing will be written. If all checks have been passed the write will occur.

## Collection Displayer

There's nothing complicated here. It just iterates thorugh your OwnedSkylanders JSON and then displays each figure in there as an image button

## Challenge Manager

After you've ticked some boxes and create your new run it searched through your OwnedSkylanders JSON to find all figures for the games you selected. initially all of them will be in the catagory of unobtained but after you roll a figure it'll be moved to obtained. when you roll it fist checks to see if you have enough money. If you do it'll take the correct amount from the figure on the portal and randomly pick a figure from unobtained.


## How to edit a figure using the editor window

Please remember that it is risky to edit senseis and any CYOS can't be edited currently.

If you open the editor tab without placing a figure on the portal you'll be instructed to reopen it once you've placed a figure on the portal as it can't auto refresh currently. This is something I'm trying to fix.\
Once you're actually in the editor tab you can edit the fields you want to change. When you're ready hit save and then write. You'll be told if something goes wrong. If something does go wrong you can just try again unless an error keeps on happening.

Max Gold: 65000\
Max Experience: 197500\
Max Cumulative Time: 4,294,967,295\
Max Hero Points: 9999\
Max Times Owner Changed: 255\
For any dates please use a normal date and you should be fine\

