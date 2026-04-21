// CompressionFX shader - Foster HLSL version
// Original: 2DxFX/Standard/CompressionFX by VETASOFT 2017

cbuffer UniformBlock : register(b0, space1)
{
    float4x4 Matrix;
};

cbuffer FragmentUniformBlock : register(b0, space3)
{
    float Distortion;  // Range(0,1)
    float Alpha;       // Range(0,1)
    float4 Time;        // Time value for animation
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

// Random number generator with 2D seed
float rng2(float2 seed, float4 time)
{
    return frac(sin(dot(seed * floor(50.0 + (time + 0.1) * 12.0), float2(127.1, 311.7))) * 43758.5453123);
}

// Random number generator with 1D seed
float rng(float seed, float4 time)
{
    return rng2(float2(seed, 1.0), time);
}

float4 fragment_main(VsOutput input) : SV_Target0
{
    float2 uv = input.TexCoord;
    
    // Create block patterns for noise
    float2 blockS = floor(uv * float2(24.0, 19.0)) * 4.0;
    float2 blockL = floor(uv * float2(38.0, 14.0)) * 4.0;
    
    // Generate line noise effect
    float lineNoise = pow(rng2(blockS, Time), 3.0) * Distortion * pow(rng2(blockL, Time), 3.0);
    
    // Sample texture with horizontal offset based on line noise
    float2 offsetUV = uv + float2(lineNoise * 0.02 * rng(2.0, Time), 0.0);
    float4 color = Texture.Sample(Sampler, offsetUV);
    
    // Apply vertex color
    color *= input.Color;
    
    // Apply alpha
    color.a = color.a * (1.0 - Alpha);
    
    // return col;
    return 
        input.Type.x * color * input.Color +
        input.Type.y * color.a * input.Color +
        input.Type.z * input.Color;
}

