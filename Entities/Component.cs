using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;
#pragma warning disable

namespace OurCraft.Entities
{
    //components serve as logic + data for entities to hold
    public abstract class Component
    {       
        public Entity GameObject { get; init; } //pointer back to the current entity owning this component
        public Transform Transform { get; init; } //pointer to the current entity transform
        public virtual ComponentUpdateType ComoponentType => ComponentUpdateType.Generic;

        //On Creation is called when a component is first initialized, (usually at the same time as register)
        public virtual void OnCreation() { }

        //On Start is called if the component exists on scene load
        public virtual void OnStart() { }

        //On Update is called once per frame
        public virtual void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms) { }

        //On FixedUpdate is called once per physics tick
        public virtual void OnFixedUpdate(ChunkManager world) { }

        //On Destroy is called once the component is removed (usually at the same time as unregister)
        public virtual void OnDestroy() { }
    }

    //determines how a component updates
    public enum ComponentUpdateType
    {
        Data,
        Generic,
        Custom,
    }
}