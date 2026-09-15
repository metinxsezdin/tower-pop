Shader "TowerPop/PlanarShadow"
{
    Properties
    {
        _ShadowColor ("Shadow Color", Color) = (0, 0, 0, 0.35)
        _GroundHeight ("Ground Height", Float) = 0.05
        _ShadowDir ("Shadow Direction", Vector) = (-0.5, -1, -0.2, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-1" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };

            float4 _ShadowColor;
            float _GroundHeight;
            float4 _ShadowDir;

            v2f vert (appdata v)
            {
                v2f o;
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                
                float3 lightDir = normalize(_ShadowDir.xyz);
                float h = worldPos.y - _GroundHeight;
                
                if (h > 0 && lightDir.y < -0.001)
                {
                    worldPos.xz -= lightDir.xz * (h / lightDir.y);
                    worldPos.y = _GroundHeight;
                }
                
                o.vertex = mul(UNITY_MATRIX_VP, worldPos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return _ShadowColor;
            }
            ENDCG
        }
    }
}
