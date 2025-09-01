using System;
using System.Collections.Generic;
using System.Dynamic;
using Godot;

namespace HexMap.Territory
{
    public interface ITerritory
    {
        //Id of territory
        public ulong TerritoryId { get; set; }

        //political owner of territory
        public ulong PoliticalId { get; set; }

        //id map of tiles that belong to the territory?
        public HashSet<ulong> ClaimedTiles { get; set; } //is location necessary?

        public void UnClaimTile(ulong id);
        public void ClaimTile(ulong id);

        public void ChangeOwner(ulong newOwnerId);
    }
}
