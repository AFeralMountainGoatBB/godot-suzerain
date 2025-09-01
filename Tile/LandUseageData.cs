using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HexMap.Tile
{
    public class LandUseageData
    { //all integer sizes should represent 1m^2, so 1=1m^2
        public static int maxSize = 5000; // in meters, equivalent to one hectare or acre depending on how im feelin TODO: Make a file with global settings such as this
        public int ForestArea { get; protected set; } // forest stored seperately to track forestation / amount of forest resources
        public int ConstructedArea { get; set; } // area actively managed by humans (fields, buildings, roads, pastures etc)
        public int UnusableArea { get; set; } // area not usable by humans
        public int WaterArea { get; set; }

        public LandUseageData()
        {
            ForestArea = 0;
            ConstructedArea = 0;
            UnusableArea = 0;
            WaterArea = 0;
        }

        public float GetForestPercentage()
        {
            var forestPercent = 100 * ((float)ForestArea / (float)maxSize);
            return forestPercent;
        }

        public float GetConstructedPercentage()
        {
            return 100 * (ConstructedArea / maxSize);
        }

        public int GetFreeSpace()
        {
            return maxSize - ForestArea - ConstructedArea - UnusableArea - WaterArea;
        }

        public int GetFreeWithForestedSpace() // callable when building where forest is
        {
            return maxSize - ConstructedArea - UnusableArea - WaterArea;
        }

        public bool AddToConstructedArea(int buildingFootprint) // true is successfully added
        {
            if (GetFreeSpace() >= buildingFootprint)
            {
                // easy, add to constructed space
                ConstructedArea = ConstructedArea + buildingFootprint;
                return true;
            }
            if (GetFreeWithForestedSpace() >= buildingFootprint)
            {
                // remove forested area then add to constructed area
                ForestArea = ForestArea - buildingFootprint;
                if (ForestArea < 0)
                {
                    ForestArea = 0; // cant have negative forest cover
                }
                ConstructedArea = ConstructedArea + buildingFootprint;
                return true;
            }
            return false;
        }

        public void SetForestArea(float percentCoverage)
        {
            ForestArea = (int)(maxSize * percentCoverage);
        }
    }
}
