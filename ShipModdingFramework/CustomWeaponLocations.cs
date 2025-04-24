using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpanseShipsModActual
{
    public class CustomWeaponLocations
    {
        /*
         *  FOR CUSTOM SHIP WEAPONS LOCATINOS
         * 
         * 1- the slot is taken from the TIShipHull.json file using the Ship_Modules array as the index.
         * 2- __result returns the index of the specific weapon array
         * 3- for every ventral hull weapon, there has to be a dorsal hull weapon. Otherwise the game crashes
         * 4- For weapons if its two hull or four hull, you can do something like 
         * 
         * 
         * case 8:
         *   if(slot.Mount == Mount.TwoHull){
         *      __restult = 0
         *   
         *   }
         * 
         * it checks if its a hull slot and if thats the case it returns the first index.
         * 
         * 
         */




        [HarmonyDebug]
        [HarmonyPatch(typeof(DestroyerController), nameof(DestroyerController.SlotToWeaponMountIndex))]
        public class DestroyerControllerPatch
        {
            public static bool Prefix(DestroyerController __instance, ref int __result, int slot, Mount mount)
            {
                // PATCHING MORRIGAN
                if (__instance.name.Contains("Morrigan"))
                {
                    switch (slot)
                    {
                        case 7:
                            Main.mod.Logger.Log("Building first nose weapon");
                            __result = 0;
                            break;
                        case 8:
                            Main.mod.Logger.Log("Building second nose weapon");
                            __result = 1;
                            break;
                        case 9:
                            Main.mod.Logger.Log("Building first hull weapon");
                            __result = 0;
                            break;
                    }

                    return false;
                }


                return true;
            }

        }

        [HarmonyDebug]
        [HarmonyPatch(typeof(CruiserController), nameof(CruiserController.SlotToWeaponMountIndex))]
        public class CruiserControllerPatch
        {

            public static bool Prefix(CruiserController __instance, ref int __result, int slot, Mount mount)
            {


                if (__instance.name.Contains("Tachi"))
                {
                    switch (slot)
                    {
                        case 7:
                            Main.mod.Logger.Log("Building First nose weapon");
                            __result = 0;
                            break;
                        case 8:
                            Main.mod.Logger.Log("Building Second nose weapon");
                            __result = 1;
                            break;
                        case 10:
                            Main.mod.Logger.Log("Building First hull weapon");
                            __result = 0;
                            break;
                        case 13:
                            __result = 1;
                            Main.mod.Logger.Log("Building second hull weapon");
                            break;
                        case 15:
                            __result = 2;
                            Main.mod.Logger.Log("Building third hull weapon");
                            break;
                    }

                    return false;
                }

                return true;
            }

        }
    }

    [HarmonyDebug]
    [HarmonyPatch(typeof(BattleshipController),nameof(BattleshipController.SlotToWeaponMountIndex))]
    public class BattleshipControllerPatch
    {

        public static bool Prefix(BattleshipController __instance, ref int __result, int slot, Mount mount)
        {
            if (__instance.name.Contains("Scirocco"))
            {
                switch (slot)
                {
                    case 7:
                        Main.mod.Logger.Log("Building first nose weapon");
                        __result = 0;
                        break;
                    case 8:
                        Main.mod.Logger.Log("Building second nose weapon");
                        __result= 1;
                        break;
                    case 9:
                        __result = 0;
                        break;
                    case 10:
                        __result = 1;
                        break;
                    case 12:
                        __result = 2;
                        break;
                    case 13:
                        __result = 3;
                        break;
                    case 16:
                        __result = 4;
                        break;

                }

                return false;
            }

            return true;
        }

    }
}
