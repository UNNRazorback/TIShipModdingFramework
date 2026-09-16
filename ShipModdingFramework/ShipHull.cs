using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipModdingFramework
{
    public class ShipHull
    {
        private String modBuildName = "";
        public String getModBuildName
        {
            get { return this.modBuildName;  }
        }

        private String driveName = "";
        public String getDriveName
        {
            get { return this.driveName; }
        }

        private String hullName = "";
        public String getHullName
        {
            get { return this.hullName; }
        }

        bool containsWeaponExplosionParticle = false;

        /// <summary>
        /// Initializes the ShipHull class
        /// </summary>
        /// <param name="modBuildName">The name of the mod build from the unity project</param>
        /// <param name="driveName">The name of the given drive</param>
        /// <param name="hullName">The name of the hull from the json file</param>
        public ShipHull(String modBuildName,String driveName,String hullName)
        { 
            this.modBuildName = modBuildName;
            this.driveName = driveName;
            this.hullName = hullName;
        }


    }
}
