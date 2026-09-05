using OpenTK.Mathematics;

namespace OurCraft.Graphics.Settings
{
    //configures the color grading settings for the renderer
    public static class ColorGradingConfig
    {
        //sets the saturation for the color grading
        public static void SetSaturation(float value)
        {
            Renderer.Settings.ColorGrading.Saturation = value;

            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("saturation", value);
        }

        //sets the brightness for the color grading
        public static void SetBrightness(float value)
        {
            Renderer.Settings.ColorGrading.Brightness = value;

            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("brightness", value);
        }

        //sets the chromatic aberration strength for the color grading
        public static void SetChromaticAberration(float value)
        {
            Renderer.Settings.ColorGrading.ChromaticAberration = value;

            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("caStrength", value);
        }

        //sets the vignette strength for the color grading
        public static void SetVignette(float value)
        {
            Renderer.Settings.ColorGrading.Vignette = value;

            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("vignetteStrength", value);
        }

        //sets the tint color for the color grading
        public static void SetTintColor(Vector3 color)
        {
            Renderer.Settings.ColorGrading.TintColor = color;

            Renderer.postShader.Activate();
            Renderer.postShader.SetVector3("tintColor", color);
        }

        //sets the tint strength for the color grading
        public static void SetTintStrength(float value)
        {
            Renderer.Settings.ColorGrading.TintStrength = value;

            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("tintIntensity", value);
        }
    }
}