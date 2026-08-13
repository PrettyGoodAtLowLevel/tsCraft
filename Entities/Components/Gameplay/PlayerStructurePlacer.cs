using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities.Components.Rendering;
using OurCraft.Entities.Internal;
using OurCraft.Terrain_Generation.StructureInfo;
using OurCraft.Utility;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Entities.Components.Gameplay
{
    //helper component for saving and loading structures from the player
    public class PlayerStructurePlacer : Component
    {
        public Vector3i structureBoundsMin = Vector3i.Zero;
        public Vector3i structureBoundsMax = Vector3i.Zero;
        Entity? wireFrameBounds;

        internal override void Register()
        {
            BaseSystem<PlayerStructurePlacer>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<PlayerStructurePlacer>.Unregister(this);
        }

        //manages placing and saving structures + debug
        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            SaveStructureInteractions(world, kb);
            PlaceStructureInteractions(world, kb);

            if (kb.IsKeyPressed(Keys.N)) UpdateWireFrameBounds();
            if (kb.IsKeyPressed(Keys.M)) RemoveWireFrame();
        }

        //saves a structure from the min and max points
        void SaveStructureInteractions(ChunkManager world, KeyboardState kb)
        {
            if (kb.IsKeyPressed(Keys.D1))
            {
                StructureSaveBounds bounds = new StructureSaveBounds(structureBoundsMin, structureBoundsMax);

                Console.Clear();
                Console.Write("Structure Name (x to quit): ");

                string name = Console.ReadLine() ?? "structure";
                if (name.Equals("x")) return;
                StructureSaver.SaveStructure(bounds.Origin, bounds.Height, bounds.Depth, bounds.Width, world, $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/{name}.structure");

                Console.WriteLine();
                Console.WriteLine("Saved.");
            }
        }

        //places a structure given an offset from the player
        void PlaceStructureInteractions(ChunkManager world, KeyboardState kb)
        {
            if (kb.IsKeyPressed(Keys.D2))
            {
                Console.Clear();

                Console.Write("Structure Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Destination X Offset: ");
                int ox = int.Parse(Console.ReadLine()!);

                Console.Write("Destination Y Offset: ");
                int oy = int.Parse(Console.ReadLine()!);

                Console.Write("Destination Z Offset: ");
                int oz = int.Parse(Console.ReadLine()!);

                Console.Write("Structure Rotation: ");
                StructureRotationType rot = (StructureRotationType)Enum.Parse(typeof(StructureRotationType), Console.ReadLine()!);

                if (name == null) return;
                if (!File.Exists($"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/{name}.structure"))
                {
                    Console.WriteLine("Structure Does Not Exist!");
                    return;
                }

                Vector3i destination = (Vector3i)(Transform.WorldPosition + new Vector3i(ox, oy, oz));
                StructureSaver.PlaceStructureInWorld(destination, $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/{name}.structure", world, rot);

                Console.WriteLine();
                Console.WriteLine("Loaded.");
            }
        }

        //draws a debug wireframe AABB that shows all blocks between structure min and max
        public void UpdateWireFrameBounds()
        {
            RemoveWireFrame();

            Vector3i min = new Vector3i(
                Math.Min(structureBoundsMin.X, structureBoundsMax.X),
                Math.Min(structureBoundsMin.Y, structureBoundsMax.Y),
                Math.Min(structureBoundsMin.Z, structureBoundsMax.Z));

            Vector3i max = new Vector3i(
                Math.Max(structureBoundsMin.X, structureBoundsMax.X), 
                Math.Max(structureBoundsMin.Y, structureBoundsMax.Y),
                Math.Max(structureBoundsMin.Z, structureBoundsMax.Z));

            wireFrameBounds = EntityManager.AddEntity("WireFrameBounds");
            wireFrameBounds.Transform.localPosition = min;

            DebugRenderBox renderBox = wireFrameBounds.AddComponent<DebugRenderBox>();

            renderBox.min = Vector3.Zero;
            renderBox.max = (Vector3)(max - min + Vector3i.One);
            renderBox.SetUpRenderBox(Vector3.UnitZ);
        }

        //removes wireframe from scene
        public static void RemoveWireFrame()
        {
            EntityManager.RemoveEntity("WireFrameBounds");
        }
    }
}
