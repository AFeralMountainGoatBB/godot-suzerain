using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace HexMap.Building
{
    // public class
    public interface IBuilding
    {
        public int BuildingTypeId { get; set; }
        public string BuildingName { get; set; }
        public int Footprint { get; protected set; } // size is m/sq
        public int BuildEffort { get; protected set; } // build hours / days
        public int Maintenance { get; protected set; } // maintainence hours / days why cant i spell this damn word
        public string Description { get; protected set; }
        public int BuildingInstanceId { get; set; }
        //resources needed to construct
        //work hours and types needed to construct
        //housing provided by finished building
        //jobs provided by finished building
        //other bonuses provided by building?
    }

    public class MarketSquare : IBuilding
    {
        public MarketSquare()
        {
            BuildingTypeId = 1;
            BuildingName = "Market Square";
            Footprint = 50;
            BuildEffort = 10;
            Maintenance = 10;
            Description = "This is a Market square, it markets squares";
        }

        public int BuildingTypeId { get; set; }
        public int BuildingInstanceId { get; set; }
        public string BuildingName { get; set; }
        public int Footprint { get; set; }
        public int BuildEffort { get; set; }
        public int Maintenance { get; set; }
        public string Description { get; set; }
    }

    public class Field : IBuilding
    {
        public Field()
        {
            BuildingTypeId = 2;
            BuildingName = "Field";
            Footprint = 50;
            BuildEffort = 10;
            Maintenance = 10;
            Description = "This is a Field, it fields";
        }

        public int BuildingTypeId { get; set; }
        public int BuildingInstanceId { get; set; }
        public string BuildingName { get; set; }
        public int Footprint { get; set; }
        public int BuildEffort { get; set; }
        public int Maintenance { get; set; }
        public string Description { get; set; }
    }

    public class House : IBuilding
    {
        public House()
        {
            BuildingTypeId = 3;
            BuildingName = "House";
            Footprint = 50;
            BuildEffort = 10;
            Maintenance = 10;
            Description = "This is a House, it houses";
        }

        public int BuildingTypeId { get; set; }
        public int BuildingInstanceId { get; set; }
        public string BuildingName { get; set; }
        public int Footprint { get; set; }
        public int BuildEffort { get; set; }
        public int Maintenance { get; set; }
        public string Description { get; set; }
    }
}
