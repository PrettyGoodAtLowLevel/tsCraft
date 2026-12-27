using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Audio.Core;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Blocks.Meshing;
using OurCraft.Graphics;
using OurCraft.Graphics.EntityRendering.ModelLoading;
using OurCraft.Graphics.Settings;
using OurCraft.Graphics.UiRendering;
using OurCraft.TerrainGeneration;
using OurCraft.TerrainGeneration.Registries;
using OurCraft.Utils;
using OurCraft.World.WorldData.ChunkManaging;
using ImGuiNET;
using OpenTK.DearImGui;
using OurCraft.Entities;
using OurCraft.Gameplay.Mobs;

namespace OurCraft
{
    //main application layer
    public class Game : GameWindow
    {
        readonly ThreadPoolSystem lightThread;
        readonly ThreadPoolSystem chunkWorkerThread;
        readonly ChunkManager world;        
        readonly Renderer renderer;
        readonly ImGuiController debugUI;
        public static bool Debug { get; set; }

        //creates audio provider, block data, entity data, then chunk manager + renderer
        public Game(NativeWindowSettings settings): base(GameWindowSettings.Default, settings)
        {
            AudioProvider.Initialize();
            debugUI = new ImGuiController(wnd:this);

            UiTextureManager.LoadAllTextures(FileConstants.ASSETS_PATH + "/Textures/UI/", debug: false);
            EntityTextureManager.LoadAllTextures(FileConstants.ASSETS_PATH + "/Textures/Mc Skins/", debug: false);
            BlockTextureManager.LoadAllTextures(FileConstants.ASSETS_PATH + "/Textures/BlockTextures/", debug:false);       
            BlockRegistry.InitBlocks();
            
            OverworldGenerator.SetGlobalBlocks();
            StructureRegistry.InitStructures(FileConstants.WORLD_GEN_DATA_PATH + "StructureJsons/");
            SurfaceFeatureRegistry.InitSurfaceFeatures(FileConstants.WORLD_GEN_DATA_PATH + "SurfaceFeatures");
            DepositRegistry.InitDeposits(FileConstants.WORLD_GEN_DATA_PATH + "Deposits/");
            BiomeRegistry.Init(FileConstants.WORLD_GEN_DATA_PATH + "Biomes/");
            MobRegistry.InitMobDefs(FileConstants.DATA_PATH + "MobDefs/");

            EntityManager.InitPlayer();            
            Time.Reset();
        
            lightThread = new(threadCount: 1, "lighting");
            chunkWorkerThread = new(threadCount: 4, "chunkWorker");

            world = new ChunkManager(renderDistance:12, simDistance:6, chunkWorkerThread, lightThread);          
            renderer = new Renderer(ref world, RenderingConstants.SCREEN_WIDTH, RenderingConstants.SCREEN_HEIGHT);
          
            ShaderLoader.LoadShaders();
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

            ImGuiIOPtr io = ImGui.GetIO();
            io.ConfigFlags |= ImGuiConfigFlags.ViewportsEnable;
            io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
            if (Debug) debugUI.Render();

            SkySettingsConfig.SetFogStart(world.RenderDistance * 16 - 30);
            SkySettingsConfig.SetFogEnd(world.RenderDistance * 16 - 10);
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
            debugUI.Update((float)Time.DeltaTime);
            DebugUI.Render(world);

            if (KeyboardState.IsKeyPressed(Keys.Escape))
            {
                if (CursorState == CursorState.Normal) CursorState = CursorState.Grabbed;             
                else CursorState = CursorState.Normal;
            }             
        }

        //when closing the screen or done playing, manage resources here
        protected override void OnUnload()
        {
            base.OnUnload();

            AudioProvider.Dispose();
            chunkWorkerThread.Dispose();
            lightThread.Dispose();
            debugUI.DestroyDeviceObjects();
        }

        //any logic when rezising the screen
        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            renderer.ResizeScene(e.Width, e.Height);
        }
    }
}