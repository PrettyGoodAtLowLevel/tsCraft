using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Entities;
using OurCraft.Gameplay.RenderComponents;
using OurCraft.Gameplay.Visuals;
using OurCraft.Graphics.ChunkRendering;
using OurCraft.Graphics.EntityRendering;
using OurCraft.Graphics.GpuObjects;
using OurCraft.Graphics.Settings;
using OurCraft.Graphics.SkyRendering;
using OurCraft.Graphics.UiRendering;
using OurCraft.Utils;
using OurCraft.World.WorldData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Graphics
{
    //does all rendering for game in one spot
    public class Renderer
    {
        //render objects
        private CameraRender? sceneCamera;                           //camera for view-projection matrix
        private readonly SkyIcoSphere skySphere;                     //skybox
        public readonly ChunkManager world;                          //all chunks to draw
        public readonly FullscreenQuad postProcessingQuad;           //post processing image layered on everything

        //settings
        public static readonly GraphicsSettings Settings = new();    //all render settings
        
        //renderers
        public static readonly ChunkRenderer solidChunkRenderer = new(maxBytes:1_900_000_000);
        public static readonly ChunkRenderer transparentChunkRenderer = new(maxBytes: 800_000_000);
        public static readonly EntityRenderer entityRenderer = new(maxBytes: 50_000_000);
        public static readonly UiRenderer uiRenderer = new(maxBytes:5_000_000);
        public static readonly UiHolder uiHolder = new();

        //objects to render
        private static readonly List<SubChunk> visibleSubChunks = [];
        private static readonly List<EntityRender> visibleEntities = [];
        private static readonly List<UiMesh> uiMeshes = [];

        //3d shaders
        public static readonly Shader blockShader = new();           //regular chunk shader
        public static readonly Shader transparentBlockShader = new();//transparent chunk shader
        public static readonly Shader debugShader = new();           //renders debug aabbs
        public static readonly Shader entityShader = new();          //renders entities
        public static readonly Shader skyShader = new();             //draws skybox

        //2d shaders
        public static readonly Shader oitResolveShader = new();      //resolves transparency texture buffers
        public static readonly Shader postShader = new();            //all post processing effects done here
        public static readonly Shader uiShader = new();

        //texture buffers
        public readonly OitFBO oitFBO;                               //transparency buffer
        public readonly FBO postFBO;                                 //final post effects
        public readonly FBO resolvedSceneFBO;                        //transparency filtered scene

        //state tracking
        public static int screenWidth, screenHeight;
        private float shaderTime = 0.0f;
        public static int VisibleSubchunkCount => visibleSubChunks.Count;
        public static int VisibleEntityPartCount;
        public static int VisibleEntities;
        public static int ChunkVertexCount => ChunkSolidVertexCount + ChunkTransparentVertexCount;
        public static int ChunkSolidVertexCount = 0;
        public static int ChunkTransparentVertexCount = 0;

        //atmosphere
        float currentExposure;  
        public static Vector3 sunDirection = Vector3.Normalize(new Vector3(0.4f, -0.8f, 0.2f));

        //render entities
        public BaseSystem<DebugWireBox>? WireBoxes;
        public BaseSystem<DebugBox>? Boxes;
        public BaseSystem<DebugLine>? Lines;
        public BaseSystem<DebugSphere>? Spheres;
        public BaseSystem<DebugWireSphere>? WireSpheres;
        public BaseSystem<EntityRender>? EntityRender;

        //loads all openGL objects, get object refrences
        public Renderer(ref ChunkManager world,  int width, int height)
        {
            //assign values create shaders
            this.world = world;
            screenWidth = width;
            screenHeight = height;        

            //configure openGL and post processing
            ConfigureOpenGL(width, height);

            postFBO = new FBO(width, height, true);                   //opaque scene
            resolvedSceneFBO = new FBO(width, height, true);          //resolved scene
            oitFBO = new OitFBO(width, height, postFBO.DepthTexture); //shares scene depth

            skySphere = new SkyIcoSphere(1f, 1);
            skySphere.Upload();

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
            sceneCamera = EntityManager.GetSystem<CameraRender>()?.Components[0];
            if (sceneCamera == null) return;

            UpdateSwayTime();
            UpdateExposure(sceneCamera);
           
            DrawWorld(sceneCamera);
            ResolveTransparency();
            
            DrawPostProcesing();
            DrawUI();
        }

        //updates time values in vertex shaders, for things like wind sway
        public void UpdateSwayTime()
        {
            shaderTime += (float)Time.DeltaTime;

            transparentBlockShader.Activate();
            transparentBlockShader.SetFloat("uTime", shaderTime);

            blockShader.Activate();
            blockShader.SetFloat("uTime", shaderTime);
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
            GetVisibleChunks(sceneCamera);

            //opaque scene
            postFBO.Bind();
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            DrawSky();
            if (Settings.DrawWireFrame) GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Line);
            DrawDebugMeshes(sceneCamera);
            using (Profiler.Scope("Entity Rendering")) DrawEntityMeshes(sceneCamera);
            using (Profiler.Scope("Chunk Rendering Opaque")) DrawRawChunksOpaque(sceneCamera, blockShader);
            
            //transparency accumulation
            oitFBO.Bind();
            oitFBO.Clear(); //accum = 0, reveal = 1
            using (Profiler.Scope("Chunk Rendering Transparent")) DrawRawChunksTransparent(sceneCamera);
            oitFBO.Unbind(screenWidth, screenHeight);
            if (Settings.DrawWireFrame) GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);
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

        //draw bloom, chromatic abberation, vignette, etc ontop of resolved scene texture
        public void DrawPostProcesing()
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            postShader.Activate();

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, resolvedSceneFBO.ColorTexture);
            
            postProcessingQuad.Draw();
        }

        //draws all ui quads after post processing
        public static void DrawUI()
        {
            //ui is screen-space
            GL.Disable(EnableCap.DepthTest);
            GL.DepthMask(false);

            //ui transparency
            GL.Enable(EnableCap.Blend);
            GL.BlendEquation(BlendEquationMode.FuncAdd);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            //ui quads don't need face culling
            GL.Disable(EnableCap.CullFace);

            uiShader.Activate();
            uiShader.SetVector2("uResolution", new Vector2(screenWidth, screenHeight));

            uiRenderer.BuildDrawList(uiMeshes, uiMeshes.Count);
            uiRenderer.Draw();

            //restore state
            GL.Disable(EnableCap.Blend);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthMask(true);
            GL.Enable(EnableCap.CullFace);
        }

        //get all render boxes and draw them
        private void DrawDebugMeshes(CameraRender sceneCamera)
        {           
            WireBoxes = EntityManager.GetSystem<DebugWireBox>();
            Boxes = EntityManager.GetSystem<DebugBox>();
            Lines = EntityManager.GetSystem<DebugLine>();
            Spheres = EntityManager.GetSystem<DebugSphere>();
            WireSpheres = EntityManager.GetSystem<DebugWireSphere>();

            debugShader.Activate();
            if (Lines != null) foreach (var line in Lines.Components) line.mesh.Draw(debugShader, line.Transform, sceneCamera.Transform.WorldPosition);

            if (WireBoxes != null) foreach (var box in WireBoxes.Components) box.mesh.Draw(debugShader, box.Transform, sceneCamera.Transform.WorldPosition);
            if (Boxes != null) foreach (var box in Boxes.Components) box.mesh.Draw(debugShader, box.Transform, sceneCamera.Transform.WorldPosition);

            if (WireSpheres != null) foreach (var sphere in WireSpheres.Components) sphere.mesh.Draw(debugShader, sphere.Transform, sceneCamera.Transform.WorldPosition);
            if (Spheres != null) foreach (var sphere in Spheres.Components) sphere.mesh.Draw(debugShader, sphere.Transform, sceneCamera.Transform.WorldPosition);
        }

        //get all entity meshes and draw them
        private void DrawEntityMeshes(CameraRender sceneCamera)
        {
            EntityRender = EntityManager.GetSystem<EntityRender>();
            if (this.EntityRender == null) return;

            var models = EntityRender.Components;
            var frustum = sceneCamera.GetFrustum();
            Vector3d camPos = sceneCamera.Transform.WorldPosition;           

            VisibleEntityPartCount = 0;
            VisibleEntities = 0;
            entityShader.Activate();
            visibleEntities.Clear();

            foreach (var mod in models)
            {
                Vector3d modelMin = mod.Transform.WorldPosition - new Vector3d(mod.relativeSize, mod.relativeSize, mod.relativeSize);
                Vector3d modelMax = mod.Transform.WorldPosition + new Vector3d(mod.relativeSize, mod.relativeSize, mod.relativeSize);

                Vector3 min = (Vector3)(modelMin - camPos);
                Vector3 max = (Vector3)(modelMax - camPos);

                if (!FrustumCulling.IsBoxInFrustum(frustum, min, max)) continue;
                visibleEntities.Add(mod);
                VisibleEntityPartCount += mod.model.meshes.Count;
                VisibleEntities++;
            }

            entityRenderer.BuildDrawList(visibleEntities, VisibleEntityPartCount, sceneCamera.Transform.WorldPosition);
            entityRenderer.Draw();
        }

        //draw all solid chunks
        private static void DrawRawChunksOpaque(CameraRender sceneCamera, Shader shader)
        {
            shader.Activate();

            GL.Enable(EnableCap.DepthTest);
            GL.DepthMask(true);
            GL.Disable(EnableCap.Blend);

            shader.SetVector3("camPosition", (Vector3)sceneCamera.Transform.WorldPosition);         
            solidChunkRenderer.BuildDrawList(visibleSubChunks, VisibleSubchunkCount, opaque: true, sceneCamera.Transform.WorldPosition);
            solidChunkRenderer.Draw();
        }

        //draws all the transparent chunks with blending enabled
        private static void DrawRawChunksTransparent(CameraRender sceneCamera)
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
            transparentChunkRenderer.BuildDrawList(visibleSubChunks, VisibleSubchunkCount, opaque: false, sceneCamera.Transform.WorldPosition);           
            transparentChunkRenderer.Draw();

            GL.DepthMask(true);
            GL.Disable(EnableCap.Blend);
        }

        //makes sure that fbos work properly on resize
        public void ResizeScene(int width, int height)
        {
            //needs to resolve ui renderer
            screenHeight = height;
            screenWidth = width;

            postShader.Activate();
            postShader.SetVector2("uResolution", new Vector2(width, height));

            if (sceneCamera != null)
            {
                sceneCamera.width = width;
                sceneCamera.height = height;
            }

            uiHolder.FreeResources();
            uiMeshes.Clear();
            uiHolder.SetupUi();
        }

        //update camera matrix for shader
        private static void UpdateCamera(CameraRender sceneCamera)
        {
            sceneCamera.UpdateMatrix();

            sceneCamera.SendViewProjection(skyShader);
            sceneCamera.SendToShader(blockShader, "camMatrix");
            sceneCamera.SendToShader(transparentBlockShader, "camMatrix");
            sceneCamera.SendToShader(debugShader, "camMatrix");
            sceneCamera.SendToShader(entityShader, "camMatrix");
        }

        //gets all the visible chunks
        private List<SubChunk> GetVisibleChunks(CameraRender sceneCamera)
        {            
            visibleSubChunks.Clear();

            Vector3d camPos = sceneCamera.Transform.WorldPosition;
            var frustum = sceneCamera.GetFrustum();

            foreach(Region region in world.RegionMap.Values)
            {
                Vector3 rMin = (Vector3)(region.RegionMin - camPos);
                Vector3 rMax = (Vector3)(region.RegionMax - camPos);
                if (!FrustumCulling.IsBoxInFrustum(frustum, rMin, rMax)) continue;

                foreach (Chunk chunk in region.regionChunks.Values)
                {
                    if (chunk.GetState() != ChunkState.Render_Ready) continue;
                    if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) continue;

                    Vector3 cMin = (Vector3)(chunk.ChunkMin - camPos);
                    Vector3 cMax = (Vector3)(chunk.ChunkMax - camPos);
                    if (!FrustumCulling.IsBoxInFrustum(frustum, cMin, cMax)) continue;

                    foreach (SubChunk sub in chunk.SubChunks)
                    {
                        if (!sub.HasMesh()) continue;

                        //shift chunk bounds into camera-relative space
                        Vector3 sMin = (Vector3)(sub.ChunkMin - camPos);
                        Vector3 sMax = (Vector3)(sub.ChunkMax - camPos);

                        if (!FrustumCulling.IsBoxInFrustum(frustum, sMin, sMax)) continue;
                        visibleSubChunks.Add(sub);
                    }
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
                ChunkSolidVertexCount += handle.VertexCount;
            }

            if (subChunk.TransparentGeoGPU.HasVertexData())
            {
                if (!transparentChunkRenderer.UploadSubChunk(subChunk.TransparentGeoGPU, out GPUMeshHandle handle))
                {
                    throw new InvalidOperationException($"Transparent GPU buffer full. " + $"Requested={subChunk.TransparentGeoGPU.vertexCount}, " +
                    $"Free={transparentChunkRenderer.vertices.FreeVertices}, " + $"Largest={transparentChunkRenderer.vertices.LargestFreeBlock}");
                }

                subChunk.TransparentHandle = handle;
                ChunkTransparentVertexCount += handle.VertexCount;
            }
        }

        //frees a subchunk from global chunk vertex buffer
        public static void FreeSubChunk(SubChunk sub)
        {
            ChunkSolidVertexCount -= sub.SolidHandle.VertexCount;
            ChunkTransparentVertexCount -= sub.TransparentHandle.VertexCount;

            solidChunkRenderer.Free(ref sub.SolidHandle);
            transparentChunkRenderer.Free(ref sub.TransparentHandle);
        }

        //adds an ui mesh to global ui buffer
        public static void AddUiMesh(UiMesh mesh)
        {         
            if (mesh.handle.Valid)
                throw new InvalidOperationException("Attempting to upload a ui part that already has a solid GPU allocation.");

            if (mesh.HasVertexData())
            {
                if (!uiRenderer.UploadUiQuad(mesh, out GPUMeshHandle handle))
                {
                    throw new InvalidOperationException($"UI GPU buffer full. " + $"Requested={mesh.vertices.Count}, " +
                    $"Free={uiRenderer.vertices.FreeVertices}, " + $"Largest={uiRenderer.vertices.LargestFreeBlock}");
                }
                uiMeshes.Add(mesh);
                mesh.handle = handle;
            }
        }

        //removes a ui mesh from the global ui buffer
        public static void FreeUiMesh(UiMesh mesh)
        {
            uiRenderer.Free(ref mesh.handle);
        }

        //adds an entity mesh to global entity buffer
        public static void AddEntityPart(EntityMeshTransform entPart)
        {
            if (entPart.handle.Valid)
                throw new InvalidOperationException("Attempting to upload an entity part that already has a solid GPU allocation.");

            if (entPart.mesh.HasVertexData())
            {
                if (!entityRenderer.UploadEntityMesh(entPart.mesh, out GPUMeshHandle handle))
                {
                    throw new InvalidOperationException($"Entity GPU buffer full. " + $"Requested={entPart.mesh.vertices.Count}, " +
                    $"Free={entityRenderer.vertices.FreeVertices}, " + $"Largest={entityRenderer.vertices.LargestFreeBlock}");
                }

                entPart.handle = handle;
            }
        }

        //removes an entity mesh from the global entity mesh buffer
        public static void FreeEntityPart(EntityMeshTransform entPart)
        {
            entityRenderer.Free(ref entPart.handle);
        }
    }
}