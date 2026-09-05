using OurCraft.Graphics;
using OurCraft.World.WorldData;

namespace OurCraft.World.WorldGeneration
{
    //helps render and create openGL buffers of chunks
    public static class ChunkUploader
    {
        //uploads mesh to openGL
        public static void GLUploadChunk(Chunk chunk)
        {
            if (chunk.buildCount != 0) chunk.DeleteGpuMesh();
            foreach (var sub in chunk.SubChunks)
            {
                UploadSubChunkMesh(sub);
            }

            chunk.buildCount++;
        }

        //combines vertex data of subchunks into one big openGL mesh
        public static void UploadSubChunkMesh(SubChunk subChunk)
        {
            //mesh upload
            subChunk.TransparentGeoGPU.UploadMesh();
            subChunk.SolidGeoGPU.UploadMesh();

            Renderer.AddSubChunk(subChunk);
            subChunk.ClearCpuMesh();        
        }
    }
}