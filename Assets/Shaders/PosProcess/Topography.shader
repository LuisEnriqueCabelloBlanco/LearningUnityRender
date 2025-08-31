Shader "PostProcess/Topography"
{
    Properties
    {
        
    }
    SubShader
    {
        Tags { 
            "RenderType" = "Opaque" 
            "RederPipeline" = "UniversalPipeline"    
        }

        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "Topography"
            
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl" // needed to sample scene depth
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            
            float4 _ScanColor;
            float3 _ScanPosition;
            float3 _LookAtVector;
            float _ScanAngle;
            float _ScanRadious;
            float _ScanThickness;
            float _LineFrequency;
            float _EdgeOffset;
                
            #pragma vertex Vert;
            #pragma fragment frag;
            
            TEXTURE2D_X(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);

            bool ScanRestrictions(half d, float3 worldPos){

                float2 lookProjected = _LookAtVector.xz;
                float2 pixeldirection = (worldPos-_ScanPosition).xz;

                float angle = acos(
                    dot(lookProjected,pixeldirection)
                    /(length(lookProjected)*length(pixeldirection))
                    );

                return d<_ScanRadious && 
                (abs(_ScanPosition.y-worldPos.y)<3) &&
                (angle < radians(_ScanAngle/2.0f));
            }

            float4 ConcentricCircles(half d, float3 worldPos)
            {
                bool print = 0;
                
                print = ScanRestrictions(d,worldPos) && (d%(1/_LineFrequency))<_ScanThickness; 

                return half4(_ScanColor.rgb,print*_ScanColor.a);
            }

            half4 frag(Varyings IN): SV_TARGET
            {
                float2 UV = IN.texcoord;

                // Sample the depth from the Camera depth texture.
                #if UNITY_REVERSED_Z
                    real depth = SampleSceneDepth(UV);
                #else
                    // Adjust Z to match NDC for OpenGL ([-1, 1])
                    real depth = lerp(UNITY_NEAR_CLIP_VALUE, 1, SampleSceneDepth(UV));
                #endif

                float3 worldPos = ComputeWorldSpacePosition(UV, depth, UNITY_MATRIX_I_VP);

                half d = distance(_ScanPosition.xz,worldPos.xz);

                half4 edgeGlow = half4(_ScanColor.rgb,smoothstep(_ScanRadious*_EdgeOffset,_ScanRadious+_EdgeOffset,d)*ScanRestrictions(d,worldPos)*_ScanColor.a);

                half4 darkRadious = half4(0,0,0,smoothstep(0,_ScanRadious,d)*ScanRestrictions(d,worldPos));

                half4 circleLines = ConcentricCircles(d , worldPos) * SAMPLE_TEXTURE2D_X(_CameraOpaqueTexture, sampler_CameraOpaqueTexture,UV);

                half4 color = lerp(lerp(darkRadious, circleLines, circleLines.a) ,edgeGlow,edgeGlow.a)/* * SAMPLE_TEXTURE2D_X(_CameraOpaqueTexture, sampler_CameraOpaqueTexture,UV) */;

                return color;
                
            }
            ENDHLSL

        }
    }
}