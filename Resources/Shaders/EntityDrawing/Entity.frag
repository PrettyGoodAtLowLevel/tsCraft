#version 460 core
#extension GL_ARB_bindless_texture : require

in vec2 TexCoords;
in vec3 FragPos;
in flat int TextureID;
out vec4 FragColor;

uniform vec3 sunDirection;

uniform float fogStart = 5.0;
uniform float fogEnd = 6.0;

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

//all textures on GPU
layout(std430, binding = 2) readonly buffer TextureBuffer
{
	sampler2D textures[];
};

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
    else
    {
        sky = horizonColor * 0.5;
    }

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
    if (texColor.a <= 0.01) discard;
    vec3 litColor = texColor.rgb;

    //fog
    float fogDistance = length(FragPos);
    float fogFactor = smoothstep(fogStart, fogEnd, fogDistance);

    vec3 fColor = GetSkyFogColor(normalize(FragPos));
    litColor = mix(litColor, fColor, fogFactor);

    FragColor = vec4(litColor, texColor.a);
}