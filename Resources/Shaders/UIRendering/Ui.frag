#version 460 core
#extension GL_ARB_bindless_texture : enable

out vec4 FragColor;

in vec2 vTexCoords;
flat in int vTexID;

layout(std430, binding = 5) readonly buffer TextureBuffer
{
	sampler2D textures[];
};

void main()
{
	vec4 color = texture(textures[vTexID], vTexCoords);
	if (color.a < 0.1) discard; 

    FragColor = color;
}
