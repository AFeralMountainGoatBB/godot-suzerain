using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace HexMap.GUI.Layers
{
    public partial class LayerObject : Sprite2D
    {
        public Image VisualResource { get; set; }

        public LayerObject(Vector2 globalPosition, Placeable type)
        {
            GlobalPosition = globalPosition;
            VisualResource = type switch
            {
                Placeable.Trees => Image.LoadFromFile($"res://smallTrees.png"),
                Placeable.Building => Image.LoadFromFile("$res://smallHouse.png"),
                _ => Image.LoadFromFile(""),
            };
            this.Texture = ImageTexture.CreateFromImage(VisualResource);
        }
    }
}
