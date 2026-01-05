using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ShipModdingFramework
{
    public class ThrusterEffects
    {
        [HarmonyPatch(typeof(ShipModelController), nameof(ShipModelController.ActivateThrusters))]
        public class ActivateThrustersPatch
        {
            public static Dictionary<string,Vector3> startingScale = new Dictionary<string,Vector3>();
            public static float resizeChangeValue = 0.30f;



            public static bool Prefix(ShipModelController __instance, bool playAudio)
            {
                bool modded_ship = false;

                for (int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    if (__instance.name.Contains(ClassReferences.getShipHulls[i].getHullName))
                        modded_ship = true;
                }


                
                if (modded_ship)
                {
                    //Is realistic if it is false
                    bool isRealisticMode = GameStateManager.GlobalValues().scenarioCustomizations.cinematicCombatRealismScale;
                    
                    Main.mod.Logger.Log("---GETTING THRUSTER FOR " + __instance.name+"---");
                    // loop through all thursters and deactivate
                    foreach (GameObject child in __instance.thrusterLocations)
                    {


                        if (child.transform.GetChild(0) != null)
                        {
                            child.transform.GetChild(0).gameObject.SetActive(true);
                            // activate thruster particle effect
                            Main.mod.Logger.Log("GOT THRUSTER OBJECT");
                            if (!isRealisticMode)
                            {
                                Main.mod.Logger.Log("Is in realistic mode");

                                //Checks if ship has already had its scale applied
                                if (startingScale.ContainsKey(__instance.name))
                                {
                                    Main.mod.Logger.Log("Ship in dictionary:"+__instance.name);
                                    //check if the ship has had its scale not been changed.
                                    if (startingScale[__instance.name].x == child.transform.GetChild(0).transform.localScale.x)
                                    {
                                        child.transform.GetChild(0).gameObject.transform.localScale = child.transform.GetChild(0).gameObject.transform.localScale * resizeChangeValue;
                                        Main.mod.Logger.Log("Changing scale of the ship drive.");
                                    }

                                }
                                //If it does not exist, Decrease the scale and save it to the dictionary
                                else
                                {
                                    Main.mod.Logger.Log("Ship not in dictionary");
                                    startingScale.Add(__instance.name, child.transform.GetChild(0).gameObject.transform.localScale);
                                    child.transform.GetChild(0).gameObject.transform.localScale = child.transform.GetChild(0).gameObject.transform.localScale * resizeChangeValue;
                                    Main.mod.Logger.Log("Added ship to dictonary and changed scale");
                                }

                            }
                        }
                            
                    }

                }

                return true;
            }

        }

        [HarmonyPatch(typeof(ShipModelController), nameof(ShipModelController.DeactivateThrusters))]
        public class DeactivateThrustersPatch
        {
            public static bool Prefix(ShipModelController __instance)
            {
                bool modded_ship = false;

                // check if it exst
                for(int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    if (__instance.name.Contains(ClassReferences.getShipHulls[i].getHullName))
                        modded_ship = true;
                }
                    
                
                if (modded_ship)
                {
                    // loop through all thursters and deactivate
                    foreach (GameObject child in __instance.thrusterLocations)
                    {
                        // activate thruster particle effect
                        if (child.transform.GetChild(0) != null)
                            child.transform.GetChild(0).gameObject.SetActive(false);
                    }
                }
                return true;
            }

        }
    }
}

