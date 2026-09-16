using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityModManagerNet;
using static UnityEngine.UI.DefaultControls;

namespace ShipModdingFramework
{

    public class Main
    {


   

        public static bool enabled;
        public static UnityModManager.ModEntry mod;
        public static Settings settings;


        // THRSUTER EFFECTS - DONT CHANGE THEM
        #region Thruster Settings

        public static GameObject[] thruster_effects = new GameObject[12];


        #endregion

        // TODO - MAKE IT SO THAT THE DRIVE HAS THE DRIVE EFFECTS


        

        //Boilerplate code, the entry point to the mod
        [HarmonyDebug]
        static bool Load(UnityModManager.ModEntry modEntry)
        {

            Harmony.DEBUG = true;

            FileLog.Log("STARTED");
            modEntry.Logger.Log("STARTED");

            var harmony = new Harmony(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            settings = Settings.Load<Settings>(modEntry);
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            mod = modEntry;
            modEntry.OnToggle = OnToggle;
            return true;
        }

        //Boilerplate code, called when the user toggles the mod on/off in UMM in-game
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            enabled = value;
            return true;
        }

        //Boilerplate code, draws the configurable settings in the UMM
        static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Draw(modEntry);
        }

        //Boilerplate code, saves settings changes to the xml file
        static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Save(modEntry);
        }
    }

    //Settings class to interface with Unity Mod Manager
    public class Settings : UnityModManager.ModSettings, IDrawable
    {
        //TODO: switch to localization once it is available
        [Draw("Enable Debug Setting", Collapsible = true)] public bool enableDebug = true;
        // [Draw("Enable Debug",Collapsible =true)] 

        //Boilerplate code to save your settings to a Settings.xml file when changed
        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
        //Hook to allow to do things when a value is changed, if you want
        public void OnChange()
        {
            if (enableDebug)
            {
                Harmony.DEBUG = true;
            }
            else
            {
                Harmony.DEBUG = false;
            }
        }
    }


    
}