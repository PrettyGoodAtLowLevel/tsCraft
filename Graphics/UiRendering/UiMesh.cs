using OpenTK.Mathematics;
using OurCraft.Graphics.GpuObjects;

namespace OurCraft.Graphics.UiRendering
{
    //determines where the center transform of a ui quad is
    public enum UiOriginType
    {
        Center,
        TopCenter, BottomCenter,
        LeftCenter, RightCenter,

        TopRight, BottomRight,
        TopLeft, BottomLeft,
    }

    //holds cpu side mesh data for ui
    public class UiMesh
    {
        public Vector2 position;
        public List<UiVertex> vertices = [];
        public GPUMeshHandle handle;

        //creates vertices on cpu side before gpu upload
        public void SetUpMesh(Vector2 to, Vector2 from, UiOriginType originPosition, int textureID)
        {
            vertices.Clear();

            float left = MathF.Min(from.X, to.X);
            float right = MathF.Max(from.X, to.X);
            float top = MathF.Min(from.Y, to.Y);
            float bottom = MathF.Max(from.Y, to.Y);

            float width = right - left;
            float height = bottom - top;

            //determine where origin is
            position = originPosition switch
            {
                UiOriginType.Center => new Vector2(left + width / 2f, top + height / 2f),

                UiOriginType.TopCenter => new Vector2(left + width / 2f, top),
                UiOriginType.BottomCenter => new Vector2(left + width / 2f, bottom),

                UiOriginType.LeftCenter => new Vector2(left, top + height / 2f),
                UiOriginType.RightCenter => new Vector2(right, top + height / 2f),

                UiOriginType.TopLeft => new Vector2(left, top),
                UiOriginType.TopRight => new Vector2(right, top),
                UiOriginType.BottomLeft => new Vector2(left, bottom),
                UiOriginType.BottomRight => new Vector2(right, bottom),

                _ => Vector2.Zero
            };

            vertices.Add(new UiVertex(new Vector2(left, bottom), new Vector2(0f, 1f), textureID));
            vertices.Add(new UiVertex(new Vector2(right, bottom), new Vector2(1f, 1f), textureID));

            vertices.Add(new UiVertex(new Vector2(right, top), new Vector2(1f, 0f), textureID));
            vertices.Add(new UiVertex(new Vector2(left, top), new Vector2(0f, 0f), textureID));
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
    }
}