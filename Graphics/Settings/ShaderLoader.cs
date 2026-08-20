using OpenTK.Mathematics;
using OurCraft.Utility;
using OurCraft.Graphics.GLObjects;

namespace OurCraft.Graphics.Settings
{   
    //loads shaders, no really
    public static class ShaderLoader
    {
        //main function for loading all shaders, split this into whatever you want
        public static void LoadShaders()
        {
            CreateShaders();

            SetupChunkShader(Renderer.blockShader);
            SetupChunkShader(Renderer.transparentBlockShader);

            InitalizeShaders();
            ConfigurePostProcessShaders();
            SetUpSkyShader();
            SetUpBlockSkyShader();
            SetupEntitySkyShader();
        }

        //create all shaders
        private static void CreateShaders()
        {
            Renderer.blockShader.Create("BlockRendering/block.vert", "BlockRendering/block.frag");
            Renderer.transparentBlockShader.Create("BlockRendering/block.vert", "BlockRendering/blockOIT.frag");

            Renderer.debugAABBShader.Create("DebugDrawing/DebugAABB.vert", "DebugDrawing/DebugAABB.frag");
            Renderer.entityShader.Create("EntityDrawing/Entity.vert", "EntityDrawing/Entity.frag");

            Renderer.oitResolveShader.Create("Post Processing/fullscreen.vert", "Post Processing/oit_resolve.frag");
            Renderer.postShader.Create("Post Processing/fullscreen.vert", "Post Processing/postFX.frag");

            Renderer.brightPassShader.Create("Post Processing/fullscreen.vert", "Post Processing/bloom.frag");
            Renderer.blurShader.Create("Post Processing/fullscreen.vert", "Post Processing/blur.frag");

            Renderer.skyShader.Create("Sky/sky.vert", "Sky/sky.frag");
            Renderer.shadowShader.Create("Shadows/shadow.vert", "Shadows/shadow.frag");
        }

        //sets up textures and important variables in the shaders
        private static void InitalizeShaders()
        {
            //resolve pass
            Renderer.oitResolveShader.Activate();
            Renderer.oitResolveShader.SetInt("opaqueTex", 0);
            Renderer.oitResolveShader.SetInt("oitAccumTex", 1);
            Renderer.oitResolveShader.SetInt("oitRevealTex", 2);

            //post pass
            Renderer.postShader.Activate();
            Renderer.postShader.SetInt("sceneTex", 0);
            Renderer.postShader.SetInt("bloomTex", 1);

            Renderer.brightPassShader.Activate();
            Renderer.brightPassShader.SetInt("sceneTex", 0);

            Renderer.blurShader.Activate();
            Renderer.blurShader.SetInt("sceneTex", 1);
        }

        //sets up the shader uniforms for post processing
        private static void ConfigurePostProcessShaders()
        {
            Renderer.postShader.Activate();
            Renderer.postShader.SetFloat("saturation", Renderer.Settings.ColorGrading.Saturation);
            Renderer.postShader.SetFloat("caStrength", Renderer.Settings.ColorGrading.ChromaticAberration);
            Renderer.postShader.SetFloat("vignetteStrength", Renderer.Settings.ColorGrading.Vignette);
            Renderer.postShader.SetVector3("tintColor", Renderer.Settings.ColorGrading.TintColor);
            Renderer.postShader.SetFloat("tintIntensity", Renderer.Settings.ColorGrading.TintStrength);
            Renderer.postShader.SetFloat("bloomIntensity", Renderer.Settings.Bloom.Intensity);

            Renderer.brightPassShader.Activate();
            Renderer.brightPassShader.SetFloat("threshold", Renderer.Settings.Bloom.Threshold);
            Renderer.brightPassShader.SetFloat("knee", Renderer.Settings.Bloom.SoftKnee);

            Renderer.blurShader.Activate();
            Renderer.blurShader.SetVector2("Resolution", new Vector2(Renderer.screenWidth / Renderer.Settings.Bloom.DownsampleFactor,
            Renderer.screenHeight / Renderer.Settings.Bloom.DownsampleFactor));
        }

        //quick setup for chunk shaders to be used for both solid and transparent shaders
        private static void SetupChunkShader(Shader shader)
        {
            shader.Activate();
            shader.SetVector3("skyColor", Renderer.Settings.Sky.SkyLightColor);
            shader.SetFloat("uChunkSize", WorldConstants.CHUNK_WIDTH);
            shader.SetFloat("uChunkHeight", WorldConstants.CHUNK_HEIGHT);

            shader.SetFloat("fogStart", Renderer.Settings.Sky.FogStart);
            shader.SetFloat("fogEnd", Renderer.Settings.Sky.FogEnd);
        }

        //sets up all sky shader uniforms
        private static void SetUpSkyShader()
        {
            Renderer.skyShader.Activate();
            Renderer.skyShader.SetVector3("zenithColor", Renderer.Settings.Sky.ZenithColor);
            Renderer.skyShader.SetVector3("midSkyColor", Renderer.Settings.Sky.MidSkyColor);
            Renderer.skyShader.SetVector3("horizonColor", Renderer.Settings.Sky.HorizonColor);
            Renderer.skyShader.SetVector3("horizonHazeColor", Renderer.Settings.Sky.HorizonHazeColor);
            Renderer.skyShader.SetFloat("horizonHazeStrength", Renderer.Settings.Sky.HorizonHazeStrength);

            Renderer.skyShader.SetVector3("sunDirection", Vector3.Normalize(Renderer.sunDirection));
            Renderer.skyShader.SetVector3("sunColor", Renderer.Settings.Sky.SunColor);
            Renderer.skyShader.SetFloat("sunIntensity", Renderer.Settings.Sky.SunIntensity);
            Renderer.skyShader.SetFloat("sunAngularSize", Renderer.Settings.Sky.SunAngularSize);
            Renderer.skyShader.SetFloat("sunGlowIntensity", Renderer.Settings.Sky.SunGlowIntensity);
            Renderer.skyShader.SetFloat("sunGlowFalloff", Renderer.Settings.Sky.SunGlowFalloff);

            Renderer.skyShader.SetVector3("sunScatterColor", Renderer.Settings.Sky.SunScatterColor);
            Renderer.skyShader.SetFloat("sunScatterIntensity", Renderer.Settings.Sky.SunScatterIntensity);
            Renderer.skyShader.SetFloat("sunScatterFalloff", Renderer.Settings.Sky.SunScatterFalloff);
        }

        public static void SetUpBlockSkyShader()
        {
            Renderer.blockShader.Activate();
            Renderer.blockShader.SetVector3("zenithColor", Renderer.Settings.Sky.ZenithColor);
            Renderer.blockShader.SetVector3("midSkyColor", Renderer.Settings.Sky.MidSkyColor);
            Renderer.blockShader.SetVector3("horizonColor", Renderer.Settings.Sky.HorizonColor);
            Renderer.blockShader.SetVector3("horizonHazeColor", Renderer.Settings.Sky.HorizonHazeColor);
            Renderer.blockShader.SetFloat("horizonHazeStrength", Renderer.Settings.Sky.HorizonHazeStrength);

            Renderer.blockShader.SetVector3("sunDirection", Vector3.Normalize(Renderer.sunDirection));
            Renderer.blockShader.SetVector3("sunColor", Renderer.Settings.Sky.SunColor);
            Renderer.blockShader.SetFloat("sunIntensity", Renderer.Settings.Sky.SunIntensity);
            Renderer.blockShader.SetFloat("sunAngularSize", Renderer.Settings.Sky.SunAngularSize);
            Renderer.blockShader.SetFloat("sunGlowIntensity", Renderer.Settings.Sky.SunGlowIntensity);
            Renderer.blockShader.SetFloat("sunGlowFalloff", Renderer.Settings.Sky.SunGlowFalloff);

            Renderer.blockShader.SetVector3("sunScatterColor", Renderer.Settings.Sky.SunScatterColor);
            Renderer.blockShader.SetFloat("sunScatterIntensity", Renderer.Settings.Sky.SunScatterIntensity);
            Renderer.blockShader.SetFloat("sunScatterFalloff", Renderer.Settings.Sky.SunScatterFalloff);
        }

        public static void SetupEntitySkyShader()
        {
            Renderer.entityShader.Activate();
            Renderer.entityShader.SetFloat("fogStart", Renderer.Settings.Sky.FogStart);
            Renderer.entityShader.SetFloat("fogEnd", Renderer.Settings.Sky.FogEnd);

            Renderer.entityShader.SetVector3("zenithColor", Renderer.Settings.Sky.ZenithColor);
            Renderer.entityShader.SetVector3("midSkyColor", Renderer.Settings.Sky.MidSkyColor);
            Renderer.entityShader.SetVector3("horizonColor", Renderer.Settings.Sky.HorizonColor);
            Renderer.entityShader.SetVector3("horizonHazeColor", Renderer.Settings.Sky.HorizonHazeColor);
            Renderer.entityShader.SetFloat("horizonHazeStrength", Renderer.Settings.Sky.HorizonHazeStrength);

            Renderer.entityShader.SetVector3("sunDirection", Vector3.Normalize(Renderer.sunDirection));
            Renderer.entityShader.SetVector3("sunColor", Renderer.Settings.Sky.SunColor);
            Renderer.entityShader.SetFloat("sunIntensity", Renderer.Settings.Sky.SunIntensity);
            Renderer.entityShader.SetFloat("sunAngularSize", Renderer.Settings.Sky.SunAngularSize);
            Renderer.entityShader.SetFloat("sunGlowIntensity", Renderer.Settings.Sky.SunGlowIntensity);
            Renderer.entityShader.SetFloat("sunGlowFalloff", Renderer.Settings.Sky.SunGlowFalloff);

            Renderer.entityShader.SetVector3("sunScatterColor", Renderer.Settings.Sky.SunScatterColor);
            Renderer.entityShader.SetFloat("sunScatterIntensity", Renderer.Settings.Sky.SunScatterIntensity);
            Renderer.entityShader.SetFloat("sunScatterFalloff", Renderer.Settings.Sky.SunScatterFalloff);
        }
    }
}