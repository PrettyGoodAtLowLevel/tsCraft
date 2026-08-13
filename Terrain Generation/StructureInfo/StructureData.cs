using OpenTK.Mathematics;
using OurCraft.Terrain_Generation.Data;

namespace OurCraft.Terrain_Generation.StructureInfo
{
    //start position of a structure + what structure variation
    public readonly struct StructureStart
    {
        public readonly Structure Structure;
        public readonly int Seed;
        public readonly Vector3i StartPos;

        //ctor
        public StructureStart(Structure Structure, int Seed, Vector3i StartPos)
        {
            this.Structure = Structure;
            this.Seed = Seed;
            this.StartPos = StartPos;
        }
    }

    //identifies what type of placement style this structure has to resolve structure collisions
    public enum StructurePlacementType
    {
        Floating,       //floating, y level
        OnSurface,      //mid y level to high y level
        Underwater,     //self explanatory, mid y level
        Underground,    //dungeons, mineshafts, low y level
    }

    //defines the rotation of a structure when placed (relative to the y axis)
    public enum StructureRotationType
    {
        NORTH,  //default
        EAST,
        SOUTH,
        WEST,
    }

    //helper for saving and placing structures
    public struct StructureSaveBounds
    {
        public Vector3i Origin;

        public int Width;
        public int Height;
        public int Depth;

        public StructureSaveBounds(Vector3i a, Vector3i b)
        {
            Origin = new Vector3i(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z));

            Width = Math.Abs(a.X - b.X) + 1;
            Height = Math.Abs(a.Y - b.Y) + 1;
            Depth = Math.Abs(a.Z - b.Z) + 1;
        }
    }

    //structure file reference
    public class StructureSchematic
    {
        public string fileReference = "";
    }
}