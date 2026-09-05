using OpenTK.Mathematics;

namespace OurCraft.Graphics.EntityRendering
{
    //simple mesh of a body part of an entity
    public class EntityMesh
    {
        public List<EntityVertex> vertices = [];

        //creates vertices and indices based on face uvs, then upload mesh part to OGL
        public void SetUpMesh(Vector3 to, Vector3 from, Vector2[,] faceUvs, int textureID)
        {
            vertices = SetUpVertices(to, from, faceUvs, textureID);
        }

        //clears the entity mesh
        public void ClearCpuMesh()
        {
            vertices.Clear();
            if (vertices.Count == 0) vertices.Capacity = 0;
        }

        //checks if has any vertices
        public bool HasVertexData()
        {
            return vertices.Count > 0;
        }

        //builds cube vertices from min to max, then include a list of face uvs
        public static List<EntityVertex> SetUpVertices(Vector3 to, Vector3 from, Vector2[,] faceUVs, int textureID)
        {
            List<EntityVertex> vertices =
            [
                //bottom
                new EntityVertex(new Vector3(from.X, from.Y, from.Z), faceUVs[0,0], textureID),
                new EntityVertex(new Vector3(to.X,   from.Y, from.Z), faceUVs[0,1], textureID),
                new EntityVertex(new Vector3(to.X,   from.Y, to.Z),   faceUVs[0,2], textureID),
                new EntityVertex(new Vector3(from.X, from.Y, to.Z),   faceUVs[0,3], textureID),

                //top
                new EntityVertex(new Vector3(from.X, to.Y, to.Z),     faceUVs[1,0], textureID),
                new EntityVertex(new Vector3(to.X,   to.Y, to.Z),     faceUVs[1,1], textureID),
                new EntityVertex(new Vector3(to.X,   to.Y, from.Z),   faceUVs[1,2], textureID),
                new EntityVertex(new Vector3(from.X, to.Y, from.Z),   faceUVs[1,3], textureID),

                //front
                new EntityVertex(new Vector3(from.X, from.Y, to.Z),   faceUVs[2,0], textureID),
                new EntityVertex(new Vector3(to.X,   from.Y, to.Z),   faceUVs[2,1], textureID),
                new EntityVertex(new Vector3(to.X,   to.Y, to.Z),     faceUVs[2,2], textureID),
                new EntityVertex(new Vector3(from.X, to.Y, to.Z),     faceUVs[2,3], textureID),

                //back
                new EntityVertex(new Vector3(to.X,   from.Y, from.Z), faceUVs[3,0], textureID),
                new EntityVertex(new Vector3(from.X, from.Y, from.Z), faceUVs[3,1], textureID),
                new EntityVertex(new Vector3(from.X, to.Y, from.Z),   faceUVs[3,2], textureID),
                new EntityVertex(new Vector3(to.X,   to.Y, from.Z),   faceUVs[3,3], textureID),

                //right
                new EntityVertex(new Vector3(to.X, from.Y, to.Z),     faceUVs[4,0], textureID),
                new EntityVertex(new Vector3(to.X, from.Y, from.Z),   faceUVs[4,1], textureID),
                new EntityVertex(new Vector3(to.X, to.Y, from.Z),     faceUVs[4,2], textureID),
                new EntityVertex(new Vector3(to.X, to.Y, to.Z),       faceUVs[4,3], textureID),

                //left
                new EntityVertex(new Vector3(from.X, from.Y, from.Z), faceUVs[5,0], textureID),
                new EntityVertex(new Vector3(from.X, from.Y, to.Z),   faceUVs[5,1], textureID),
                new EntityVertex(new Vector3(from.X, to.Y, to.Z),     faceUVs[5,2], textureID),
                new EntityVertex(new Vector3(from.X, to.Y, from.Z),   faceUVs[5,3], textureID),
            ];

            return vertices;
        }
    }
}