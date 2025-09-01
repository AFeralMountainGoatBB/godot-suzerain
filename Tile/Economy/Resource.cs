using System.Threading.Tasks.Dataflow;

namespace HexMap.Tile.Economy
{
    public interface IResource
    {
        public string Name { get; set; }
        public double Mass { get; set; }
        public double Weight { get; set; }
    }

    public class Foodstuff : IResource
    {
        public Foodstuff()
        {
            Name = "Foodstuff";
            Mass = 1.0;
            Weight = 1.0;
        }

        public string Name { get; set; }
        public double Mass { get; set; }
        public double Weight { get; set; }
    }
}
