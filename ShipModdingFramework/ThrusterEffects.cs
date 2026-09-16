using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Modding;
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
            public static bool Prefix(ShipModelController __instance)
            {
                bool modded_ship = false;

                for (int i = 0; i < ClassReferences.getShipHulls.Count; i++)
                {
                    if (__instance.name.Contains(ClassReferences.getShipHulls[i].getHullName))
                        modded_ship = true;
                }



                if (modded_ship)
                {

                    Main.mod.Logger.Log("GETTING THRUSTER FOR " + __instance.name);
                    // loop through all thursters and deactivate
                    foreach (GameObject child in __instance.thrusterLocations)
                    {

                        // activate thruster particle effect
                        Main.mod.Logger.Log("GOT THRUSTER OBJECT");

                        if (child.transform.GetChild(0) != null)
                            child.transform.GetChild(0).gameObject.SetActive(true);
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
                for (int i = 0; i < ClassReferences.getShipHulls.Count; i++)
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

        [HarmonyDebug]
        [HarmonyPatch(typeof(ShipModelController),nameof(ShipModelController.ActivateRandomThruster))]
        public class ActivateRandomThrusterPatch
        {
            public static bool Prefix(ShipModelController __instance,ref ParticleSystem __result) {

                Main.mod.Logger.Log("Activating random thruster");
                if (!__instance.gameObject.transform.Find("DummyParticleMD"))
                {
                    Main.mod.Logger.Log("No dummy particle system");
                    GameObject gameObject = new GameObject();
                    gameObject.name = "DummyParticleMD";
                    gameObject.AddComponent<ParticleSystem>();
                    gameObject.SetActive(false);
                    gameObject.transform.SetParent(__instance.transform, false);
                }

                Main.mod.Logger.Log("object has particle system");
                __result = __instance.gameObject.transform.Find("DummyParticleMD").GetComponent<ParticleSystem>();

                return false;
            }
        }
        

    }
}

