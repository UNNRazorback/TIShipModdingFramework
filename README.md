# TIShipModdingFramework

This is meant to be a modding framework for the game Terra Invicta aiming to provide functionally to add custom ships into the game

## Free to use

This code and framework is free to use however you like without the need to ask for permission. Feel free to fork it or use this code on your own projects

## Requirements

Before starting with the API, I expect that you already have unity mod manager insalled and also have asset bundles set up in unity. If you don't know how to do that, you can learn how to do it here https://github.com/TROYTRON/ti-mods. I also expect that you know the basics of json editing and code modding for terra invicta.

## Recommended tools

[AssetRipper](https://github.com/AssetRipper/AssetRipper) - used in order to convert unity bundles to unity projetcs which is helpful to look into how the devs set up different gameobjects like ships

There is also a custom unity editor script to speed up adding scripts to ship gameobjects, more on that later.

## How to use

### Extracting terra invicta ship file

### Setting up the ship for the ship mod in unity
#### Collisions
The way that collisions work is that they use they collide in a speficic layer. In order to get it to detect the collisions, on the object you want your collisions to happen ( in this case an object called INSERT OBJECT NAME ) and then go to layer + add new layer and in layer 17 you need to add a layer called Hurtbox, then just select that layer for the parts of the ship you want to have collisions on such as the drive

### Setting up the framework dll for visual studio

### Adding the ship through visual studio

### Adding custom weapon locations
