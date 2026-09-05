using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.UiRendering
{
    //represents screen space vertices for ui quad rendering
    public struct UiVertex
    {
        public Vector2 screenPosition = Vector2.Zero;
        public Vector2 texCoords = Vector2.Zero;
        public int texID = 0;

        public UiVertex(Vector2 screenPosition, Vector2 texCoords, int texID)
        {
            this.screenPosition = screenPosition;
            this.texCoords = texCoords;
            this.texID = texID;
        }

        //gets the size of the struct in bytes, used for buffer allocation
        public static int GetSize()
        {
            return Marshal.SizeOf<UiVertex>();
        }
    }
}