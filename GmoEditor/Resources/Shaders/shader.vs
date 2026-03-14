#version 330
layout(location = 0) in vec3 Position;
layout(location = 1) in vec3 Normal;
layout(location = 2) in vec2 UV;
layout(location = 3) in vec4 Color;
layout(location = 4) in vec4 Rigging1;
layout(location = 5) in vec4 Rigging2;

out Data
{
  vec3 Normal;
  vec2 UV;
  vec4 Color;
} vtx;

uniform mat4 projection;
uniform mat4 view;

uniform mat4 parentMatrix;

uniform int hasRigging;
uniform mat4 boneMatrices[8];
uniform mat4 inverseBindMatrices[8];

void main()
{
	vec4 animatedPosition = vec4(0.0);
	vec4 animatedNormal = vec4(0.0);
	if (hasRigging == 1)
	{
		if (Rigging1.x > 0.0)
		{
			animatedPosition += (boneMatrices[0] * inverseBindMatrices[0] * vec4(Position, 1.0)) * Rigging1.x;
			animatedNormal += (boneMatrices[0] * inverseBindMatrices[0] * vec4(Normal, 0.0)) * Rigging1.x;
		}
		if (Rigging1.y > 0.0)
		{
			animatedPosition += (boneMatrices[1] * inverseBindMatrices[1] * vec4(Position, 1.0)) * Rigging1.y;
			animatedNormal += (boneMatrices[1] * inverseBindMatrices[1] * vec4(Normal, 0.0)) * Rigging1.y;
		}
		if (Rigging1.z > 0.0)
		{
			animatedPosition += (boneMatrices[2] * inverseBindMatrices[2] * vec4(Position, 1.0)) * Rigging1.z;
			animatedNormal += (boneMatrices[2] * inverseBindMatrices[2] * vec4(Normal, 0.0)) * Rigging1.z;
		}
		if (Rigging1.w > 0.0)
		{
			animatedPosition += (boneMatrices[3] * inverseBindMatrices[3] * vec4(Position, 1.0)) * Rigging1.w;
			animatedNormal += (boneMatrices[3] * inverseBindMatrices[3] * vec4(Normal, 0.0)) * Rigging1.w;
		}
		if (Rigging2.x > 0.0)
		{
			animatedPosition += (boneMatrices[4] * inverseBindMatrices[4] * vec4(Position, 1.0)) * Rigging2.x;
			animatedNormal += (boneMatrices[4] * inverseBindMatrices[4] * vec4(Normal, 0.0)) * Rigging2.x;
		}
		if (Rigging2.y > 0.0)
		{
			animatedPosition += (boneMatrices[5] * inverseBindMatrices[5] * vec4(Position, 1.0)) * Rigging2.y;
			animatedNormal += (boneMatrices[5] * inverseBindMatrices[5] * vec4(Normal, 0.0)) * Rigging2.y;
		}
		if (Rigging2.z > 0.0)
		{
			animatedPosition += (boneMatrices[6] * inverseBindMatrices[6] * vec4(Position, 1.0)) * Rigging2.z;
			animatedNormal += (boneMatrices[6] * inverseBindMatrices[6] * vec4(Normal, 0.0)) * Rigging2.z;
		}
		if (Rigging2.w > 0.0)
		{
			animatedPosition += (boneMatrices[7] * inverseBindMatrices[7] * vec4(Position, 1.0)) * Rigging2.w;
			animatedNormal += (boneMatrices[7] * inverseBindMatrices[7] * vec4(Normal, 0.0)) * Rigging2.w;
		}
		animatedNormal = projection * view * animatedNormal;
	}
	else
	{
		animatedPosition = parentMatrix * vec4(Position, 1.0);
		mat3 normalMatrix = transpose(inverse(mat3(projection * view * parentMatrix)));
		animatedNormal = vec4(normalize(normalMatrix * Normal), 0.0);
	}

    vtx.Normal = animatedNormal.xyz;
	vtx.UV = UV;
	vtx.Color = Color;
	gl_Position = projection * view * animatedPosition;
}
