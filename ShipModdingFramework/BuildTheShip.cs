using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ShipModdingFramework
{
    internal class BuildTheShip
    {
        // changing set skin
        [HarmonyDebug]
        [HarmonyPatch(typeof(HumanShipController), nameof(HumanShipController.SetSkin))]
        public class HumanShipControllerPostFix
        {
            public static bool Prefix(HumanShipController __instance, TISpaceShipTemplate ship)
            {

                Main.mod.Logger.Log("building ship");
                
                if (ClassReferences.DoesShipHullsContainName(ship.hullName))
                {
                    // finding hull model game object
                    Main.mod.Logger.Log(" ADDING HULL MODEL");
                    if (__instance == null)
                    {
                        Main.mod.Logger.Error("__Instance does not exist ! ! ! ! !");
                    }
                    if (ship == null)
                    {
                        Main.mod.Logger.Error("Ship template does not exist ! ! ! ! ! ");
                    }



                    Main.mod.Logger.Log("GAMEOBJECT NAME = " + __instance.gameObject.name);

                    Main.mod.Logger.Log("---------- ADDING OBJECTS TO INSTANCE -----------");

                    // ADDING MODELS
                    __instance.hullModel = __instance.gameObject.transform.Find("Hull").gameObject;
                    Main.mod.Logger.Log("HULL = " + __instance.gameObject.transform.Find("Hull").gameObject.name);

                    // adding drive
                    __instance.hullModel = __instance.gameObject.transform.Find("Drive").gameObject;
                    Main.mod.Logger.Log("DRIVE = " + __instance.gameObject.transform.Find("Drive").gameObject);


                    // normal radiators
                    __instance.radiator12 = __instance.gameObject.transform.Find("Radiator12").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator12").gameObject.name);

                    __instance.radiator130 = __instance.gameObject.transform.Find("Radiator130").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator130").gameObject.name);

                    __instance.radiator3 = __instance.gameObject.transform.Find("Radiator3").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator3").gameObject.name);

                    __instance.radiator4 = __instance.gameObject.transform.Find("Radiator4").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator4").gameObject.name);

                    __instance.radiator430 = __instance.gameObject.transform.Find("Radiator430").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator430").gameObject.name);

                    __instance.radiator6 = __instance.gameObject.transform.Find("Radiator6").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator6").gameObject.name);

                    __instance.radiator730 = __instance.gameObject.transform.Find("Radiator730").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator730").gameObject.name);

                    __instance.radiator8 = __instance.gameObject.transform.Find("Radiator8").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator8").gameObject.name);

                    __instance.radiator9 = __instance.gameObject.transform.Find("Radiator9").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator9").gameObject.name);

                    __instance.radiator1030 = __instance.gameObject.transform.Find("Radiator1030").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Radiator1030").gameObject.name);

                    // spike
                    __instance.spikesRadiator12 = __instance.gameObject.transform.Find("spikes 12").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("spikes 12").gameObject.name);

                    __instance.spikesRadiator3 = __instance.gameObject.transform.Find("spikes 3").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("spikes 3").gameObject.name);

                    __instance.spikesRadiator6 = __instance.gameObject.transform.Find("spikes 6").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("spikes 6").gameObject.name);

                    __instance.spikesRadiator9 = __instance.gameObject.transform.Find("spikes 9").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("spikes 9").gameObject.name);
                    // droplet
                    __instance.dropletRadiator12 = __instance.gameObject.transform.Find("Droplet12").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Droplet12").gameObject.name);
                    __instance.dropletRadiator8 = __instance.gameObject.transform.Find("Droplet8").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Droplet8").gameObject.name);
                    __instance.dropletRadiator4 = __instance.gameObject.transform.Find("Droplet4").gameObject;
                    Main.mod.Logger.Log("RADIATOR = " + __instance.gameObject.transform.Find("Droplet4").gameObject.name);


                    // SELECTION RETICLE
                    Main.mod.Logger.Log("ADDING PADLOCK ICONS");
                    __instance.selectionAnimObject = __instance.gameObject.transform.Find("SelectionReticle").gameObject;
                    __instance.groupSelectionAnimObject = __instance.gameObject.transform.Find("GroupSelectionReticle").gameObject;
                    __instance.padlockIconObject = __instance.gameObject.transform.Find("Padlock Container").gameObject;

                    Main.mod.Logger.Log("---------- FINISHED ADDING OBJECTS TO INSTANCE -----------");

                    // setting drive name
                    if (ship.driveTemplate == null)
                        ship.driveName = "ApexSolidRocketx1";
                    // ADD WEAPONS  
                    Main.mod.Logger.Log("----------- ADDING WEAPONS -----------");
                    foreach (Transform child in __instance.transform)
                    {
                        // if it is a nose weapon
                        if (child.gameObject.name.ToLower().Contains("nose"))
                        {
                            __instance.noseWeaponControllers.Add(child.GetComponent<ShipWeaponVisController>());
                            Main.mod.Logger.Log("Added Nose Weapon");
                        }
                        if (child.gameObject.name.ToLower().Contains("dorsal"))
                        {
                            __instance.dorsalHullWeaponControllers.Add(child.GetComponent<ShipWeaponVisController>());
                            Main.mod.Logger.Log("Added Top Weapon");
                        }
                        if (child.gameObject.name.ToLower().Contains("ventral"))
                        {
                            __instance.ventralHullWeaponControllers.Add(child.GetComponent<ShipWeaponVisController>());
                            Main.mod.Logger.Log("Added Bottom Weapon");
                        }
                    }

                    Main.mod.Logger.Log("------CHECKING WEAPON LIST------");
                    Main.mod.Logger.Log("Nose Weapon Controller Count =" + __instance.noseWeaponControllers.Count);
                    Main.mod.Logger.Log("Lateral Dorsal Controller Count =" + __instance.dorsalHullWeaponControllers.Count);
                    Main.mod.Logger.Log("Nose Ventral Controller Count =" + __instance.ventralHullWeaponControllers.Count);

                    Main.mod.Logger.Log("----- ASSIGNING THRUSTER POINTS ----");
                    GameObject driveObject = __instance.gameObject.transform.Find("Drive").gameObject;
                    if (__instance.thrusterLocations.Count() == 0)
                    {
                        foreach (Transform child in driveObject.transform)
                        {
                            Main.mod.Logger.Log("Thruster point name=" + child.transform.gameObject.name);
                            if (child.transform.gameObject.name.Contains("ThrusterPoint"))
                            {
                                Main.mod.Logger.Log("Adding thruster point!");
                                __instance.thrusterLocations = __instance.thrusterLocations.Append(child.gameObject).ToArray();
                            }
                        }
                        Main.mod.Logger.Log("Thruster Location size=" + __instance.thrusterLocations.Count());

                    }






                    return false;
                }

                return true;
            }
        }


        [HarmonyPatch(typeof(ShipModelController), "BuildWeapons")]
        public class BuildWeaponsPostFix
        {
            public static bool Prefix(ShipModelController __instance, ShipVisController parentController, TISpaceShipTemplate ship, TISpaceShipState shipState = null)
            {
                if (ClassReferences.DoesShipHullsContainName(ship.hullName))
                {

                    Main.mod.Logger.Log("===Building Weapon===");
                    Main.mod.Logger.Log("All weapon objects: " + __instance.allWeaponControllers.Count);
                    Main.mod.Logger.Log("CHECKING ALL BASE OBJECTS");
                    foreach (ShipWeaponVisController controller in __instance.allWeaponControllers)
                    {
                        if (controller.baseObject != null)
                            Main.mod.Logger.Log("Base object is not null !");
                        else
                        {
                            controller.baseObject = controller.gameObject;
                            // find weapon object
                            if (controller.weaponObject == null)
                            {
                                Main.mod.Logger.Log("Set controller weapon object");
                                controller.weaponObject = controller.transform.GetChild(0).gameObject;
                            }
                            if (controller.firePoint == null)
                            {
                                Main.mod.Logger.Log("Set controller fire point object");
                                controller.firePoint = controller.weaponObject.transform.GetChild(0).gameObject;
                            }
                            // split name list

                        }

                    }

                }
                return true;
            }
        }

        [HarmonyDebug]
        [HarmonyPatch(typeof(ShipModelController), "BuildDrives")]
        public class ShipModelControllerPostFix
        {
            public static bool Prefix(ShipModelController __instance, TISpaceShipTemplate ship)
            {
                if (ClassReferences.DoesShipHullsContainName(ship.hullName))
                {
                    Main.mod.Logger.Log("======== " + ship.hullName + " ========");

                    // set drive template
                    if (ship.driveTemplate != null)
                    {
                        Main.mod.Logger.Log("DRIVE TEMPLATE IS NOT NULL  ! ! !");

                        // Change Thruster Value Here
                        Main.mod.Logger.Log("CHANGING THRUSTER VALUE !");

                        Main.mod.Logger.Log("-- BUILDING DRIVES --");


                        ShipHull hull = null;

                        //get the hull for the name ! 
                        hull = ClassReferences.getShipHulls[ClassReferences.GetShipHullFromName(ship.hullName)];

                        GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(hull.getHullName + "/Drive");
                        // basic drive object

                        String drive_name_string = hull.getDriveName;
                        //sets thruster locations
                        if (__instance.thrusterLocations.Count() == 0)
                        {
                            foreach (Transform child in __instance.gameObject.transform.Find("Drive").transform)
                            {
                                Main.mod.Logger.Log("Thruster point name=" + child.transform.gameObject.name);
                                if (child.transform.gameObject.name.Contains("ThrusterPoint"))
                                {
                                    Main.mod.Logger.Log("Adding thruster point!");
                                    __instance.thrusterLocations = __instance.thrusterLocations.Append(child.gameObject).ToArray();
                                }
                            }
                        }

                        //setting drive model
                        if (gameObject == null)
                        {
                            Main.mod.Logger.Log("Drive Game Object does not exist ! ! ! ! !");
                        }
                        if (__instance.thrusterModel == null)
                        {
                            Main.mod.Logger.Log("THRUSTER MODEL IS NULL");
                            __instance.GetComponent<HumanShipController>().thrusterModel = __instance.gameObject.transform.Find("Drive").gameObject;
                            Main.mod.Logger.Log("DRIVE = " + __instance.gameObject.transform.Find("Drive").gameObject);
                        }


                        Main.mod.Logger.Log("Thrusters =" + ship.driveTemplate.thrusters);
                        int thrusters = __instance.thrusterLocations.Count();


                        __instance.SetDrive(
                            hull.getModBuildName + "/" + drive_name_string,
                            __instance.thrusterModel,
                            thrusters * ship.hullTemplate.thrusterMultiplier,
                            ship.driveTemplate,
                            ship.designingFaction,
                            false,
                            ship.hullAppearanceIndex,
                            ship.hullTemplate.simpleHull
                        );

                        Main.mod.Logger.Log("Set Set Drive Fucntion");

                        __instance.thrusterModel.SetActive(true);
                    }
                    else
                    {
                        Main.mod.Logger.Log("Drive template is null !! ! ! ! !");
                        Main.mod.Logger.Log("DRIVE NAME = " + ship.driveName);
                    }

                    //set the thruster value
                    FieldInfo fieldInfo = typeof(ShipModelController).GetField("thrusters", BindingFlags.NonPublic | BindingFlags.Instance);
                    if (fieldInfo != null)
                    {
                        int thrustersValue = (int)fieldInfo.GetValue(__instance);
                        fieldInfo.SetValue(__instance, 0);
                    }
           
                    if (ship.driveTemplate != null)
                    {
                        return false;
                    }
                }

                return true;
            }

        }


        [HarmonyDebug]
        [HarmonyPatch(typeof(ShipModelController), nameof(ShipModelController.SetVectorThrusters))]
        public class SetVectorThrusterPostFix
        {
            public static bool Prefix(ShipModelController __instance, TIDriveTemplate drive, TIFactionState faction)
            {
                bool modded = false;
                //if it is a vanilla ship
                for(int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    if (__instance.name.Contains(ClassReferences.getShipHulls[i].getHullName))
                        modded = true;
                }

                if (!modded)
                    return false;

                Main.mod.Logger.Log("---- VECTOR THRUSTERS ---");
                Main.mod.Logger.Log("SHIP NAME = " + __instance.name);
                Main.mod.Logger.Log("IS MODDED SHIP? = " + modded);
                //add vector thrusters if it does not already exist
                if (__instance.vectorThrusterGOs.Count() == 0 && modded == true)
                {
                    Main.mod.Logger.Log("--------ADDING VECTOR THRUSTERS-------");
                    foreach (Transform child in __instance.transform)
                    {
                        if (child.gameObject.name.Contains("Vector"))
                        {
                            Main.mod.Logger.Log("   -added vector thruster");
                            //Check if the mode is Cinematic or realistic
                            __instance.vectorThrusterGOs.Add(child.gameObject);
 
                        }


                    }
                }


                return true;
            }
        }


    }
}
