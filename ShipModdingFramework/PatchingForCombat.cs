using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ShipModdingFramework
{
    public class PatchingForCombat
    {


        [HarmonyPatch(typeof(ShipModelController), nameof(ShipModelController.InitDamageLayer))]
        public class InitDamageLayerPatch
        {
            /// <summary>
            /// This class is used to initialise a DamageLayer script if it doesn't already exist
            /// </summary>
            /// <param name="__instance"></param>
            /// <returns></returns>
            public static bool Prefix(ShipModelController __instance)
            {

                bool modded = false;
                for (int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    if (__instance.name.ToLower().Contains(ClassReferences.getShipHulls[i].getHullName.ToLower()))
                        modded = true;
                }

                if (modded)
                {
                    if (__instance.damageLayer == null)
                    {
                        // set damage layer
                        Main.mod.Logger.Log("Setting damage layer");
                        //grab the damage layer script from the ships gameobjects
                        __instance.damageLayer = __instance.gameObject.GetComponent<DamageLayer>();
                        if (__instance.damageLayer != null)
                            Main.mod.Logger.Log("Succesfully set damage layer");
                        else
                            Main.mod.Logger.Log("could not set damage layer");
                    }
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(RadiatorVisController),nameof(RadiatorVisController.OnRadiatorRepaired))]
        public class OnRadiatorRepairedPostFix
        {
            /// <summary>
            /// This is a patch used to make sure that the radiatro builds properly
            /// </summary>
            /// <param name="__instance"></param>
            /// <param name="radiatorsRetracted"></param>
            /// <returns></returns>
            public static bool Prefix(RadiatorVisController __instance)
            {
                Main.mod.Logger.Log("----Patching Radiators Repair----");
                Main.mod.Logger.Log("Getting Ship human ship controller");


                Main.mod.Logger.Log("GAMEOBJECT NAME = " + __instance.gameObject.transform.parent.name);




                ShipHull hull = null;

                bool hasShip = false;
                //grab hull form class
                for (int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    Main.mod.Logger.Log("Looped through ship=" + ClassReferences.getShipHulls[i].getHullName);
                    if (__instance.gameObject.transform.parent.name.ToLower().Contains(ClassReferences.getShipHulls[i].getHullName.ToLower()))
                    {

                        if (ClassReferences.getShipHulls[i] != null)
                        {
                            Main.mod.Logger.Log("setting hull reference");
                            hull = ClassReferences.getShipHulls[i];
                            Main.mod.Logger.Log("Grabbed hull" + hull.getHullName);
                            hasShip = true;
                        }
                        else
                        {
                            Main.mod.Logger.Log("The ship hull does not exist !");
                        }



                    }

                }
                // this means that its a vanilla ship !
                if (!hasShip)
                {
                    Main.mod.Logger.Log("Could not find ship!");
                    return true;
                }
                    
                    




                // set gameobjects
                Main.mod.Logger.Log("Loading radiator model assets");
                GameObject intact_radiator_model = null;
                GameObject destroyed_radiator_model = null;


                // get the radiator model from the asset build
                if (hasShip)
                    intact_radiator_model = GameControl.assetLoader.LoadAsset<GameObject>(hull.getModBuildName + "/" + "radiator_model");
                else
                    Main.mod.Logger.Log("Could not grab intact radiator model");
                if (hasShip)
                    destroyed_radiator_model = GameControl.assetLoader.LoadAsset<GameObject>(hull.getModBuildName + "/" + "radiator_model");
                else
                    Main.mod.Logger.Log("Could not grab intact radiator model");

                //set the radiator model
                if (__instance.intactRadiatorModel == null)
                {
                    Main.mod.Logger.Log("Building intact radiator model");
                    __instance.intactRadiatorModel = intact_radiator_model;
                    return false;
                }


                if (__instance.destroyedRadiatorModel == null)
                {

                    Main.mod.Logger.Log("Building destroyed radiator model");
                    __instance.destroyedRadiatorModel = destroyed_radiator_model;
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(RadiatorVisController), nameof(RadiatorVisController.OnRadiatorDestroyed))]
        public class OnRadiatorDestroyedPostFix
        {
            /// <summary>
            /// This is a patch used to make sure that the radiatro builds properly
            /// </summary>
            /// <param name="__instance"></param>
            /// <param name="radiatorsRetracted"></param>
            /// <returns></returns>
            public static bool Prefix(RadiatorVisController __instance, bool radiatorsRetracted)
            {
                Main.mod.Logger.Log("----Patching Radiators----");
                Main.mod.Logger.Log("Getting Ship human ship controller");


                Main.mod.Logger.Log("GAMEOBJECT NAME = " + __instance.gameObject.transform.parent.name);




                ShipHull hull = null;

                bool hasShip = false;
                //grab hull form class
                for(int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    Main.mod.Logger.Log("Looped through ship=" + ClassReferences.getShipHulls[i].getHullName);
                    if (__instance.gameObject.transform.parent.name.ToLower().Contains(ClassReferences.getShipHulls[i].getHullName.ToLower()))
                    {
                        
                        if (ClassReferences.getShipHulls[i] != null)
                        {
                            Main.mod.Logger.Log("setting hull reference");
                            hull = ClassReferences.getShipHulls[i];
                            Main.mod.Logger.Log("Grabbed hull" + hull.getHullName);
                            hasShip = true;
                        }
                        else
                        {
                            Main.mod.Logger.Log("The ship hull does not exist !");
                        }



                    }

                }
                // this means that its a vanilla ship !
                if (!hasShip)
                {
                    Main.mod.Logger.Log("Could not find ship!");
                    return true;
                }




                // set gameobjects
                Main.mod.Logger.Log("Loading radiator model assets");
                GameObject intact_radiator_model = null;
                GameObject destroyed_radiator_model = null;
                GameObject explosion_prefab = null;

                // get the radiator model from the asset build
                if (hasShip)
                    intact_radiator_model = GameControl.assetLoader.LoadAsset<GameObject>(hull.getModBuildName + "/" + "radiator_model");
                else
                    Main.mod.Logger.Log("Could not grab intact radiator model");
                if (hasShip)
                    destroyed_radiator_model = GameControl.assetLoader.LoadAsset<GameObject>(hull.getModBuildName + "/" + "radiator_model");
                else
                    Main.mod.Logger.Log("Could not grab intact radiator model");
                if (hasShip)
                    explosion_prefab = GameControl.assetLoader.LoadAsset<GameObject>(hull.getModBuildName + "/" + "radiator_model");
                else
                    Main.mod.Logger.Log("Could not grab intact radiator model");

                //set the radiator model
                if (__instance.intactRadiatorModel == null)
                {
                    Main.mod.Logger.Log("Building intact radiator model");
                    __instance.intactRadiatorModel = intact_radiator_model;
                    return false;
                }


                if (__instance.destroyedRadiatorModel == null)
                {

                    Main.mod.Logger.Log("Building destroyed radiator model");
                    __instance.destroyedRadiatorModel = destroyed_radiator_model;
                    return false;
                }

                if (__instance.explosionPrefab == null)
                {
                    Main.mod.Logger.Log("Buidling explosion prefab");
                    __instance.explosionPrefab = explosion_prefab;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(ShipModelController), "OnRadiatorDestroyed")]
        public class RadiatorDestroyerPostFix2
        {
            public static bool Prefix(ShipModelController __instance, ShipRadiatorDestroyed e)
            {
                if (ClassReferences.DoesShipHullsContainName(__instance.name))
                    return false;
                return true;
            }


        }
        
    }
}
