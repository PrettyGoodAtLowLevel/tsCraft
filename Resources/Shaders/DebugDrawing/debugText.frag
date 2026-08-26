#version 460 core
#extension GL_ARB_bindless_texture : require

in vec2 TexCoords;
layout(bindless_sampler) uniform sampler2D tex0;

out vec4 fragColor;


void main()
{
	 fragColor = texture(tex0, TexCoords);
}
