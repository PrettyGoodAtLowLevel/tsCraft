#version 460 core
#extension GL_ARB_shader_draw_parameters : require

layout(location = 0) in vec3 aPos;
layout(location = 1) in vec2 aUV;
layout(location = 2) in int aTexID;

//output variables to frag shader
out vec2 TexCoords;
out vec3 FragPos;
flat out int TextureID;

//positioning and transformations
uniform mat4 camMatrix;

//all textures on GPU
layout(std430, binding = 3) readonly buffer TransformBuffer
{
    mat4 transforms[];
};

void main()
{
	 //calculate screen position
     mat4 model = transforms[gl_BaseInstanceARB];
     vec4 worldPos = model * vec4(aPos, 1.0);  
     gl_Position = camMatrix * worldPos;

     FragPos = worldPos.xyz;
     TexCoords = aUV;
     TextureID = aTexID;
}