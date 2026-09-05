using OpenTK.Mathematics;

namespace OurCraft.Graphics.Settings
{
    //contains methods to set sky settings in the renderer
    public static class SkySettingsConfig
    {
        //changes the global sky light color in the renderer settings
        public static void SetSkyLightColor(Vector3 color)
        {
            Renderer.Settings.Sky.SkyLightColor = color;

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("skyColor", color);

            Renderer.transparentBlockShader.Activate();
            Renderer.transparentBlockShader.SetVector3("skyColor", color);
        }

        //changes the global fog start distance in the renderer settings
        public static void SetFogStart(float start)
        {
            Renderer.Settings.Sky.FogStart = start;

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("fogStart", start);

            Renderer.transparentBlockShader.Activate();
            Renderer.transparentBlockShader.SetFloat("fogStart", start);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("fogStart", start);
        }

        //changes the global fog end distance in the renderer settings
        public static void SetFogEnd(float end)
        {
            Renderer.Settings.Sky.FogEnd = end;

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("fogEnd", end);

            Renderer.transparentBlockShader.Activate();
            Renderer.transparentBlockShader.SetFloat("fogEnd", end);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("fogEnd", end);
        }

        //sets the zenith color of the sky shader in the renderer settings
        public static void SetZenithColor(Vector3 color)
        {
            Renderer.Settings.Sky.ZenithColor = color;
            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("zenithColor", color);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("zenithColor", color);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetVector3("zenithColor", color);
        }

        //sets the mid sky color of the sky shader in the renderer settings
        public static void SetMidSkyColor(Vector3 color)
        {
            Renderer.Settings.Sky.MidSkyColor = color;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("midSkyColor", color);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("midSkyColor", color);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetVector3("midSkyColor", color);
        }

        //sets the horizon color of the sky shader in the renderer settings
        public static void SetHorizonColor(Vector3 color)
        {
            Renderer.Settings.Sky.HorizonColor = color;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("horizonColor", color);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("horizonColor", color);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetVector3("horizonColor", color);
        }

        //sets the horizon haze color of the sky shader in the renderer settings
        public static void SetHorizonHazeColor(Vector3 color)
        {
            Renderer.Settings.Sky.HorizonHazeColor = color;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("horizonHazeColor", color);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("horizonHazeColor", color);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetVector3("horizonHazeColor", color);
        }

        //sets the horizon haze strength of the sky shader in the renderer settings
        public static void SetHorizonHazeStrength(float strength)
        {
            Renderer.Settings.Sky.HorizonHazeStrength = strength;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("horizonHazeStrength", strength);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("horizonHazeStrength", strength);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("horizonHazeStrength", strength);
        }

        //sets the sun color of the sky shader in the renderer settings
        public static void SetSunColor(Vector3 color)
        {
            Renderer.Settings.Sky.SunColor = color;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("sunColor", color);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("sunColor", color);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetVector3("sunColor", color);
        }

        //sets the sun intensity of the sky shader in the renderer settings
        public static void SetSunIntensity(float intensity)
        {
            Renderer.Settings.Sky.SunIntensity = intensity;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("sunIntensity", intensity);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("sunIntensity", intensity);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("sunIntensity", intensity);
        }

        //sets the sun angular size of the sky shader in the renderer settings
        public static void SetSunAngularSize(float size)
        {
            Renderer.Settings.Sky.SunAngularSize = size;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("sunAngularSize", size);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("sunAngularSize", size);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("sunAngularSize", size);
        }

        //sets the sun glow intensity of the sky shader in the renderer settings
        public static void SetSunGlowIntensity(float intensity)
        {
            Renderer.Settings.Sky.SunGlowIntensity = intensity;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("sunGlowIntensity", intensity);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("sunGlowIntensity", intensity);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("sunGlowIntensity", intensity);
        }

        //sets the sun glow falloff of the sky shader in the renderer settings
        public static void SetSunGlowFalloff(float falloff)
        {
            Renderer.Settings.Sky.SunGlowFalloff = falloff;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("sunGlowFalloff", falloff);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("sunGlowFalloff", falloff);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("sunGlowFalloff", falloff);
        }

        //sets the sun scatter color of the sky shader in the renderer settings
        public static void SetSunScatterColor(Vector3 color)
        {
            Renderer.Settings.Sky.SunScatterColor = color;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("sunScatterColor", color);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("sunScatterColor", color);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetVector3("sunScatterColor", color);
        }

        //sets the sun scatter intensity of the sky shader in the renderer settings
        public static void SetSunScatterIntensity(float intensity)
        {
            Renderer.Settings.Sky.SunScatterIntensity = intensity;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("sunScatterIntensity", intensity);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("sunScatterIntensity", intensity);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("sunScatterIntensity", intensity);
        }

        //sets the sun scatter falloff of the sky shader in the renderer settings
        public static void SetSunScatterFalloff(float falloff)
        {
            Renderer.Settings.Sky.SunScatterFalloff = falloff;

            Renderer.skyShader.Activate();
            Renderer.skyShader.SetFloat("sunScatterFalloff", falloff);

            Renderer.blockShader.Activate();
            Renderer.blockShader.SetFloat("sunScatterFalloff", falloff);

            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("sunScatterFalloff", falloff);
        }
    }
}