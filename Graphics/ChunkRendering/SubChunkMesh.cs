namespace OurCraft.Graphics.ChunkRendering
{ 
    //holds combined chunk mesh data in one draw call for optmization
    public class SubChunkMesh
    {
        //mesh stats
        public readonly List<BlockVertex> vertices = [];
        public int vertexCount = 0;

        //initialize everything
        public SubChunkMesh() {  }

        //adds a vertex to the mesh data
        public void AddChunkMeshData(BlockVertex v)
        {
            vertices.Add(v);
        }

        //clear gl objects
        public void Delete()
        {
            ClearCpuData(); 
            vertexCount = 0;
        }

        //clears cpu mesh data
        public void ClearCpuData()
        {
            vertices.Clear();
            if (vertices.Count == 0) vertices.Capacity = 0;
        }

        //clears cpu data without trimming capacity, used when we want to keep the capacity for future use
        public void ClearCpuNoTrim() => vertices.Clear();
        
        //keeps track of vertex count for uploading to gpu
        public void UploadMesh() => vertexCount = vertices.Count; 

        //get if has mesh
        public bool HasVertexData() => vertexCount > 0;
    }
}