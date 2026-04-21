// NoiseAnimated shader - Foster HLSL version
// Original: 2DxFX/Standard/NoiseAnimated by VETASOFT 2017

// Vertex shader uniform buffer (slot 0) - set by Batcher
cbuffer VertexUniformBlock : register(b0, space1)
{
    float4x4 Matrix;
};

// Fragment shader uniform buffer (slot 0) - set by effect system
// Note: Must use space1 or space3 for uniform buffers!
cbuffer FragmentUniformBlock : register(b0, space3)
{
    float Distortion;  // Range(0,1)
    float Alpha;       // Range(0,1)
    float Time;        // Time value for animation
    float _Padding;    // Padding for 16-byte alignment
};

Texture2D Texture : register(t0, space2);
SamplerState Sampler : register(s0, space2);

struct VsInput
{
    float2 Position : TEXCOORD0;
    float2 TexCoord : TEXCOORD1;
    float4 Color : TEXCOORD2;
    float4 Type : TEXCOORD3;
};

struct VsOutput
{
    float2 TexCoord : TEXCOORD0;
    float4 Color : TEXCOORD1;
    float4 Type : TEXCOORD3;
    float4 Position : SV_Position;
};

VsOutput vertex_main(VsInput input)
{
    VsOutput output;
    output.TexCoord = input.TexCoord;
    output.Color = input.Color;
    output.Type = input.Type;
    output.Position = mul(Matrix, float4(input.Position, 0.0, 1.0));
    return output;
}

// Random function
float rand(float2 co, float time)
{
    return frac(sin(dot(co.xy, float2(12.9898, 78.233))) * 43758.5453 * (time + 1.0));
}

float4 fragment_main(VsOutput input) : SV_Target0
{
    // Sample the texture
    float4 tex = Texture.Sample(Sampler, input.TexCoord);
    
    // If pixel is transparent, return transparent output without noise processing
    if (tex.a <= 0.0)
    {
        return float4(0.0, 0.0, 0.0, 0.0);
    }
    
    // Generate animated noise
    float noise = rand(input.TexCoord, Time);
    
    // Blend between original texture and noise based on distortion
    float4 result = lerp(tex, float4(noise, noise, noise, noise), Distortion);
    
    // Apply alpha
    result.a = tex.a * (1.0 - Alpha);
    
    // // Apply vertex color
    // return result * input.Color;

    // Apply vertex color and mode (similar to Batcher shader)
    return result * input.Color * input.Type.r + // Multiply mode
           result.a * input.Color * input.Type.g + // Wash mode  
           input.Color * input.Type.b;             // Fill mode
}
