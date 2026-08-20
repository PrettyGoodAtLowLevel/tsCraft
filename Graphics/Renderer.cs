using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Entities.Components.Rendering;
using OurCraft.Entities.Internal;
using OurCraft.Graphics.ChunkRendering;
using OurCraft.Graphics.GLObjects;
using OurCraft.Graphics.Settings;
using OurCraft.Graphics.SkyRendering;
using OurCraft.Utility;
using OurCraft.World.WorldData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Graphics
{
    //does all rendering for game in one spot
    public class Renderer
    {
        //render objects
        private readonly CameraRender? sceneCamera;                  //camera for view-projection matrix
        private readonly IcoSphere skySphere;                        //skybox
        public readonly ChunkManager world;                          //all chunks to draw
        public readonly FullscreenQuad postProcessingQuad;           //post processing image layered on everything
        public static readonly GraphicsSettings Settings = new();    //not technically a render object, but has all render settings
        private readonly List<SubChunk> visibleSubChunks = new();
        public static ChunkMeshRenderer solidChunkRenderer = new(maxBytes:1_900_000_000);
        public static ChunkMeshRenderer transparentChunkRenderer = new(maxBytes: 800_000_000);

        //3d shaders
        public static readonly Shader blockShader = new();           //regular chunk shader
        public static readonly Shader transparentBlockShader = new();//transparent chunk shader
        public static readonly Shader debugAABBShader = new();       //renders debug aabbs
        public static readonly Shader entityShader = new();          //renders entities
        public static readonly Shader shadowShader = new();          //(WIP) shadow mapper
        public static readonly Shader skyShader = new();             //draws skybox

        //post processing shaders
        public static readonly Shader oitResolveShader = new();      //resolves transparency texture buffers
        public static readonly Shader postShader = new();            //all post processing effects done here
        public static readonly Shader brightPassShader = new();      //bloom bright pass texture
        public static readonly Shader blurShader = new();            //bloom blur texture, to layer on post texture

        //texture buffers
        public readonly ShadowMapFBO shadowFBO;                      //will be revamped to shadow cascades
        public readonly OitFBO oitFBO;                               //transparency buffer
        public readonly FBO postFBO;                                 //final post effects
        public readonly FBO resolvedSceneFBO;                        //transparency filtered scene
        public readonly FBO brightPassFBO;                           //bright bloom texture buffer
        public readonly FBO bloomPingFBO;                            //bloom blur buffer 1
        public readonly FBO bloomPongFBO;                            //bloom blur buffer 2

        //state tracking
        public static int screenWidth, screenHeight;
        private float shaderTime = 0.0f;

        //atmosphere
        float currentExposure;  
        public static Vector3 sunDirection = Vector3.Normalize(new Vector3(0.4f, -0.8f, 0.2f));

        //loads all openGL objects, get object refrences
        public Renderer(ref ChunkManager world,  int width, int height)
        {
            //assign values create shaders
            this.world = world;
            sceneCamera = CameraRenderSystem.Current;
            screenWidth = width;
            screenHeight = height;

            //configure openGL and post processing
            ConfigureOpenGL(width, height);

            postFBO = new FBO(width, height, true);                   //opaque scene
            resolvedSceneFBO = new FBO(width, height, true);          //resolved scene
            oitFBO = new OitFBO(width, height, postFBO.DepthTexture); //shares scene depth

            skySphere = new IcoSphere(1f, 1);
            skySphere.Upload();

            brightPassFBO = new FBO(width, height, false);
            bloomPingFBO = new FBO(width, height, false);
            bloomPongFBO = new FBO(width, height, false);
            shadowFBO = new ShadowMapFBO(4096, 4096);

            postProcessingQuad = new FullscreenQuad();
        }

        //configure openGL properly
        private static void ConfigureOpenGL(int width, int height)
        {
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.CullFace);
            GL.CullFace(TriangleFace.Back);

            GL.Enable(EnableCap.FramebufferSrgb);
            GL.Viewport(0, 0, width, height);
        }

        //draws a frame in a current world
        public void RenderSceneFrame()
        {
            if (sceneCamera == null) return;

            UpdateSwayTime();
            UpdateExposure(sceneCamera);

            DrawWorld(sceneCamera);
            ResolveTransparency();

            if (Settings.UseBloom)  BuildBloom();
            DrawPostProcesing();
        }

        //updates time values in vertex shaders, for things like wind sway
        public void UpdateSwayTime()
        {
            shaderTime += (float)Time.DeltaTime;

            transparentBlockShader.Activate();
            transparentBlockShader.SetFloat("uTime", shaderTime);

            blockShader.Activate();
            blockShader.SetFloat("uTime", shaderTime);

            shadowShader.Activate();
            shadowShader.SetFloat("uTime", shaderTime);
        }

        //updates exposure value of shader based on player pos skylight
        public void UpdateExposure(CameraRender sceneCamera)
        {
            postShader.Activate();
            if (!Settings.UseExposure)
            {
                postShader.SetFloat("exposure", 1.0f);
                return;
            }

            float skylight = WorldBlockData.GetSkyLight(sceneCamera.Transform.WorldPosition, world);
            float targetExposure = MathHelper.Lerp(Settings.Exposure.MaxExposure, Settings.Exposure.MinExposure, (skylight / 15f));

            currentExposure = MathHelper.Lerp(currentExposure, targetExposure, (float)Time.DeltaTime * Settings.Exposure.AdaptationSpeed);
            postShader.SetFloat("exposure", currentExposure);
        }

        //draws all chunks, entities, and debug boxes
        public void DrawWorld(CameraRender sceneCamera)
        {
            UpdateCamera(sceneCamera);
            GetChunks(sceneCamera);

            //opaque scene
            postFBO.Bind();
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            DrawSky();
            DrawDebugBoxes(sceneCamera);
            using (Profiler.Scope("Entity Rendering")) DrawEntityMeshes(sceneCamera);
            using (Profiler.Scope("Chunk Rendering Opaque")) DrawRawChunksOpaque(sceneCamera, blockShader);
            
            //transparency accumulation
            oitFBO.Bind();
            oitFBO.Clear(); //accum = 0, reveal = 1
            using (Profiler.Scope("Chunk Rendering Transparent")) DrawRawChunksTransparent(sceneCamera);
            oitFBO.Unbind(screenWidth, screenHeight);
        }

        //draws the sky sphere around the camera
        private void DrawSky()
        {
            skyShader.Activate();
            skyShader.SetVector3("sunDirection", Vector3.Normalize(sunDirection));

            GL.DepthMask(false);
            GL.DepthFunc(DepthFunction.Lequal);

            //draw inside of sphere
            GL.CullFace(TriangleFace.Front);
            skySphere.Draw();
            GL.CullFace(TriangleFace.Back);

            GL.DepthMask(true);
            GL.DepthFunc(DepthFunction.Less);
        }

        //resolve transparency over opaque scene
        public void ResolveTransparency()
        {
            resolvedSceneFBO.Bind();
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            oitResolveShader.Activate();

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, postFBO.ColorTexture);

            GL.ActiveTexture(TextureUnit.Texture1);
            GL.BindTexture(TextureTarget.Texture2D, oitFBO.AccumTexture);

            GL.ActiveTexture(TextureUnit.Texture2);
            GL.BindTexture(TextureTarget.Texture2D, oitFBO.RevealTexture);

            postProcessingQuad.Draw();
            resolvedSceneFBO.Unbind(screenWidth, screenHeight);
        }

        //gets the bloom texture ready for post processing
        public void BuildBloom()
        {
            ExtractBrightAreas();
            BlurBloom();
        }

        //draw bloom, chromatic abberation, vignette, etc ontop of resolved scene texture
        public void DrawPostProcesing()
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            postShader.Activate();

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, resolvedSceneFBO.ColorTexture);

            GL.ActiveTexture(TextureUnit.Texture1);
            GL.BindTexture(TextureTarget.Texture2D, bloomPongFBO.ColorTexture);

            postProcessingQuad.Draw();
        }

        //creates a texture of all the bright spots in our scene
        private void ExtractBrightAreas()
        {
            brightPassFBO.Bind();
            brightPassShader.Activate();

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, resolvedSceneFBO.ColorTexture);

            postProcessingQuad.Draw();
            brightPassFBO.Unbind(screenWidth, screenHeight);
        }

        //blurs all of the bright spots found in the brightness pass
        private void BlurBloom()
        {
            bool horizontal = true;
            bool firstPass = true;
            int blurIterations = Settings.Bloom.BlurIterations;

            //two pass blur
            for (int i = 0; i < blurIterations; i++)
            {
                var targetFbo = horizontal ? bloomPingFBO : bloomPongFBO;
                var sourceTex = firstPass ? brightPassFBO.ColorTexture : (horizontal ? bloomPongFBO.ColorTexture : bloomPingFBO.ColorTexture);

                targetFbo.Bind();
                blurShader.Activate();
                blurShader.SetBool("horizontal", horizontal);

                GL.ActiveTexture(TextureUnit.Texture1);
                GL.BindTexture(TextureTarget.Texture2D, sourceTex);

                postProcessingQuad.Draw();
                targetFbo.Unbind(screenWidth, screenHeight);

                horizontal = !horizontal;
                if (firstPass) firstPass = false;
            }
        }

        //get all render boxes and draw them
        private static void DrawDebugBoxes(CameraRender sceneCamera)
        {
            var boxes = DebugRenderSystem.AllRenderBoxes;
            debugAABBShader.Activate();
            foreach (var box in boxes) box.mesh.Draw(debugAABBShader, box.Transform, sceneCamera.Transform.WorldPosition + sceneCamera.offset);            
        }

        //get all entity meshes and draw them
        private static void DrawEntityMeshes(CameraRender sceneCamera)
        {
            var models = EntityRenderSystem.AllModels;
            Vector3 camPos = (Vector3)sceneCamera.Transform.WorldPosition;
            var frustum = sceneCamera.GetFrustum();
            entityShader.Activate();

            foreach (var mod in models)
            {
                Vector3d modelMin = mod.Transform.WorldPosition - new Vector3d(mod.relativeSize, mod.relativeSize, mod.relativeSize);
                Vector3d modelMax = mod.Transform.WorldPosition + new Vector3d(mod.relativeSize, mod.relativeSize, mod.relativeSize);

                Vector3 min = (Vector3)modelMin - camPos;
                Vector3 max = (Vector3)modelMax - camPos;

                if (!FrustumCulling.IsBoxInFrustum(frustum, min, max)) continue;
                mod.model.Draw(entityShader, sceneCamera.Transform.WorldPosition + sceneCamera.offset);
            }
        }

        //draw all solid chunks
        private void DrawRawChunksOpaque(CameraRender sceneCamera, Shader shader)
        {
            shader.Activate();

            GL.Enable(EnableCap.DepthTest);
            GL.DepthMask(true);
            GL.Disable(EnableCap.Blend);

            shader.SetVector3("camPosition", (Vector3)sceneCamera.Transform.WorldPosition);
            solidChunkRenderer.BuildDrawList(visibleSubChunks, opaque:true, sceneCamera.Transform.WorldPosition + sceneCamera.offset);
            solidChunkRenderer.Draw();
        }

        //draws all the transparent chunks with blending enabled
        private void DrawRawChunksTransparent(CameraRender sceneCamera)
        {
            transparentBlockShader.Activate();

            GL.Enable(EnableCap.DepthTest);
            GL.DepthMask(false);
            GL.Enable(EnableCap.Blend);

            //accumulation buffer: additive
            GL.BlendEquation(0, BlendEquationMode.FuncAdd);
            GL.BlendFunc(0, BlendingFactorSrc.One, BlendingFactorDest.One);

            //revealage buffer: multiply by (1 - alpha)
            GL.BlendEquation(1, BlendEquationMode.FuncAdd);
            GL.BlendFunc(1, BlendingFactorSrc.Zero, BlendingFactorDest.OneMinusSrcColor);

            transparentBlockShader.SetVector3("camPosition", (Vector3)sceneCamera.Transform.WorldPosition);
            transparentChunkRenderer.BuildDrawList(visibleSubChunks, opaque:false, sceneCamera.Transform.WorldPosition + sceneCamera.offset);
            transparentChunkRenderer.Draw();

            GL.DepthMask(true);
            GL.Disable(EnableCap.Blend);
        }

        //makes sure that fbos work properly on resize
        public void ResizeScene(int width, int height)
        {
            screenHeight = height;
            screenWidth = width;

            postShader.Activate();
            postShader.SetVector2("uResolution", new Vector2(width, height));

            if (sceneCamera != null)
            {
                sceneCamera.width = width;
                sceneCamera.height = height;
            }
        }

        //update camera matrix for shader
        private static void UpdateCamera(CameraRender sceneCamera)
        {
            sceneCamera.UpdateMatrix();

            sceneCamera.SendViewProjection(skyShader);
            sceneCamera.SendToShader(blockShader, "camMatrix");
            sceneCamera.SendToShader(transparentBlockShader, "camMatrix");
            sceneCamera.SendToShader(debugAABBShader, "camMatrix");
            sceneCamera.SendToShader(entityShader, "camMatrix");
        }

        //gets all the visible chunks
        private List<SubChunk> GetChunks(CameraRender sceneCamera)
        {
            visibleSubChunks.Clear();

            Vector3 camPos = (Vector3)sceneCamera.Transform.WorldPosition;
            var frustum = sceneCamera.GetFrustum();
           
            foreach (Chunk chunk in world.ChunkMap.Values)
            {
                if (chunk.GetState() != ChunkState.Render_Ready) continue;
                if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) continue;

                Vector3 cMin = (Vector3)chunk.ChunkMin - camPos;
                Vector3 cMax = (Vector3)chunk.ChunkMax - camPos;
                if (!FrustumCulling.IsBoxInFrustum(frustum, cMin, cMax)) continue;

                foreach (SubChunk sub in chunk.SubChunks)
                {
                    if (!sub.HasMesh()) continue;

                    //shift chunk bounds into camera-relative space
                    Vector3 sMin = (Vector3)sub.ChunkMin - camPos;
                    Vector3 sMax = (Vector3)sub.ChunkMax - camPos;

                    if (!FrustumCulling.IsBoxInFrustum(frustum, sMin, sMax)) continue;
                    visibleSubChunks.Add(sub); 
                }
            }

            return visibleSubChunks;
        }

        //adds a subchunk to the global mesh buffer
        public static void AddSubChunk(SubChunk subChunk)
        {          
            if (subChunk.SolidHandle.Valid)
            throw new InvalidOperationException("Attempting to upload a subchunk that already has a solid GPU allocation.");

            if (subChunk.TransparentHandle.Valid)
            throw new InvalidOperationException("Attempting to upload a subchunk that already has a transparent GPU allocation.");

            if (subChunk.SolidGeoGPU.HasVertexData())
            {
                if (!solidChunkRenderer.UploadSubChunk(subChunk.SolidGeoGPU, out GPUMeshHandle handle))
                {
                    throw new InvalidOperationException($"Solid GPU buffer full. " + $"Requested={subChunk.SolidGeoGPU.vertexCount}, " +
                    $"Free={solidChunkRenderer.vertices.FreeVertices}, " + $"Largest={solidChunkRenderer.vertices.LargestFreeBlock}");
                }

                subChunk.SolidHandle = handle;
            }

            if (subChunk.TransparentGeoGPU.HasVertexData())
            {
                if (!transparentChunkRenderer.UploadSubChunk(subChunk.TransparentGeoGPU, out GPUMeshHandle handle))
                {
                    throw new InvalidOperationException($"Transparent GPU buffer full. " + $"Requested={subChunk.TransparentGeoGPU.vertexCount}, " +
                    $"Free={transparentChunkRenderer.vertices.FreeVertices}, " + $"Largest={transparentChunkRenderer.vertices.LargestFreeBlock}");
                }

                subChunk.TransparentHandle = handle;
            }
        }

        //frees a subchunk from global chunk vertex buffer
        public static void FreeSubChunk(SubChunk sub)
        {
            solidChunkRenderer.Free(ref sub.SolidHandle);
            transparentChunkRenderer.Free(ref sub.TransparentHandle);
        }

        //gets total video memory currently used by application, not the same as allocated vram (which is about 3gb)
        public long GetVertexFootprintMB(out long totalVertices)
        {
            long total = 0;

            foreach (Chunk chunk in world.ChunkMap.Values)
            {
                if (chunk.GetState() != ChunkState.Render_Ready) continue;
                if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) continue;

                foreach (SubChunk sub in chunk.SubChunks)
                {
                    //skip empty subchunks or no mesh
                    if (!sub.HasMesh()) continue;

                    total += sub.TransparentGeoGPU.vertexCount;
                    total += sub.SolidGeoGPU.vertexCount;
                }
            }

            totalVertices = total;
            return (total * 16 / 1_000_000);
        }

        //gets the information on the global mesh buffer(s)
        public void DebugChunkRender()
        {
            Console.Clear();
            Console.WriteLine("Rendering Memory Debug");
            Console.WriteLine("Total Vertex Memory: " + GetVertexFootprintMB(out long totalVerts) + " mb");
            Console.WriteLine("Total Vertices: " + totalVerts);

            Console.WriteLine();
            Console.WriteLine("Solid Chunk Rendering: ");
            Console.WriteLine("Total Vertices Used: " + solidChunkRenderer.vertices.AllocatedVertices);
            Console.WriteLine("Total Vertex Capacity: " + solidChunkRenderer.vertices.CapacityVertices);
            Console.WriteLine("Total Free Vertices: " + solidChunkRenderer.vertices.FreeVertices);
            Console.WriteLine("Largest Free Block: " + solidChunkRenderer.vertices.LargestFreeBlock);

            Console.WriteLine();
            Console.WriteLine("Transparent Chunk Rendering: ");
            Console.WriteLine("Total Vertices Used: " + transparentChunkRenderer.vertices.AllocatedVertices);
            Console.WriteLine("Total Vertex Capacity: " + transparentChunkRenderer.vertices.CapacityVertices);
            Console.WriteLine("Total Free Vertices: " + transparentChunkRenderer.vertices.FreeVertices);
            Console.WriteLine("Largest Free Block: " + transparentChunkRenderer.vertices.LargestFreeBlock);

        }
    }
}