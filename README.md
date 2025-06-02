# TIShipModdingFramework

This is meant to be a modding framework for the game Terra Invicta aiming to provide functionally to add custom ships into the game

## Free to use

This code and framework is free to use however you like without the need to ask for permission. Feel free to fork it or use this code on your own projects

## Requirements

- It is expect that you already have unity mod manager insalled in Terra Invicta and also have asset bundles as well as the unity project for the mod set up in unity. If you don't know how to do that, you can learn how to do it here https://github.com/TROYTRON/ti-mods. 
- It is also expected that you know the basics of json editing and code modding for terra invicta
- it is expected that you have the TIShipHull.json template file set up to handle custom ships in your mod project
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

#### Prepping the model

In order to set for the model you need to have at Least 2 separate objects for the ship, one for the drive and another one for the rest of the ship.

![image](https://github.com/user-attachments/assets/5b853921-d862-44b7-852e-371ebde09561)

This is an image showcasnig what I am talking about, The drive object is split from the rest of the ship, further more there are 2 separate objects, one called bridge and another one called crew. However I am mainly doing it because that is how the devs went about it. 
I imagine this was to make it so that the different ships object could be detached when the ship was destroyed but I not sure. I also think that separating the objects means that the damaged effect is applied to the model that the game object collided with rather than 
the entire ship.

After the model is set up, you can get it ready for export in unity. What i would recommend is making it so that for unity the ship size is 1,1,1. You can do this by hitting control A and 'All Transforms'. 
Another thing you need to make sure when exporting the blender model is that the split gameobjects have the origin correctly set up. In this case I want the origin to be on the middle of the ship ( as shown in the image)

![image](https://github.com/user-attachments/assets/8d7d62d6-855d-49b5-91de-d59f228b564c)

However the drive objects origin isnt set up to be on the same position as the ships origin, In order to fix this you have to select the center object with the origin and hit f3 and then search for 'cursor to select it'. After selecting it, just select the drive object, hit f3 again and search for 'origin to cursor'

![Changing origin on model ](https://github.com/user-attachments/assets/31846799-d628-49b6-a7f2-1f31af675445)

You should now be able to export each blender model to unity, I would recommend you exporting it as an FBX.

### Setting up the ship for the ship mod in unity

#### Moving the files
Open your modded unity project as well as the extracted terra invicta ships folder in unity.
Make sure to copy this folders from the extracted terra invicta ships folder into your modded project (you put it in a folder called whatever you want, in this case I called it Base Game Items):
- AnimationClip folder
- AnimatorController folder
- Avatar folder
- Scripts folder
- base_medium, base_normal, small_laser_battery_0, small_laser_cannon_0 files
- all of the radiator materials and textures and put it in a folder called "Radiators"

After moving the folders the project should look something like this 

![image](https://github.com/user-attachments/assets/930f9af2-9d3d-42a2-a6ac-80c2beedd2f6)

#### Adding the ship

##### Initial set up

After setting up the project, we got to add the ship gameobject. In order to do this you take the base game ship you want to use ( in this case a montior ) from the exported terra invicta ships project and you move it to your current game project. You can put it into a folder called something like "Base Ships".

For the example ship I copied a monitor template for the TIShipHull json file, this means that I will be dragging the Monitor ship game object into my mod project. After putting it into the unity scene, it should look something like the image below

![image](https://github.com/user-attachments/assets/e9e487b1-544b-42ae-80a3-c7ac0bf5db3b)

##### Customizing the ship
The first thing you should do is make it so the ship is not a prefab. In order to do that you just right click on the ships game object -> prefab -> unpack completely. This makes it so we are able to modify the base ship to the one we want.

After doing that you should rename the ship gameobject to the name of the ship that you have in the json file, for my case it is called "ExampleShip". After doing this steps it should look something like this.

![image](https://github.com/user-attachments/assets/0a1739b4-ea26-49e8-9024-42562c94a41e)

###### Drive

####### Setting up the drive in the ship gameObject

After unpacking the ship, you now have to add the custom ship models that you exported into the ship. The first thing you should add is the model for the drive into the mesh material as well as adding the models material to the drives material game object shown in the GIF below.

![ezgif-235df6f80a66df-1](https://github.com/user-attachments/assets/8cf0c03a-2ee3-415b-b659-e0ee8865f207)

After changing the model, you should move the collider so that it fits your new model, as well as moving the children game objects to the thruster position. The last thing you got to do is add a gameobject to the thruster point, the game object should have a particle system and this will be used in order to 
have the main thruster effect on the ship, the final set up of the drive should look something like the image below

![image](https://github.com/user-attachments/assets/9b6ec282-f6b0-4a89-aa41-af4c27b5ce2e)

####### Setting up the separate drive
You also need a separate drive game object, the game object only needs the model of the drive and thats it. After choosing the name you just got to make it a prefab and set it to be used for the asset bundle, the drive object should look something like the image below

![image](https://github.com/user-attachments/assets/f237e29f-c768-4dcf-b717-fdca0e0d365a)


###### Hull elements

Now in order to add the other elements of the ship you should navigate to a child gameobject called Hull_(ship class that you copied from ie: 'Hull_Monitor') and rename it to 'Hull'. After renaming it, delete all of the children of that gameobject, after doing that it should look something like the image below

![image](https://github.com/user-attachments/assets/009e3c8d-c90b-4bc2-97a5-02680b35e998)

You can now add the hull parts that you want for your ship inside of the Hull gameobject, after doing that you need to add a collider in order to make it so it can have detect collisions.

####### Setting collisions

In order to make sure that the collisions work, you need to add a new layer on layer 17 called "HurtBox" and add it to the hull game objects that you want to handle collisions, after applaying it it should look something like this 

![image](https://github.com/user-attachments/assets/f03b6bdb-f782-4815-8cf7-9ff7ad0e650a)



###### Radiators

If you want to have the radiators be visible on the ship, you got to go to each radiator game object and replace the mesh and textures of it with the ones you extracted from the unity exported project, you got to do it for both the Earth_[RadiatorName]_Radiator and Earth_[RadiatorName]_Radiator_Destroyed game object. After doing that, it should look something like this 

![image](https://github.com/user-attachments/assets/42eff386-2d29-4eb9-ac74-a44654678005)

####### Explosion Prefab
The final thing that you need is just a prefab for the explosion which will be used in the code, simply make a 3D cube and call it "explosion_prefab" then just add it to the prefabs folder and set the asset bundle for it 

###### Vector thrusters

The only thing you need to do with the Vector thruster game objects is move them to the spot you want the rcs thrusters that you want them to be at.

###### Weapons

####### Making them visisble

The first thing you got to do is make it so that the weapons are visible, in order to do that you to move the mesh renderer and the material for the weapons with the base_weapon and the laser battery that you transferred from the exported project. This is shown in the GIF below

![ezgif-2975f1e12c0153](https://github.com/user-attachments/assets/f83c3bd7-30c1-466a-aaa8-d3aa13a39d62)

####### How the weapons work
The way that the weapon works in game is that a hull weapon is composed of two weapon game objects, one "Dorsal" weapon and one "Ventral" weapon, this means that you need at least 2 weapon game objects for the ship ( if you have a hull component), they also need to include the name "Dorsal" and "Ventral" in the name otherwise the code will break. For nose weapons it works differently as you can have one nose weapon, the only requirement is that it has "Nose" in the name

####### Adding more weapons

In my json object, I have 5 hull components, this means i need to add 2 more weapon game objects ( one ventral and one dorsal ), i can easily do this by copying and pasting the weapon gameobjects and moving them to where i want to the position i want to have them in. The weapons should end up like the image below.

![image](https://github.com/user-attachments/assets/2c1dc6ad-e612-4a10-8fcc-c4236af127d1)


###### Finishing the ship set up




Finally you can now make the ship a prefab and set up the asset bundle. The folder for the prefabs should look something like this.

![image](https://github.com/user-attachments/assets/02623504-8692-4b40-9b7f-cae3325cb763)
You can now export the asset bundle and move the files into your mod project. The modded folder should look something according to the image below.

![image](https://github.com/user-attachments/assets/e5b21f07-6e4d-47c6-866c-1f8a70479260)

After exporting the asset bundle the only thing you have to do now is reference the ship gameboject in the json file, you do that by changing the variables on the ModelResource part of the json file. It should end up looking something like this:

![image](https://github.com/user-attachments/assets/9ffd657d-cf82-4939-b6f1-2b535cfd7eb5)


### Adding the ship through visual studio

After setting up the ship in unity, we can now start setting up the code project, Before we begin it is expected that you already have a visual studio project made ( targeting the .net 4.7.8 framework ) with the project set up for harmony and that the ModInfo is set up for code modding.

#### referencing the framework dll

In order to reference the framework, you first have to download it from the releases page and move it to the mod folder then just add it as a reference. ***Make sure that you reference the ShipModdingFramework.dll from your mod folder and not the one from the Framework Mod***.

#### adding the ship through code

In order to make it so that the framework is able to take in your ship, you got to write the following like into the Load method.

![image](https://github.com/user-attachments/assets/c66cc2d6-2cdf-4fab-b66e-42e35a6971c0)

The function 'AddHull' takes in 3 arguments, the first argument being the mod build name of your mod from the unity project ( in this case 'exampleshipsmod' ) the second one being the name of the ship gameobject that you want to add ( in this case being 'ExampleShip' ) and finally, it takes the name of the separate drive gameobject ( in this case being 'ExampleShip_Drive' ) 

#### Adding custom weapon locations

If you want to have different weapon slots than the base game ships then you got to code it so that the code is able to support it. 

You can do this by first making a new c# script called something like 'CustomWeaponLocation'. After adding in the class to got to put the following prefix:

```

  //using Monitor controller since the ExampleShip was copied from a monitor, if it was a destroyer it would patch the DestroyerController.SlotToWeaponMountIndex function
  [HarmonyDebug]
  [HarmonyPatch(typeof(MonitorController), nameof(MonitorController.SlotToWeaponMountIndex))]
  public class MonitorControllerPatch
  {

      public static bool Prefix(MonitorController __instance, ref int __result, int slot, Mount mount)
      {

          // checks that it is the ship I am looking for
          if (__instance.name.Contains("ExampleShip"))
          {
              //Switch statement to determine which slot is coming from
              switch (slot)
              {
                  //The number in the case is taken from the index of the hull weapon position in the json file (starting from 0). 
                  case 7:
                      //The result variable takes in the index of the weapon gameobject I want, in this case, 0 as it is the first weapon
                      __result = 0;
                      break;
                  case 9:
                      __result = 1;
                      break;
                  case 10:
                      __result = 2;
                      break;
                  case 12:
                      __result = 3;
                      break;
                  case 13:
                      __result = 4;
                      break;
              }

              return false;
          }

          return true;
      }

  }
}
```

You can copy and paste this code into your project and modify it to suit your needs. The only things that you need to modify are: The name of the ship, The function that your are patching ( ie: DestroyerController,BattleshipController ) and the case numbers as well as the result number variables. 

#### Adding more ships

To add more ships you just got to do the same set up in unity ( without creating a new project ) and then just do the ClassReferences.AddHull() function again. If you need custom weapon locations on both then you just got to change the prefix to accomodate the ship class and if it is the same, just copy paste the if statement and change the values to be the ones needed for your ship.

####  Finishing the set up

Finally you can now build the project and move it to your mod project, making sure that it is referenced in the ModInfo.json file. 

### Result

Terra invicta should now be able to handle your custom ship ! 
![image](https://github.com/user-attachments/assets/c8a739e2-4a10-40d7-99be-f86461c10868)


