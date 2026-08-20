using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Graphics.ChunkRendering;
using OurCraft.World.WorldData;

namespace OurCraft.Blocks.Meshing
{
    //face data to index
    public enum CubeFaces
    {
        BOTTOM,
        TOP,
        FRONT,
        BACK,
        RIGHT,
        LEFT
    }

    //face culling data for blocks to use
    public enum FaceType
    {
        AIR,
        FULLBLOCK,      //regular cube face
        CUTOUT,         //things like stairs
        BOTTOMSLAB,     //botom part of slab
        TOPSLAB,        //top slab
        INDENTED,       //faces that are not on the edge of a cube 
        WATER,          //water (duh)
        WATERTOP,
        WATERBOTTOM,
        GLASS,          //duh
        LEAVES,         //never culled
    }

    //different animation types for different blocks
    enum AnimationType
    {
        None = 0,
        Leaves = 1,
        Water = 2,
    }

    //represents a shape of a block so that the meshing code is more abstract and clean
    public abstract class BlockShape
    {       
        public bool IsFullOpaqueBlock { get; set; } = false;
        public bool IsTranslucent { get; set; } = false;

        //how does this block shape get added to the world based on state
        public virtual void AddBlockMesh(Vector3 pos, NeighborBlocks nb, SubChunkMesh mesh, ChunkSectionNeighbors nc) { }

        //gets the face type from a specified block state
        public virtual FaceType GetBlockFace(CubeFaces faceSide, BlockState state) { return FaceType.FULLBLOCK; }

        //helpers for getting faces
        public static CubeFaces FaceNameToCubeFace(string name)
        {
            return name switch
            {
                "Bottom" => CubeFaces.BOTTOM,
                "Top" => CubeFaces.TOP,
                "Front" => CubeFaces.FRONT,
                "Back" => CubeFaces.BACK,
                "Right" => CubeFaces.RIGHT,
                "Left" => CubeFaces.LEFT,
                _ => CubeFaces.BOTTOM,
            };
        }

        //get the current face type from json string value
        public static FaceType FaceTypeFromString(string name)
        {
            return (FaceType)Enum.Parse(typeof(FaceType), name.ToUpper());
        }
    }
}
