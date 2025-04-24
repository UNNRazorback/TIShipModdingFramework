using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ExpanseShipsModActual
{
    public class ThrusterEffectsFixes
    {
        [HarmonyPatch(typeof(ShipModelController),nameof(ShipModelController.ActivateThrusters))]
        public class ActivateThrustersPatch
        {
            public static bool Prefix(ShipModelController __instance, bool playAudio)
            {
                bool modded_ship = false;

                // check if it exst
                foreach (string str in Main.ship_hull_names)
                {
                    if (__instance.name.Contains(str))
                    {
                        modded_ship = true;
                        break;
                    }
                }

                Main.mod.Logger.Log("GETTING THRUSTER FOR " + __instance.name);
                
                if(modded_ship)
                {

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
                foreach(string str in Main.ship_hull_names)
                {
                    if (__instance.name.Contains(str))
                    {
                        modded_ship = true;
                        break;
                    }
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
