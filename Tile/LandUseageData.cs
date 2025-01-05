using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HexMap.Tile
{
    public class LandUseageData
    { //all integer sizes should represent 1m^2, so 1=1m^2
        public static int maxSize = 10000; // in meters, equivalent to one hectare TODO: Make a file with global settings such as this
        public int forestArea { get; protected set; } // forest stored seperately to track forestation / amount of forest resources
        public int constructedArea { get; set; } // area actively managed by humans (fields, buildings, roads, pastures etc)
        public int unusableArea { get; set; } // area not usable by humans
        public int waterArea { get; set; }

        public LandUseageData()
        {
            maxSize = 10000;
            forestArea = 0;
            constructedArea = 0;
            unusableArea = 0;
            waterArea = 0;
        }

        public int GetFreeSpace()
        {
            return maxSize - forestArea - constructedArea - unusableArea - waterArea;
        }

        public int GetFreeWithForestedSpace() // callable when building where forest is
        {
            return maxSize - constructedArea - unusableArea - waterArea;
        }

        public bool AddToConstructedArea(int buildingFootprint) // true is successfully added
        {
            if (GetFreeSpace() >= buildingFootprint)
            {
                // easy, add to constructed space
                constructedArea = constructedArea + buildingFootprint;
                return true;
            }
            if (GetFreeWithForestedSpace() >= buildingFootprint)
            {
                // remove forested area then add to constructed area
                forestArea = forestArea - buildingFootprint;
                if (forestArea < 0)
                {
                    forestArea = 0; // cant have negative forest cover
                }
                constructedArea = constructedArea + buildingFootprint;
                return true;
            }
            return false;
        }

        public void SetForestArea(float percentCoverage)
        {
            forestArea = (int)(maxSize * percentCoverage);
        }
    }
}
