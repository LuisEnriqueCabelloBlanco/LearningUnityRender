Shader "Custom/NormalsToTexture"
{
    Properties
    {
    }
    SubShader
    {
        Tags 
        { 
            "RenderType"="Opaque" 
            "RenderPipeline" = "UniversalPipeline"
        }
        LOD 100
        Blend One Zero
        Pass
        {
            Name "MRT"
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                
            };
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float3 normal : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }

            struct FragOut
            {
                half4 normal : SV_Target0;
                half4 depth :SV_Target1;
                
            };

            FragOut frag (Varyings i)
            {
                half z = i.vertex.z;
                z = z;

                half3 WSNormal = NormalizeNormalPerPixel(i.normal);

                FragOut output;
                output.normal = half4(WSNormal,z);
                output.depth = half4(z,z,z,1);
                return output;
            }

            ENDHLSL
        }
    }
}
