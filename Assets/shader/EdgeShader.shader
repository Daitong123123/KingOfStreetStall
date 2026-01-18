Shader "Custom/ToolOutlineShader"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (0,1,0,1) // 绿色轮廓
        _OutlineThickness ("Outline Thickness", Range(0, 0.1)) = 0.02
        _AlphaCutoff ("Alpha Cutoff", Range(0, 1)) = 0.1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "Sprite"="1"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        // 第一步：渲染轮廓（只渲染边缘）
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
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
            float4 _OutlineColor;
            float _OutlineThickness;
            float _AlphaCutoff;

            v2f vert (appdata_t v)
            {
                v2f o;
                // 扩大顶点实现轮廓（仅边缘）
                float4 offset = float4(normalize(v.vertex.xy) * _OutlineThickness, 0, 0);
                o.vertex = UnityObjectToClipPos(v.vertex + offset);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 只渲染原Sprite的透明边缘（实现轮廓效果）
                fixed4 col = tex2D(_MainTex, i.uv);
                if (col.a < _AlphaCutoff)
                {
                    return _OutlineColor; // 透明区域渲染绿色轮廓
                }
                else
                {
                    discard; // 不透明区域不渲染，只留边缘
                }
            }
            ENDCG
        }
    }
}