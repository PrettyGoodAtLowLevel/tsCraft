#version 460 core
#extension GL_ARB_shader_draw_parameters : require

//inputs
layout(location = 0) in float aXPos;
layout(location = 1) in float aYPos;
layout(location = 2) in float aZPos;
layout(location = 3) in vec2 aUV;
layout(location = 4) in int aLighting;
layout(location = 5) in int aAO;
layout(location = 6) in int aAnimationType;
layout(location = 7) in uint aTexID;

//outputs
out vec2 TexCoords;
out vec3 FragPos;
out vec3 lightColor;
out float skyLight;
out float Ao;
out float faceLight;
flat out uint TextureID;
out vec4 FragPosLightSpace;
out vec3 Normal;

//uniforms
uniform mat4 lightSpaceMatrix;
uniform vec2 uChunkWorldPos;
uniform vec3 camPosition;
uniform mat4 camMatrix;
uniform mat4 model;

uniform float uChunkSize = 16.0;
uniform float uChunkHeight = 384.0;
uniform float uTime = 0.0;

layout(std430, binding = 1)
readonly buffer ChunkPositions
{
    vec4 Positions[];
};

//ambient occlusion lookup
const float AO_TABLE[4] = float[](1.0, 0.85, 0.7, 0.55);

//normal based lighting values, btm, top, frnt, bck, rght, lft
const float FACE_LIGHT[6] = float[6](0.60, 1.00, 0.78, 0.78, 0.72, 0.72);

//expanded normals, btm, top, frnt, bck, rght, lft
const vec3 FACE_NORMALS[6] = vec3[6](vec3( 0,-1, 0), vec3( 0, 1, 0), vec3( 0, 0, 1), vec3( 0, 0,-1), vec3( 1, 0, 0), vec3(-1, 0, 0));

//main
void main()
{
    float x = (aXPos / 65535.0) * uChunkSize;
    float y = (aYPos / 65535.0) * uChunkHeight;
    float z = (aZPos / 65535.0) * uChunkSize;

    vec3 pos = vec3(x, y, z);
    vec4 chunkPos = Positions[gl_BaseInstanceARB];
    vec3 worldPos = pos + chunkPos.xyz - camPosition;

    //block coordinate (stable per chunk/world)
    vec2 blockXZ = floor(vec2(x, z) + vec2(uChunkWorldPos));

    //final transform
    vec3 world = pos + chunkPos.xyz - camPosition;
    gl_Position = camMatrix * vec4(world, 1.0);

    //decode ao and normal
    int packedAO = aAO;
    int aoVal = packedAO & 3;
    int normal = (packedAO >> 2) & 7;

    //lighting decode
    int L = int(aLighting);
    float lightR = ((L >> 0) & 0xF) / 15.0;
    float lightG = ((L >> 4) & 0xF) / 15.0;
    float lightB = ((L >> 8) & 0xF) / 15.0;
    float lightS = ((L >> 12) & 0xF) / 15.0;
    float normalLight = FACE_LIGHT[normal];

    //outputs
    TexCoords = aUV;
    FragPos = world.xyz;
    lightColor = vec3(lightR, lightG, lightB);
    skyLight = lightS;
    Ao = AO_TABLE[clamp(aoVal, 0, 3)];
    faceLight = normalLight;
    TextureID = aTexID;
    FragPosLightSpace = lightSpaceMatrix * vec4(world, 1.0);
    Normal = FACE_NORMALS[clamp(normal, 0, 5)];
}