using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Audio.Core;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Blocks.Meshing;
using OurCraft.Entities.Internal;
using OurCraft.Graphics;
using OurCraft.Graphics.EntityRendering;
using OurCraft.Graphics.Settings;
using OurCraft.TerrainGeneration;
using OurCraft.TerrainGeneration.Registries;
using OurCraft.Utility;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft
{
    //main application layer
    public class Game : GameWindow
    {
        readonly ThreadPoolSystem lightThread;
        readonly ThreadPoolSystem chunkWorkerThread;
        readonly ChunkManager world;        
        readonly Renderer renderer;

        //creates audio provider, block data, entity data, then chunk manager + renderer
        public Game(NativeWindowSettings settings): base(GameWindowSettings.Default, settings)
        {
            AudioProvider.Initialize();

            EntityTextureManager.LoadAllTextures(FileConstants.ASSETS_PATH + "/Textures/Mc Skins/", debug: false);
            BlockTextureManager.LoadAllTextures(FileConstants.ASSETS_PATH + "/Textures/BlockTextures/", debug:false);       
            BlockRegistry.InitBlocks();

            OverworldGenerator.SetGlobalBlocks();
            StructureRegistry.InitStructures(FileConstants.WORLD_GEN_DATA_PATH + "StructureJsons/");
            SurfaceFeatureRegistry.InitSurfaceFeatures(FileConstants.WORLD_GEN_DATA_PATH + "SurfaceFeatures");
            DepositRegistry.InitDeposits(FileConstants.WORLD_GEN_DATA_PATH + "Deposits/");
            BiomeRegistry.Init(FileConstants.WORLD_GEN_DATA_PATH + "Biomes/");

            EntityManager.InitPlayer();
            Time.Reset();
        
            lightThread = new(threadCount: 1, "lighting");
            chunkWorkerThread = new(threadCount: 4, "chunkWorker");

            world = new ChunkManager(renderDistance:12, simDistance:6, chunkWorkerThread, lightThread);          
            renderer = new Renderer(ref world, RenderingConstants.SCREEN_WIDTH, RenderingConstants.SCREEN_HEIGHT);

            ShaderLoader.LoadShaders();
            RendererSkySettingsConfig.SetFogStart(world.RenderDistance * 16 - 30);
            RendererSkySettingsConfig.SetFogEnd(world.RenderDistance * 16 - 10);
        }

        //first load, create resources here
        protected override void OnLoad()
        {           
            base.OnLoad();
            CursorState = CursorState.Grabbed;
        }

        //rendering one frame, called after update, render things here
        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);  
            using (Profiler.Scope("Rendering")) renderer.RenderSceneFrame();                     
            SwapBuffers();
        }

        //update, things like physics gameplay
        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            using (Profiler.Scope("Fixed Update")) EntityManager.FixedUpdate(world);
            using (Profiler.Scope("Update")) EntityManager.Update(world, KeyboardState, MouseState);     

            world.Update();
            Time.Increment(args);
            AudioProvider.Update();

            if (KeyboardState.IsKeyPressed(Keys.D0)) renderer.DebugChunkRender();
            if (KeyboardState.IsKeyPressed(Keys.Escape)) Close();
        }

        //when closing the screen or done playing, manage resources here
        protected override void OnUnload()
        {
            base.OnUnload();

            AudioProvider.Dispose();
            chunkWorkerThread.Dispose();
            lightThread.Dispose();
        }

        //any logic when rezising the screen
        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            renderer.ResizeScene(Size.X, Size.Y);
        }
    }
}