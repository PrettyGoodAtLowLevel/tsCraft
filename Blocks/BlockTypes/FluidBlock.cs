using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.BlockStates;
using OurCraft.Blocks.Meshing;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Blocks.BlockTypes
{
    //represents a fluid, flowing water block
    public class FluidBlock : DefaultBlock
    {
        //shared properties
        public static readonly EnumProperty<FluidLevel> waterLevel;
        public static readonly BoolProperty falling;
        public static readonly BoolProperty flowing;

        //water info
        public int flowDistance = 8;
        public int flowDelay = 5;
        public int retractionDelay = 2;
        public int flowSearchDistance = 4;

        //contructs the properties
        static FluidBlock()
        {
            var layout = new PropertyLayoutBuilder();
            waterLevel = layout.AddEnum<FluidLevel>();
            falling = layout.AddBool();
            flowing = layout.AddBool();
        }

        //adds the properties
        public FluidBlock(string name, BlockShape shape) : base(name, shape)
        {
            Properties.Add(waterLevel); PropertyLookup.Add(waterLevel, 0);
            Properties.Add(falling); PropertyLookup.Add(falling, 0);
            Properties.Add(flowing); PropertyLookup.Add(flowing, 0);
        }

        //debug
        public override void DebugState(BlockState state)
        {
            ushort meta = state.MetaData;

            Console.WriteLine("Fluid Level: " + FluidState.GetSimulationLevel(FluidState.ReadFluidState(state)));
            Console.WriteLine("Is Source: " + !flowing.Decode(meta));
            Console.WriteLine("Falling: " + falling.Decode(meta));
        }

        //bucket/manual placement always creates a REAL source
        public override void PlaceBlockState(Vector3 globalPos, Vector3 hitNormal, BlockState thisBlock, ChunkManager world)
        {
            Vector3i position = (Vector3i)globalPos + (Vector3i)hitNormal;
            FluidState source = new FluidState(FluidLevel.Full, falling:false, isFlowing:false);
            SetFluid(position, source, world, true);
        }

        //neighbor changed, by player
        public override void OnNeighborChanged(Vector3i pos, ChunkManager world, BlockState state)
        {
            WorldBlockData.ScheduleBlockTick(pos, flowDelay, world);
        }

        //scheduled fluid tick
        public override void ScheduledTick(Vector3i pos, ChunkManager world, BlockState state)
        {
            BlockState currentState = WorldBlockData.GetBlockState(pos, world);
            if (!currentState.SameBlock(DefaultState)) return;
            TickFluid(pos, currentState, world);
        }

        //will need changing eventually
        public override CollisionShape GetCollisionShape(BlockState state)
        {
            return CollisionShapeData.FullBlock;
        }

        //main fluid tick
        private void TickFluid(Vector3i position, BlockState state, ChunkManager world)
        {
            FluidState current = FluidState.ReadFluidState(state);

            //real sources never retract
            if (!current.flowing) { TickSource(position, world); return; }

            //recompute the strongest state this fluid can currently justify
            FluidRecomputeResult recomputed = RecomputeFluid(position, world);

            //nothing supports this fluid anymore
            if (!recomputed.HasFluid)
            { RemoveFluid(position, world);  return; }

            //two real source neighbors make a new permanent source
            if (!recomputed.Falling && CanFormSource(position, world))
            { PlaceSource(position, world); return; }

            //build the new simulation state
            FluidState desired = BuildFluidState(recomputed.Level,  recomputed.Falling, isFlowing:true);

            //only one state transition per tick
            if (!current.Equals(desired))
            { SetFluid(position, desired, world); return; }

            //state is already correct, so now continue propagation
            ContinueFlow(position, recomputed.Level, world);
        }

        //source logic
        private void TickSource(Vector3i position, ChunkManager world)
        {
            const int sourceLevel = 8;

            //vertical flow
            Vector3i below = position - Vector3i.UnitY;
            if (CanFluidEnter(below, world)) PlaceFalling(below, world);

            //if there is a nearer downward opening, use path mode
            FluidPathResult path = FindBestPath(position, world);
            if (path.Found)
            {
                int nextLevel = sourceLevel - 1;
                if (path.North) FlowHorizontal(position, Vector3i.UnitZ, nextLevel, world);
                if (path.South) FlowHorizontal(position, -Vector3i.UnitZ, nextLevel, world);
                if (path.East) FlowHorizontal(position, Vector3i.UnitX, nextLevel, world);
                if (path.West) FlowHorizontal(position, -Vector3i.UnitX, nextLevel, world);
                return;
            }

            //ordinary horizontal source spread
            int level = sourceLevel - 1;

            SpreadOneStep(position, Vector3i.UnitZ, level, world);
            SpreadOneStep(position, -Vector3i.UnitZ, level, world);
            SpreadOneStep(position, Vector3i.UnitX, level, world);
            SpreadOneStep(position, -Vector3i.UnitX, level, world);
        }

        //non source flow
        private void ContinueFlow(Vector3i position, int currentLevel, ChunkManager world)
        {
            //open space below -> fall
            Vector3i below = position - Vector3i.UnitY;
            if (CanFluidEnter(below, world)) { PlaceFalling(below, world); return; }

            //water directly underneath means this fluid is resting on another
            //fluid body It is allowed one ordinary horizontal spread, but it
            //must not use path mode to propagate indefinitely across the surface
            if (IsWater(below, world))
            {
                if (currentLevel <= 1)  return;
                int level = currentLevel - 1;
                SpreadOneStep(position, Vector3i.UnitZ, level, world);
                SpreadOneStep(position, -Vector3i.UnitZ, level, world);
                SpreadOneStep(position, Vector3i.UnitX, level, world);
                SpreadOneStep(position, -Vector3i.UnitX, level, world);
                return;
            }

            //level 1 cannot propagate horizontally
            if (currentLevel <= 1) return;

            //normal solid-supported fluid can use downward pathfinding
            FluidPathResult path = FindBestPath(position, world);
            if (path.Found)
            {
                int nextLevel = currentLevel - 1;
                if (path.North) FlowHorizontal(position, Vector3i.UnitZ, nextLevel, world);
                if (path.South) FlowHorizontal(position, -Vector3i.UnitZ, nextLevel, world);
                if (path.East)  FlowHorizontal(position, Vector3i.UnitX, nextLevel, world);
                if (path.West)  FlowHorizontal(position, -Vector3i.UnitX, nextLevel, world);
                return;
            }

            int normalLevel = currentLevel - 1;

            SpreadOneStep(position, Vector3i.UnitZ, normalLevel, world);
            SpreadOneStep(position, -Vector3i.UnitZ, normalLevel, world);
            SpreadOneStep(position, Vector3i.UnitX, normalLevel, world);
            SpreadOneStep(position, -Vector3i.UnitX, normalLevel, world);
        }

        //recalculates the fluid data
        private FluidRecomputeResult RecomputeFluid(Vector3i position, ChunkManager world)
        {
            //fluid directly above means this block is vertically fed
            Vector3i above = position + Vector3i.UnitY;
            if (IsWater(above, world))   
                return new FluidRecomputeResult { HasFluid = true, Level = 8, Falling = true };
            
            int strongest = 0;
            strongest = Math.Max(strongest, GetHorizontalSupportLevel(position + Vector3i.UnitZ, world));
            strongest = Math.Max(strongest, GetHorizontalSupportLevel(position - Vector3i.UnitZ, world));
            strongest = Math.Max(strongest, GetHorizontalSupportLevel(position + Vector3i.UnitX, world));
            strongest = Math.Max(strongest, GetHorizontalSupportLevel(position - Vector3i.UnitX, world));

            //no horizontal support remains.
            if (strongest <= 1) return new FluidRecomputeResult { HasFluid = false };         
            return new FluidRecomputeResult
            { HasFluid = true, Level = strongest - 1, Falling = false };
        }

        //gets the horizontal fluid support
        private int GetHorizontalSupportLevel(Vector3i position, ChunkManager world)
        {
            BlockState state = WorldBlockData.GetBlockState(position, world);
            if (!IsWater(state)) return 0;

            FluidState fluid = FluidState.ReadFluidState(state);
            return FluidState.GetSimulationLevel(fluid);
        }

        //source combination
        private bool CanFormSource(Vector3i position, ChunkManager world)
        {
            int sources = 0;
            if (IsSourceAt(position + Vector3i.UnitZ, world)) sources++;
            if (IsSourceAt(position - Vector3i.UnitZ, world)) sources++;
            if (IsSourceAt(position + Vector3i.UnitX, world)) sources++;
            if (IsSourceAt(position - Vector3i.UnitX, world)) sources++;
            return sources >= 2;
        }

        //checks if a block is a source or not
        private bool IsSourceAt(Vector3i position, ChunkManager world)
        {
            BlockState state = WorldBlockData.GetBlockState(position, world);
            if (!IsWater(state)) return false;
            return !flowing.Decode(state.MetaData);
        }

        //ordinary horizontal spread
        private void SpreadOneStep(Vector3i sourcePosition, Vector3i direction, int level, ChunkManager world)
        {
            if (level <= 0) return;

            Vector3i targetPosition = sourcePosition + direction;
            BlockState targetState = WorldBlockData.GetBlockState(targetPosition, world);

            if (!CanFluidEnter(targetPosition, world) && !IsWater(targetState)) return;
            if (IsWater(targetState))
            {
                FluidState existing = FluidState.ReadFluidState(targetState);
                if (!existing.flowing) return;
                if (FluidState.GetSimulationLevel(existing) >= level) return;
            }

            //open space below -> actual falling fluid.
            Vector3i below = targetPosition - Vector3i.UnitY;       
            if (CanFluidEnter(below, world))
            {
                PlaceFalling(targetPosition, world);
                return;
            }

            //water below is valid horizontal support the resulting block is ordinary non-falling fluid.
            FluidState newFluid = BuildFluidState(level, false, isFlowing:true);

            SetFluid(targetPosition, newFluid, world);
        }

        //looks for the shortest path(s)
        private FluidPathResult FindBestPath(Vector3i position, ChunkManager world)
        {
            int bestDistance = int.MaxValue;
            FluidPathResult result = new FluidPathResult();

            //north
            int north = FindDownwardPath(position, Vector3i.UnitZ, world);
            if (north >= 0 && north < bestDistance)
            {
                bestDistance = north;
                result = new FluidPathResult(true, true, false, false, false);
            }
            else if (north >= 0 && north == bestDistance) result.North = true;
            
            //south
            int south = FindDownwardPath(position, -Vector3i.UnitZ, world);
            if (south >= 0 && south < bestDistance)
            {
                bestDistance = south;
                result = new FluidPathResult(true, false, true, false, false);
            }
            else if (south >= 0 && south == bestDistance) result.South = true;
            
            //east
            int east = FindDownwardPath(position, Vector3i.UnitX, world);
            if (east >= 0 && east < bestDistance)
            {
                bestDistance = east;
                result = new FluidPathResult(true, false, false, true, false);
            }
            else if (east >= 0 && east == bestDistance) result.East = true;
            
            //west
            int west = FindDownwardPath(position, -Vector3i.UnitX, world);
            if (west >= 0 && west < bestDistance)
            {
                bestDistance = west;
                result = new FluidPathResult(true, false, false, false, true);
            }
            else if (west >= 0 && west == bestDistance) result.West = true;
           
            return result;
        }

        //finds a downwards path, -1 if not found in distance
        private int FindDownwardPath(Vector3i start, Vector3i direction, ChunkManager world)
        {
            Vector3i current = start + direction;

            for (int distance = 1; distance <= flowSearchDistance; distance++)
            {
                BlockState currentState = WorldBlockData.GetBlockState(current, world);

                //solid non-fluid blocks stop the path
                if (currentState.IsPhysicsSolid && !IsWater(currentState)) return -1;
                Vector3i below = current - Vector3i.UnitY;

                //we found a position that can actually receive new fluid
                if (CanFluidEnter(below, world)) return distance;
                current += direction;
            }

            return -1;
        }

        //flows in a set path without spreading
        private void FlowHorizontal(Vector3i source, Vector3i direction, int level, ChunkManager world)
        {
            if (level <= 0) return;

            Vector3i target = source + direction;
            BlockState targetState = WorldBlockData.GetBlockState(target, world);

            if (!CanFluidEnter(target, world) && !IsWater(targetState)) return;
            if (IsWater(targetState))
            {
                FluidState existing = FluidState.ReadFluidState(targetState);
                if (!existing.flowing) return;
                if (FluidState.GetSimulationLevel(existing) >= level) return;
            }

            Vector3i below = target - Vector3i.UnitY;

            if (CanFluidEnter(below, world))
            {
                PlaceFalling(target, world);
                return;
            }

            FluidState newFluid = BuildFluidState(level, false, isFlowing:true);
            SetFluid(target, newFluid, world);
        }

        //places a falling fluid
        private void PlaceFalling(Vector3i position, ChunkManager world)
        {
            BlockState state = WorldBlockData.GetBlockState(position, world);
            //don't replace a source
            if (IsWater(state) && !flowing.Decode(state.MetaData)) return;

            //if water is already here, let that fluid manage itself
            if (IsWater(state)) return;
            if (!CanFluidEnter(position, world)) return;

            FluidState fluid = new FluidState(FluidLevel.Full, true, isFlowing:true);
            SetFluid(position, fluid, world);
        }

        //source placement
        private void PlaceSource(Vector3i position, ChunkManager world)
        {
            FluidState source = new FluidState(FluidLevel.Full, false, isFlowing:false);
            SetFluid(position, source, world, replace:true);
        }

        //state building
        private static FluidState BuildFluidState(int level, bool isFalling, bool isFlowing)
        {
            level = Math.Clamp(level, 1, 8);
            if (isFalling) return new FluidState(FluidState.FromSimulationLevel(level), true, isFlowing);           
            return new FluidState(FluidState.FromSimulationLevel(level), false, isFlowing);
        }

        //set/remove
        private void SetFluid(Vector3i position, FluidState fluid, ChunkManager world, bool replace = false)
        {
            BlockState current = WorldBlockData.GetBlockState(position, world);
            FluidLevel level = FluidState.FromSimulationLevel(FluidState.GetSimulationLevel(fluid));

            BlockState newState = DefaultState.With(waterLevel, level).With(falling, fluid.Falling).With(flowing, fluid.flowing);
            if (current == newState && !replace) return;

            WorldBlockData.SetBlock(position, newState, world);
            WorldBlockData.ScheduleBlockTick(position, flowDelay, world);

            NotifyFluidNeighbors(position, world);
        }

        //all directions a fluid can spread
        private static readonly Vector3i[] FluidNeighbors = [ Vector3i.UnitX, -Vector3i.UnitX, -Vector3i.UnitY, Vector3i.UnitZ, -Vector3i.UnitZ ];

        //updates all fluid neighbors
        private void NotifyFluidNeighbors(Vector3i position, ChunkManager world, int delay = 5)
        {
            foreach (Vector3i offset in FluidNeighbors)
            {
                Vector3i neighbor = position + offset;
                BlockState state = WorldBlockData.GetBlockState(neighbor, world);
                if (!IsWater(state)) continue;
                WorldBlockData.ScheduleBlockTick(neighbor, delay, world);
            }
        }

        //removes a fluid and updates neighbors
        private void RemoveFluid(Vector3i position, ChunkManager world)
        {
            WorldBlockData.SetBlock(position, AIR, world);
            NotifyFluidNeighbors(position, world, retractionDelay);
        }

        //checks if a blockstate is water
        private bool IsWater(BlockState state) => state.SameBlock(DefaultState); 
        
        //checks if a blockstate at a certain position is water
        private bool IsWater(Vector3i position, ChunkManager world) => IsWater(WorldBlockData.GetBlockState(position, world));

        //fluid can enter a block only if it is not solid
        private bool CanFluidEnter(Vector3i position, ChunkManager world)
        {
            BlockState state = WorldBlockData.GetBlockState(position, world);
            return !state.IsPhysicsSolid || IsWater(state);
        }
    }
}