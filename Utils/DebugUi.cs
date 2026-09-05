using ImGuiNET;
using OpenTK.Mathematics;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Blocks.Meshing;
using OurCraft.Entities.Internal;
using OurCraft.Graphics;
using OurCraft.Graphics.EntityRendering.ModelLoading;
using OurCraft.Graphics.UiRendering;
using OurCraft.TerrainGeneration;
using OurCraft.TerrainGeneration.Data;
using OurCraft.TerrainGeneration.Noise;
using OurCraft.TerrainGeneration.Registries;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Utils
{
    //does im gui stuff for us
    public static class DebugUI
    {
        //past terrain gen calculation info
        static NoiseRegion noiseRegion = new();
        static float con, ero, riv;
        static TemperatureIndex temp;
        static HumidityIndex humid;
        static VegetationIndex veg;
        static bool slowmo = false;

        //shows all debug ui info
        public static void Render(ChunkManager world)
        {
            ImGui.Begin("Debug UI");

            //debugs engine features
            if (ImGui.BeginTabBar("Engine Debug"))
            {
                RenderPerformance();
                RenderRendering();
                RenderChunkPerformance();

                RenderWorld(world);
                RenderECS();

                RenderTerrainGen();
                RenderRegestries();

                ImGui.EndTabBar();
            }

            //debugs game features
            if (ImGui.BeginTabBar("Game Debug"))
            {
                ImGui.EndTabBar();
            }
            
            ImGui.End();
        }

        //renders general performance stats to debug window
        private static void RenderPerformance()
        {
            if (ImGui.BeginTabItem("Performance"))
            {
                ImGui.Text($"FPS: {1.0 / Time.DeltaTime:F0}");
                ImGui.Text($"Frame: {Time.DeltaTime * 1000:F2} ms");

                ImGui.Separator();

                ImGui.Text($"World Load: {Profiler.GetProfileEntry("World Load").LastMs} ms");
                ImGui.Text($"Fixed Update: {Profiler.GetProfileEntry("Fixed Update").LastMs} ms");
                ImGui.Text($"Update: {Profiler.GetProfileEntry("Update").LastMs} ms");
                ImGui.Text($"Rendering: {Profiler.GetProfileEntry("Rendering").LastMs} ms");

                ImGui.EndTabItem();
            }
        }

        //renders chunk generation performance to debug window
        private static void RenderChunkPerformance()
        {
            if (ImGui.BeginTabItem("Chunk Gen"))
            {
                ImGui.Text($"Average Terrain Gen Time: {(int)Profiler.GetProfileEntry("Terrain Gen").AverageMs} ms");
                ImGui.Text($"Average Structure Gen Time: {(int)Profiler.GetProfileEntry("Structure Gen").AverageMs} ms");
                ImGui.Text($"Average Lighting Time: {(int)Profiler.GetProfileEntry("Lighting").AverageMs} ms");
                ImGui.Text($"Average Mesh Gen Time: {(int)Profiler.GetProfileEntry("Mesh Gen").AverageMs} ms");
                ImGui.Text($"Average GL Upload Time: {(int)Profiler.GetProfileEntry("GL Upload").AverageMs} ms");

                ImGui.EndTabItem();
            }
        }

        //renders rendering stats to debug window
        private static void RenderRendering()
        {
            if (ImGui.BeginTabItem("Rendering"))
            {
                ImGui.Checkbox("Wireframe", ref Renderer.Settings.DrawWireFrame);
                ImGui.Text($"Visible Chunks: {Renderer.VisibleSubchunkCount}");
                ImGui.Text($"Visible Entities:  {Renderer.VisibleEntities}");

                ImGui.Separator();

                ImGui.Text($"Total Chunk Vertex Count: {Renderer.ChunkVertexCount}");
                ImGui.Text($"Total Solid Chunk Vertex Count: {Renderer.ChunkSolidVertexCount}");
                ImGui.Text($"Total Transparent Chunk Vertex Count: {Renderer.ChunkTransparentVertexCount}");

                ImGui.Separator();

                ImGui.Text($"Opaque Chunk Render Time: {(float)Profiler.GetProfileEntry("Chunk Rendering Opaque").LastMs} ms");
                ImGui.Text($"Trasnparent Chunk Render Time: {(float)Profiler.GetProfileEntry("Chunk Rendering Transparent").LastMs} ms");
                ImGui.Text($"Entity Render Time: {(float)Profiler.GetProfileEntry("Entity Rendering").LastMs}  ms");

                ImGui.EndTabItem();
            } 
        }

        //renders world data to debug window
        private static void RenderWorld(ChunkManager world)
        {
            if (ImGui.BeginTabItem("World"))
            {
                ImGui.Text($"Loaded Regions: {world.TotalRegions}");
                ImGui.Text($"Loaded Chunks: {world.TotalChunks}");
                ImGui.Text($"Renderable Chunks: {world.TotalRenderableChunks}");
                ImGui.Text($"Simulation Chunks: {world.TotalSimChunks}");
                ImGui.Text($"Buffer Chunks: {world.TotalBufferChunks}");

                ImGui.Separator();

                ImGui.SliderInt($"Render Distance: ", ref world.renderd, 2, 32);
                ImGui.Text($"World Distance: {world.WorldDistance}");

                ImGui.Separator();

                ImGui.Text($"Gen queued chunks: {world.terrainGenerationQueue.Count}");
                ImGui.Text($"Structure queued chunks: {world.structurePlacementQueue.Count}");
                ImGui.Text($"Lighting queued chunks: {world.lightPropagationQueue.Count}");
                ImGui.Text($"Remesh queued chunks: {world.remeshGenerationQueue.Count}");
                ImGui.Text($"Mesh queued chunks:  {world.meshGenerationQueue.Count}");
                ImGui.Text($"Upload queued chunks: {world.gpuUploadQueue.Count}");
                ImGui.Text($"Scheduled Block Updates: {world.scheduledTickManager.Count}");

                ImGui.EndTabItem();
            }
        }

        //renders ecs data to debug window
        private static void RenderECS()
        {
            if (ImGui.BeginTabItem("ECS"))
            {
                ImGui.Checkbox("Activate Slowmo", ref slowmo);
                Time.TimeScale = slowmo ? 0.25 : 1;

                ImGui.Text($"Total Entities: {EntityManager.EntityCount}");
                ImGui.Text($"Player Entity Name: {EntityManager.PlayerEntityName}");
                ImGui.Text($"Physics Alpha: {EntityManager.Alpha:F3}");
                ImGui.Text($"Physics Accumulation: {EntityManager.Accum:F3}");

                ImGui.EndTabItem();
            }
        }

        //renders terrain generation to debug window
        private static void RenderTerrainGen()
        {
            const string empty = "Empty Biome";
            if (ImGui.BeginTabItem("Terrain Gen"))
            {
                //calculates terrain generation stuff before displaying it
                if (ImGui.Button("Calculate Terrain Gen"))
                {
                    Entity? ent = EntityManager.GetEntity(EntityManager.PlayerEntityName);
                    Vector3d worldPosition = Vector3d.Zero;
                    if (ent != null) worldPosition = ent.Transform.WorldPosition;

                    int x = (int)worldPosition.X;
                    int z = (int)worldPosition.Z;

                    noiseRegion = OverworldGenerator.GetTerrainRegion(x, z);

                    con = NoiseRouter.GetRegionalNoise(x, z);
                    ero = NoiseRouter.GetErosionNoise(x, z);
                    riv = NoiseRouter.GetRiverNoise(x, z);

                    float t = NoiseRouter.GetTemperatureNoise(x, z);
                    float h = NoiseRouter.GetHumidityNoise(x, z);
                    float v = NoiseRouter.GetVegetationNoise(x, z);

                    float ft = SplineRouter.temperatureSpline.Evaluate(t);
                    float fh = SplineRouter.humiditySpline.Evaluate(h);
                    float fv = SplineRouter.vegetationSpline.Evaluate(v);

                    temp = (TemperatureIndex)ft;
                    humid = (HumidityIndex)fh;
                    veg = (VegetationIndex)fv;
                }

                ImGui.Text($"Current Biome: {(noiseRegion.biome != null ? noiseRegion.biome.Name : empty)}");
                ImGui.Text($"Height Offset: {(int)noiseRegion.heightOffset}");
                ImGui.Text($"Amplification: {NoiseRouter.DebugAmplification(noiseRegion.amplification)}");
                ImGui.Text($"Cave Amplification: {NoiseRouter.DebugCaveSize(noiseRegion.caveAmp)}");

                ImGui.Separator();

                ImGui.Text($"Continentalness: {NoiseRouter.DebugRegionalNoise(con)}");
                ImGui.Text($"Erosion: {NoiseRouter.DebugErosionNoise(ero)}");
                ImGui.Text($"River: {NoiseRouter.DebugRiverNoise(riv)}");

                ImGui.Separator();

                ImGui.Text($"Temperature: {temp}");
                ImGui.Text($"Humidity: {humid}");
                ImGui.Text($"Vegation: {veg}");

                ImGui.EndTabItem();
            }
        }

        //renders regestries info to the debug window
        private static void RenderRegestries()
        {
            if (ImGui.BeginTabItem("Regestries"))
            {
                ImGui.Text($"Regestered Biomes: {BiomeRegistry.allBiomes.Count}");
                ImGui.Text($"World Gen Biomes: {BiomeRegistry.worldGenBiomes.Count}");
                ImGui.Text($"Regestered Deposits: {DepositRegistry.GetAllDeposits().Count()}");
                ImGui.Text($"Regestered Structures: {StructureRegistry.GetAllStructures().Count()}");
                ImGui.Text($"Regestered Surface Features: {SurfaceFeatureRegistry.Count}");

                ImGui.Separator();

                ImGui.Text($"Regestered Blocks: {BlockRegistry.BlockCount}");
                ImGui.Text($"Regestered Block Textures: {BlockTextureManager.TextureCount}");
                ImGui.Text($"Regestered Entity Textures: {EntityTextureManager.TextureCount}");
                ImGui.Text($"Regestered UI Textures: {UiTextureManager.TextureCount}");

                ImGui.EndTabItem();
            }
        }
    }
}