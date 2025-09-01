using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HexMap.Building;

namespace HexMap.Tile.Economy
{
    //methods for starting construction and methods for checking construction progress?
    public static class Construction
    {
        public static void StartConstruction(IBuilding newBuilding, TileDataObject buildLocation)
        {
            if (buildLocation.EnoughRoomToBuild(newBuilding.Footprint))
            {
                //build it, make a construction site IBuilding, which will then be checked in the job cycle for progress, for now we just insta construct
                buildLocation.Build(newBuilding);
            }
        }
    }
}
