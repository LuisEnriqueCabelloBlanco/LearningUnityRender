Shader "CustomShaders/SpinTexture"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _SpinPoint ("RotationPoint",Vector)=(0.5,0.5,0,0)
        _RotationCenter("Center",Vector)=(0.5,0.5,0,0)
        _RotationSpeed("Speed",Float)=1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _SpinPoint;
            float4 _RotationCenter;
            float _RotationSpeed;

            v2f vert (appdata v)
            {
                v2f o;

                float val = length(v.vertex);

                float4 aux = float4(v.vertex.x , v.vertex.y+(val*val*0.05) , v.vertex.z , v.vertex.w);


                o.vertex = UnityObjectToClipPos(aux);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);


                float x= _SpinPoint.x-o.uv.x;
                float y= _SpinPoint.y-o.uv.y;

                float cs =cos(_Time.y*_RotationSpeed);
                float sn =sin(_Time.y*_RotationSpeed);

                o.uv.x = _RotationCenter+cs*x-sn*y;
                o.uv.y = _RotationCenter+cs*y+sn*x;

                float3 baseWorldPos = unity_ObjectToWorld._m03_m13_m23;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                if(col.a ==0){
                    discard;
                    }
                return col;
            }
            ENDCG
        }
    }
}
