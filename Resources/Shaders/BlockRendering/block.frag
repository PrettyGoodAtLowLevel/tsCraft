#version 460 core
#extension GL_ARB_bindless_texture : require

//inputs
in vec2 TexCoords;
in vec3 FragPos;
in vec3 lightColor;
in float skyLight;
in float Ao;
in float faceLight;
in vec4 FragPosLightSpace;
in vec3 Normal;

//texture id coming from vertex shader
flat in uint TextureID;

//output fragment color
out vec4 FragColor;

//all textures on GPU
layout(std430, binding = 0) readonly buffer TextureBuffer
{
	sampler2D textures[];
};

//uniforms
uniform vec3 cameraPos;
uniform vec3 skyColor;
uniform vec3 sunDirection;

uniform float fogStart = 100.0;
uniform float fogEnd = 110.0;

//sky colors
uniform vec3 zenithColor;
uniform vec3 midSkyColor;
uniform vec3 horizonColor;

//horizon haze
uniform vec3 horizonHazeColor;
uniform float horizonHazeStrength;

uniform vec3 sunColor;
uniform float sunAngularSize;

uniform float sunIntensity;
uniform float sunGlowIntensity;
uniform float sunGlowFalloff;

uniform vec3 sunScatterColor;
uniform float sunScatterIntensity;
uniform float sunScatterFalloff;

//blends sky and fog
vec3 GetSkyFogColor(vec3 dir)
{
    dir = normalize(dir);

    vec3 sky;

    //sky gradient
    if (dir.y > 0.5)
    {
        float t = (dir.y - 0.5) * 2.0;
        sky = mix(midSkyColor, zenithColor, t);
    }
    else if (dir.y > 0.0)
    { 
        float t = dir.y * 2.0;
        sky = mix(horizonColor, midSkyColor, t);
    }
    else { sky = horizonColor * 0.5; }

    //horizon haze
    float horizon = pow(1.0 - abs(dir.y), 8.0);
    sky += horizonHazeColor * horizon * horizonHazeStrength;

    //sun direction
    float sunDot = max(dot(dir, -normalize(sunDirection)), 0.0);

    //scattering
    float scatter = pow(sunDot, sunScatterFalloff);
    sky += sunScatterColor * scatter * sunScatterIntensity;

    //glow
    float glow = pow(sunDot, sunGlowFalloff);
    sky += sunColor * glow * sunGlowIntensity;

    //don't allow fog itself to create HDR bloom.
    return min(sky, vec3(1.0));
}

void main()
{
    vec4 texColor = texture(textures[TextureID], TexCoords);

    if(texColor.a < 0.1) discard;

    //lighting
    vec3 skyLighting = pow(skyLight,2.0) * skyColor;
    vec3 blockLighting = pow(lightColor, vec3(2.0)) * 2.0;
    vec3 lightFinal = max(blockLighting, skyLighting);

    //face lighting
    lightFinal *= faceLight;

    //ambient
    vec3 ambient = vec3(0.02);
    vec3 litColor = texColor.rgb * (lightFinal + ambient);

    //AO
    litColor *= Ao;

    //fog
    float fogDistance = length(FragPos);
    float fogFactor = smoothstep(fogStart, fogEnd, fogDistance);

    vec3 fColor = GetSkyFogColor(normalize(FragPos));
    litColor = mix(litColor, fColor, fogFactor);

    FragColor = vec4(litColor, texColor.a);
}