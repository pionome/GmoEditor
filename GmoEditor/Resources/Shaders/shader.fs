#version 330

out vec4 finalColor;

in Data
{
	vec3 Normal;
	vec2 UV;
	vec4 Color;
} vtx;

uniform sampler2D diffuse;
uniform vec4 diffuseColor;
uniform int isTextured;
uniform int special;
uniform int onlyTexture;
uniform int ignoreTransparency;
uniform int ignoreLighting;
uniform vec4 ambientColor;

uniform vec2 texOffset;
uniform vec2 texScale;

void main()
{
	if (special != 0)
	{
		finalColor = vec4(0,0,0,1);
		return;
	}
	else if (onlyTexture != 0)
	{
		finalColor = texture2D(diffuse, vtx.UV);
		return;
	}

	vec4 color = vtx.Color;
	if(isTextured != 0)
	{
		color = texture2D(diffuse, vtx.UV * texScale + texOffset);
		color = vec4(color.rgb * vtx.Color.rgb, color.a * vtx.Color.a);
	}
	
	vec4 endcolor = vec4(color.rgb, color.a * diffuseColor.a * ambientColor.a);
	
	if (ignoreTransparency != 0)
		endcolor.a = 1;
	
	if (endcolor.a < .1) discard;
	
	if (ignoreLighting == 0)
		finalColor = vec4((endcolor * clamp((dot(vec3(0, 0, -1), vtx.Normal) + vec4(vec3(1,1,1)-ambientColor.rgb/2, 1)), 0.0, 1.0)).rgb, endcolor.a);
	else
		finalColor = endcolor;
}
