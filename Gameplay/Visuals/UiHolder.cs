using OpenTK.Mathematics;
using OurCraft.Graphics;
using OurCraft.Graphics.UiRendering;

namespace OurCraft.Gameplay.Visuals
{
    //wrapper class for holding UI elements, such as the inventory, hotbar, and other UI components
    public class UiHolder
    {
        UiMesh Crosshair { get; set; } = new();
        UiMesh Hotbar { get; set; } = new();

        public UiHolder() { }

        public void SetupUi()
        {
            SetUpCrosshair();
            SetUpInventoryUi();
        }

        public void FreeResources()
        {
            Renderer.FreeUiMesh(Crosshair);
            Renderer.FreeUiMesh(Hotbar);
        }

        public void SetUpCrosshair()
        {
            int crosshairTexture = UiTextureManager.GetTextureIndex("Crosshair");

            float centerX = Renderer.screenWidth * 0.5f;
            float centerY = Renderer.screenHeight * 0.5f;

            Crosshair.SetUpMesh(new Vector2(centerX + 12, centerY + 12), new Vector2(centerX - 12, centerY - 12), UiOriginType.Center, crosshairTexture);
            Renderer.AddUiMesh(Crosshair);
        }

        public void SetUpInventoryUi()
        {
            int hotbarTexture = UiTextureManager.GetTextureIndex("minecraftHotbar");

            float centerX = Renderer.screenWidth * 0.5f;
            float hotbarY = (Renderer.screenHeight * 0.5f) * 1.85f;

            Hotbar.SetUpMesh(new Vector2(centerX + 324, hotbarY + 71.55f), new Vector2(centerX - 324, hotbarY - 71.55f), UiOriginType.Center, hotbarTexture);
            Renderer.AddUiMesh(Hotbar);
        }
    }
}