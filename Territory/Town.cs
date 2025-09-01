using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace HexMap.Territory
{
    public class Town : ITerritory
    {
        public ulong TerritoryId { get; set; }
        public ulong PoliticalId { get; set; }

        public HashSet<ulong> ClaimedTiles { get; set; }

        public Town(ulong territoryId, ulong politicalId, List<ulong> claimedTiles)
        {
            TerritoryId = territoryId;
            PoliticalId = politicalId;
            foreach (var claimedTile in claimedTiles)
            {
                ClaimTile(claimedTile);
            }
        }

        public void ChangeOwner(ulong newOwnerId)
        {
            PoliticalId = newOwnerId;
        }

        public void ClaimTile(ulong id)
        {
            ClaimedTiles.Add(id);
        }

        public void UnClaimTile(ulong id)
        {
            ClaimedTiles.Remove(id);
        }
    }
}
