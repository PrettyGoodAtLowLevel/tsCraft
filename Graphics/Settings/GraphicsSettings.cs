using OpenTK.Mathematics;

namespace OurCraft.Graphics.Settings
{
    //controls all lighting and graphics settings
    public class GraphicsSettings
    {
        //master toggles
        public bool UseExposure = true;     
        public bool UseBloom = true;

        public bool RenderShadows = true;
        public bool RenderClouds = true;

        //quality preset
        public GraphicsQuality Quality = GraphicsQuality.High;

        //sub-settings
        public ExposureSettings Exposure = new();
        public ColorGradingSettings ColorGrading = new();
        public SkySettings Sky = new();
        public CloudSettings Clouds = new();
    }

    //auto adjusts some graphics settings 
    public enum GraphicsQuality
    {
        Performance, Medium, High, Ultra,
    }

    //fog and sky color
    public class SkySettings
    {
        public Vector3 SkyLightColor = Vector3.Zero;

        //main gradient colors
        public Vector3 ZenithColor = new Vector3(0.10f, 0.25f, 0.75f);         //straight up
        public Vector3 MidSkyColor = new Vector3(0.30f, 0.55f, 0.95f);         //upper sky
        public Vector3 HorizonColor = new Vector3(0.85f, 0.92f, 1.00f);        //near horizon

        //horizon haze
        public Vector3 HorizonHazeColor = new Vector3(1.0f, 0.9f, 0.75f);
        public float HorizonHazeStrength = 0.6f;

        //sun
        public Vector3 SunColor = new Vector3(0,0,0);
        public float SunIntensity = 0.0f;

        //sun disc size
        public float SunAngularSize = 0.995f;

        //large halo around sun
        public float SunGlowIntensity = 0f;
        public float SunGlowFalloff = 16.0f;

        //atmospheric scattering around sun
        public Vector3 SunScatterColor = new Vector3(0, 0, 0);
        public float SunScatterIntensity = 0.0f;
        public float SunScatterFalloff = 4.0f;

        //fog rendering
        public float FogStart = 160.0f;
        public float FogEnd = 190.0f;
    }

    //HDR & exposure
    public class ExposureSettings
    {
        public float MinExposure = 0.8f;
        public float MaxExposure = 2.8f;
        public float AdaptationSpeed = 2.0f;

        public float Gamma = 2.2f;
    }

    //post color grading
    public class ColorGradingSettings
    {
        public float Saturation = 1.1f;
        public float Contrast = 1.0f;
        public float Brightness = 1.0f;

        public float ChromaticAberration = 0.015f;
        public float Vignette = 0.5f;

        public Vector3 TintColor = Vector3.Zero;
        public float TintStrength = 0.0f;
    }

    //cloud settings
    public class CloudSettings
    {
        public float Speed = 1.0f;
        public float Density = 0.5f;

        public float Height = 180f;
    }
}