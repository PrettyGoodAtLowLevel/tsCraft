namespace OurCraft.Graphics.Settings
{
    //contains methods to change exposure settings at runtime
    public static class ExposureConfig
    {
        //sets the minimum exposure value for the renderer
        public static void SetMinExposure(float value)
        {
            Renderer.Settings.Exposure.MinExposure = value;
        }

        //sets the maximum exposure value for the renderer
        public static void SetMaxExposure(float value)
        {
            Renderer.Settings.Exposure.MaxExposure = value;
        }

        //sets how fast the exposure adapts to changes in brightness
        public static void SetExposureAdaptationSpeed(float value)
        {
            Renderer.Settings.Exposure.AdaptationSpeed = value;
        }

        //changes the gamma value for the renderer and updates the post-processing shader
        public static void SetGamma(float value)
        {
            Renderer.Settings.Exposure.Gamma = value;
            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("gamma", value);
        }
    }
}