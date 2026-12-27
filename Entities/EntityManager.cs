using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Gameplay;
using OurCraft.Gameplay.Combat;
using OurCraft.Gameplay.Player.Interactions;
using OurCraft.Gameplay.Player.Movement;
using OurCraft.Gameplay.Player.Visuals;
using OurCraft.Gameplay.RenderComponents;
using OurCraft.Gameplay.Visuals;
using OurCraft.Physics.PhysicsData;
using OurCraft.Physics.System;
using OurCraft.Utils;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Entities
{
    //provides helpers for managing entities & updating them efficiently
    public class EntityManager
    {
        static readonly Dictionary<Type, BaseSystem> Systems = [];
        public static readonly List<BaseSystem> SystemList = [];

        static readonly double physTick = PhysicsConstants.PHYSICS_TICK;
        static readonly double maxAccum = PhysicsConstants.MAX_ACCUM;

        public static double Accum { get; private set; } = 0.0;
        public static double Alpha { get; private set; } = 0.0;

        readonly static Dictionary<string, Entity> Entities = [];
        public static string PlayerEntityName { get; private set; } = "Player";
        public static int EntityCount => Entities.Count;

        //tries to get an entity, gives null if not found
        public static Entity? GetEntity(string name)
        {
            if (Entities.TryGetValue(name, out Entity? value)) return value;
            return null;
        }

        //adds an entity if non existent and returns if currently exists
        public static Entity AddEntity(string name)
        {
            if (!Entities.TryGetValue(name, out Entity? entity))
            {
                entity = new Entity();
                entity.Name = name;
                Entities.Add(name, entity);
            }

            return entity;
        }

        //removes entity if not player entity
        public static void RemoveEntity(string name)
        {
            if (name.Equals(PlayerEntityName))
            {
                Console.WriteLine($"Cannot remove entity '{name}' since that is the current Player Entity");
                return;
            }

            if (Entities.TryGetValue(name, out Entity? value))
            {
                for (int i = value.Components.Count - 1; i >= 0; i--)
                {
                    UnregisterComponent(value.Components[i]);
                }
                value.Components.Clear();
                Entities.Remove(name);
            }           
        }

        //sets the player entity
        public static void SetPlayerEntity(string name)
        {
            PlayerEntityName = name;
        }                 

        //creates the player entity
        public static void InitPlayer()
        {
            Entity player = AddEntity("Player");
            Entity camera = AddEntity("Camera");
            Entity viewModel = AddEntity("View Model");

            player.Transform.localPosition = new Vector3d(0.5, 400, 0.5);
            camera.Transform.parent = player.Transform;
            camera.Transform.localPosition += Vector3d.UnitY * RenderingConstants.CAM_HEIGHT_OFFSET;
            viewModel.Transform.parent = camera.Transform;

            PlayerController c = player.AddComponent<PlayerController>();
            PlayerInteractions i = player.AddComponent<PlayerInteractions>();
            HealthComponent pHealth = player.AddComponent<HealthComponent>();
            PlayerFallDamage pFallDamage = player.AddComponent<PlayerFallDamage>();
            player.AddComponent<PlayerStructurePlacer>();
            player.AddComponent<PhysicsObj>();                       
            player.AddComponent<SkyColorChanger>();
            pHealth.Initialize(maxHealth:20);
            pFallDamage.rb = player.GetComponent<PhysicsObj>();

            camera.AddComponent<CameraRender>();
            viewModel.AddComponent<ViewModelSway>();
            EntityRender playerHand = viewModel.AddComponent<EntityRender>();          
            ViewBobbing viewBobbing = viewModel.AddComponent<ViewBobbing>();
            PlayerHandAnimator handAnimator = viewModel.AddComponent<PlayerHandAnimator>();

            i.orientation = camera.Transform;
            c.OnStart();

            playerHand.LoadModel("playerSkin.json", "timeBoss");
            playerHand.model.root.localScale *= Vector3.One * 0.65f;
            viewModel.Transform.localPosition = new Vector3d(0.125, -0.6, -0.115);
            viewBobbing.OnStart();
            handAnimator.OnStart();

            SetPlayerEntity("Player");
        }

        //tries to add a new component, creates or updates existing system related to it
        public static void RegisterComponent<T>(T component) where T : Component
        {
            Type type = typeof(T);
            if (component.ComoponentType == ComponentUpdateType.Data) return;

            if (!Systems.TryGetValue(type, out BaseSystem? system))
            {
                if (component.ComoponentType == ComponentUpdateType.Generic)
                {
                    system = new BaseSystem<T>();
                    Systems.Add(type, system);
                    SystemList.Add(system);
                }
                else return;
            }
            ((BaseSystem<T>)system).Register(component);
        }

        //tires to fetch a system
        public static BaseSystem<T>? GetSystem<T>() where T : Component
        {
            Type type = typeof(T);
            if (Systems.TryGetValue(type, out BaseSystem? system))
            {
                return (BaseSystem<T>?)system;
            }
            return null;
        }

        //unregisters a component from corresponding system
        public static void UnregisterComponent(Component component)
        {
            Type type = component.GetType();

            if (Systems.TryGetValue(type, out BaseSystem? system))
            {
                system.Unregister(component);
            }
        }

        //updates all systems
        public static void Update(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            for (int i = SystemList.Count - 1; i >= 0; i--)
            {
                SystemList[i].Update(world, kb, ms);
            }
        }

        //update physics every fixed timestep using accumlation
        public static void FixedUpdate(ChunkManager world)
        {
            Accum += Time.DeltaTime;
            if (Accum > maxAccum) Accum = maxAccum;

            while (Accum >= physTick)
            {
                for (int i = SystemList.Count - 1; i >= 0; i--)
                {
                    SystemList[i].FixedUpdate(world);
                }

                BaseSystem<PhysicsObj>? physics = GetSystem<PhysicsObj>();
                if (physics != null) PhysicsSystem.StepPhysics(world, physics.Components);
                Accum -= physTick;
            }
            Alpha = Accum / physTick;
        }
    }  
}