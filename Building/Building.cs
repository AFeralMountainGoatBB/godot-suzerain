using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace HexMap.Building
{
    // public class
    public class Building
    {
        public int BuildingId { get; set; }
        public string BuildingName { get; set; }
        public int Footprint { get; protected set; } // size is m/sq
        public int BuildEffort { get; protected set; } // build hours / days
        public int Maintenance { get; protected set; } // maintainence hours / days
        public string Description { get; protected set; } // maintainence hours / days
    }

    public class MarketSquare : Building
    {
        public MarketSquare()
        {
            BuildingId = 1;
            BuildingName = "Market Square";
            Footprint = 50;
            BuildEffort = 10;
            Maintenance = 10;
            Description = "This is a Market square, it markets squares";
        }
    }

    public class Field : Building
    {
        public Field()
        {
            BuildingId = 2;
            BuildingName = "Field";
            Footprint = 50;
            BuildEffort = 10;
            Maintenance = 10;
            Description = "This is a Field, it fields";
        }
    }

    public class House : Building
    {
        public House()
        {
            BuildingId = 3;
            BuildingName = "House";
            Footprint = 50;
            BuildEffort = 10;
            Maintenance = 10;
            Description = "This is a House, it houses";
        }
    }
}
