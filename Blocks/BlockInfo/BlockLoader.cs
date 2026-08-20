using OpenTK.Mathematics;
using OurCraft.Blocks.BlockTypes;
using OurCraft.Blocks.BlockStates;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.Meshing;
using OurCraft.Blocks.Meshing.ModelShapes;
using OurCraft.Utility;
using System.Text.Json;

namespace OurCraft.Blocks.BlockInfo
{
    //provides helpers for loading in blocks
    public static class BlockLoader
    {
        //file handling helpers
        private static readonly string blockFilePath = FileConstants.BLOCK_DATA_PATH;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        //generic load method
        private static T Load<T>(string fileName)
        {
            string path = blockFilePath + fileName;
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? throw new Exception("Invalid block file: " + path);
        }

        //bakes block model for you
        private static CachedBlockModel BakeModel(string path) => CachedBlockModel.BakeBlockModel(BlockModel.Load(path));   

        //generic block register
        private static T Register<T>(T block, BlockJson data) where T : Block
        {
            ushort id = (ushort)BlockRegistry.BlockCount;
            block.SetID(id);
            block.StateContainer = BlockStateExtensions.GenerateStates(block);

            block.detectsCollision = data.DetectsCollision;
            block.physicsSolid = data.PhysicsSolid;
            block.isFluid = data.IsFluid;
            block.climbable = data.Climbable;

            block.friction = data.Friction;
            block.bounce = data.Bounce;
            block.wallFriction = data.WallFriction;

            block.isLightSource = data.IsLightSource;
            block.blocksLight = data.IsLightOpaque;

            block.blockLightLevel = new Vector3i(data.LightR, data.LightG, data.LightB);
            block.skyLightAttenuation = data.IsLightOpaque ? LightConstants.MAX_ATTENUATION : data.SkyLightAttenuation;

            BlockRegistry.AddBlockList(block);
            BlockRegistry.AddBlockRegistry(block.GetBlockName(), id);

            return block;
        }

        //air block needs special registry
        public static AirBlock RegisterAirBlock(string name)
        {
            EmptyBlockShape emptyBlockShape = new EmptyBlockShape()
            { IsFullOpaqueBlock = false, IsTranslucent = false};
            ushort id = (ushort)BlockRegistry.BlockCount;
            AirBlock block = new AirBlock(name, emptyBlockShape);
            
            block.SetID(id);
            block.StateContainer = BlockStateExtensions.GenerateStates(block);
            BlockRegistry.AddBlockList(block);
            BlockRegistry.AddBlockRegistry(block.GetBlockName(), id);

            return block;
        }

        //x shaped blocks need special registry
        public static CrossQuadBlock RegisterCrossBlock(string fileName)
        {
            string path = blockFilePath + fileName;
            string json = File.ReadAllText(path);
            var result = JsonSerializer.Deserialize<CrossBlockJson>(json, JsonOptions); 

            //no invalid block
            if (result == null) throw new Exception("Block does not exist in file directory: " + path);

            CrossQuadBlockShape model = new CrossQuadBlockShape() 
            { IsFullOpaqueBlock = false, IsTranslucent = false,
            Tex = BlockTextureManager.GetTextureIndex(result.TextureName) };

            ushort id = (ushort)BlockRegistry.BlockCount; 
            CrossQuadBlock block = new CrossQuadBlock(result.Name, model);

            block.SetID(id); 
            block.StateContainer = BlockStateExtensions.GenerateStates(block);
            BlockRegistry.AddBlockList(block); 
            BlockRegistry.AddBlockRegistry(block.GetBlockName(), id);

            return block; 
        }

        //adds a default cube block to game
        public static DefaultBlock RegisterDefaultBlock(string fileName)
        {
            DefaultBlockJson data = Load<DefaultBlockJson>(fileName);
            FullBlockModelShape shape = new()
            {
                IsTranslucent = data.IsTranslucent,
                IsFullOpaqueBlock = !data.IsTranslucent && data.IsOpaque,
                cachedModel = BakeModel(data.ModelPath)
            };
            return Register(new DefaultBlock(data.Name, shape), data);
        }

        //adds a fluid block into the game
        public static FluidBlock RegisterFluidBlock(string fileName)
        {
            DefaultBlockJson data = Load<DefaultBlockJson>(fileName);
            FullBlockModelShape shape = new()
            {
                IsTranslucent = data.IsTranslucent,
                IsFullOpaqueBlock = !data.IsTranslucent && data.IsOpaque,
                cachedModel = BakeModel(data.ModelPath)
            };
            return Register(new FluidBlock(data.Name, shape), data);
        }

        //adds a special chest block into the game
        public static ChestBlock RegisterChestBlock(string fileName)
        {
            DefaultBlockJson data = Load<DefaultBlockJson>(fileName);
            FullBlockModelShape shape = new()
            {
                IsTranslucent = data.IsTranslucent,
                IsFullOpaqueBlock = !data.IsTranslucent && data.IsOpaque,
                cachedModel = BakeModel(data.ModelPath)
            };
            return Register(new ChestBlock(data.Name, shape), data);
        }

        //adds a log block into the game
        public static BlockLog RegisterLogBlock(string fileName)
        {
            LogBlockJson data = Load<LogBlockJson>(fileName);
            BlockLogModelShape shape = new()
            {
                IsTranslucent = false,
                IsFullOpaqueBlock = true,
                cachedModelX = BakeModel(data.ModelX),
                cachedModelY = BakeModel(data.ModelY),
                cachedModelZ = BakeModel(data.ModelZ)
            };
            return Register(new BlockLog(data.Name, shape), data);
        }

        //adds a slab block into the game
        public static SlabBlock RegisterSlabBlock(string fileName)
        {
            SlabBlockJson data = Load<SlabBlockJson>(fileName);
            SlabBlockModelShape shape = new()
            {
                IsTranslucent = false,
                IsFullOpaqueBlock = false,
                cachedModelBottom = BakeModel(data.ModelBottom),
                cachedModelTop = BakeModel(data.ModelTop),
                cachedModelDouble = BakeModel(data.ModelDouble)
            };
            SlabBlock block = new SlabBlock(data.Name, shape);
            block.friction = data.Friction;
            block.bounce = data.Bounce;
            block.wallFriction = data.WallFriction;

            return Register(block, data);
        }
    }
}