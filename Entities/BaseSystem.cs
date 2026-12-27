using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Entities
{
    //base class for all systems
    public abstract class BaseSystem
    {
        public abstract void Start();

        public abstract void Update(ChunkManager world, KeyboardState kb, MouseState ms);
        public abstract void FixedUpdate(ChunkManager world);

        public abstract void Unregister(Component component);
        public abstract void Clear();
    }

    //allows to efficiently update components without needing to jump around in memory much
    public class BaseSystem<T> : BaseSystem where T : Component
    {
        //all components layed out in one contigous block of memory
        public List<T> Components { get; private set; } = [];

        //adds component
        public void Register(T component)
        {
            component.OnCreation();
            Components.Add(component);
        }

        //removes component internally
        private void Unreg(T component)
        {
            component.OnDestroy();
            Components.Remove(component);
        }

        //unregisters a component
        public override void Unregister(Component component)
        {
            Unreg((T)component);
        }

        //initialize all components
        public override void Start()
        {
            foreach (T component in Components)
            {
                component.OnStart();
            }
        }

        //update all components
        public override void Update(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            for (int i = Components.Count - 1; i >= 0; i--)
            {
                Components[i].OnUpdate(world, kb, ms);
            }
        }

        //update all components each physics frame
        public override void FixedUpdate(ChunkManager world)
        {
            for (int i = Components.Count - 1; i >= 0; i--)
            {
                Components[i].OnFixedUpdate(world);
            }
        }

        //remove all components
        public override void Clear()
        {
            foreach (var component in Components)
                component.OnDestroy();

            Components.Clear();
        }
    }
}