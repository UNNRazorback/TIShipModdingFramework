using PavonisInteractive.TerraInvicta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipModdingFramework
{
    public static class ClassReferences
    {
    
     
        static List<ShipHull> shipHulls = new List<ShipHull>();
        public static List<ShipHull> getShipHulls
        {
            get { return shipHulls; }
        }




        /// <summary>
        /// Adds a ship hull to the class references list
        /// </summary>
        /// <param name="mod_build_name">The mod build name form the unity project</param>
        /// <param name="json_hull_name">The name of the ship from the json file</param>
        /// <param name="ship_drive_name">The name of the ships drive game object</param>
        public static void AddHull(string mod_build_name,string json_hull_name,string ship_drive_name)
        {
            shipHulls.Add(new ShipHull(mod_build_name,ship_drive_name,json_hull_name));
        }


        /// <summary>
        /// Searches through the array and returns a given index
        /// </summary>
        /// <param name="name">The name of the ship you want to find</param>
        /// <returns>-1 if it cannot find the ship. Otherwise it returns the given index from shipHulls</returns>
        public static int GetShipHullFromName(String name)
        {
            // loops through and searches to find the name
            for (int i = 0; i < getShipHulls.Count; i++)
            {
                if (getShipHulls[i].getHullName.Contains(name)) {
                    return i;
                }
            }

            //if it doesnt it returns -1
            return -1;
        }

       /// <summary>
       /// Returns a boolean value depending if the ship is in the shipHulls list
       /// </summary>
       /// <param name="name">the name of the ship you want to find</param>
       /// <returns>true if it can find the ship. Otherwise it returns false</returns>
        public static bool DoesShipHullsContainName(String name)
        {
            if (GetShipHullFromName(name) == -1)
                return false;
            return true;
        }
    }
}
