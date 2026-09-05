#version 460 core

layout(location = 0) in vec2 aPosition;
layout(location = 1) in vec2 aTexCoord;
layout(location = 2) in int aTexID;

uniform vec2 uResolution;
out vec2 vTexCoords;
flat out int vTexID;

void main()
{
    vec2 ndc = (aPosition / uResolution) * 2.0 - 1.0;
    ndc.y = -ndc.y;

    gl_Position = vec4(ndc, 0.0, 1.0);

    vTexCoords = aTexCoord;
    vTexID = aTexID;
}