# TIShipModdingFramework

This is meant to be a modding framework for the game Terra Invicta aiming to provide functionally to add custom ships into the game

## Free to use

This code and framework is free to use however you like without the need to ask for permission. Feel free to fork it or use this code on your own projects

## Requirements

- It is expect that you already have unity mod manager insalled in Terra Invicta and also have asset bundles as well as the unity project for the mod set up in unity. If you don't know how to do that, you can learn how to do it here https://github.com/TROYTRON/ti-mods. 
- It is also expected that you know the basics of json editing and code modding for terra invicta and that you have the json file for the custom ship set up.
- It is also expected that you know the basics of code modding and have a visual studio project set up 
- It is also expected that you have asset ripper installed for this guide

## Recommended tools

[AssetRipper](https://github.com/AssetRipper/AssetRipper) - used in order to convert unity bundles to unity projetcs which is helpful to look into how the devs set up different gameobjects like ships

There is also a custom unity editor script to speed up adding scripts to ship gameobjects, more on that later.

## How to use 

### Extracting terra invicta ship file

The first thing i would recommend you doing is extracting the main ships bundle used by terrra invicta. This makes it so you are able to easily copy and paste ships saving you time as you don't have to do it manually. 
In order to extract the asset bundles you need 'AssetRipper' to be installed.

#### Opening Asset Ripper and opening the ships asset bundle

After you install asset ripper, you can run the exe file and you will see sometihng similar to this screen
![image](https://github.com/user-attachments/assets/ef747faf-dfc4-4cdb-a06a-a06961087f89)
What you are then going to have to do is click on 'File' -> 'Open File' and form there navigate to a file called 'ships' located in the folder 'Terra Invicta\TerraInvicta_Data\StreamingAssets\AssetBundles'. Press 'open' while selecting the file to make it 
so that asset ripper opens the given file.

#### Exporting the asset bundle

After it's finished loading just hit 'Export' -> 'Export all files' which should bring you to this screen 
![image](https://github.com/user-attachments/assets/bf9e6128-510f-4099-bb2a-f94507b0ce34)
What you need to do know is press the 'Select Folder' button and navigate to the folder you want to export and then hit the button 'Export'

#### Opening the project in unity

In order to open the exported project in unity just open unity hub then click on the 'Add' -> 'Add from disk' Button
![image](https://github.com/user-attachments/assets/de3e7afa-2503-4787-ba6b-ca271846a906)

After doing that just navigate to the exported folder location which the folder should be called 'ExportedProject' and click 'open' (feel free to rename this folder to something more managable such as 'Terra Invicta Ships').
You should now be able to open the ships folder

### Setting up the ship for the ship mod in unity

#### Prepping the model

#### Setting up the mod project

#### Adding the scripts

#### Weapons

#### Setting Collisions
The way that collisions work is that they use they collide in a speficic layer. In order to get it to detect the collisions, on the object you want your collisions to happen ( in this case an object called INSERT OBJECT NAME ) and then go to layer + add new layer and in layer 17 you need to add a layer called Hurtbox, then just select that layer for the parts of the ship you want to have collisions on such as the drive

### Adding the ship through visual studio

#### referencing the framework dll

#### adding the ship through code

#### Adding custom weapon locations
