Shader "Custom/Sprite_AlphaOutline_Fixed"
{
    Properties
    {
        _MainTex("Sprite Texture", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        _OutlineColor("Outline Color", Color) = (0,0,0,1)
        _OutlineThickness("Outline Thickness (px)", Range(0,16)) = 2
        _EdgeThreshold("Alpha Threshold", Range(0,1)) = 0.1
        _SampleCount("Sample Count (cheap->expensive)", Range(4,24)) = 12
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        Lighting Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize; // x = 1/width, y = 1/height
            float4 _Color;
            float4 _OutlineColor;
            float _OutlineThickness; // in pixels (approx)
            float _EdgeThreshold;
            int _SampleCount;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // cheap normalized circle sample directions (symmetric)
            float2 dirFromIndex(int idx, int n)
            {
                float a = 6.28318530718 * (idx / (float)n);
                return float2(cos(a), sin(a));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // sample center
                fixed4 centerCol = tex2D(_MainTex, i.uv) * _Color;
                float centerA = centerCol.a;

                // compute sample radius in UV (approx) from pixel thickness
                float2 pixelUV = _MainTex_TexelSize.xy; // (1/w,1/h)
                // adapt thickness in UV units: thickness(px) * texelSize
                // we take max of x and y to keep roughly circular in UV space
                float maxTexel = max(pixelUV.x, pixelUV.y);
                float uvRadius = _OutlineThickness * maxTexel;

                // sample around in N directions (and optional rings)
                float maxA = 0.0;
                int N = _SampleCount;
                for (int s = 0; s < N; ++s)
                {
                    float2 d = dirFromIndex(s, N) * uvRadius;
                    float a = tex2D(_MainTex, i.uv + d).a;
                    maxA = max(maxA, a);
                }
                // optionally sample a middle ring (half radius) to smooth small outlines
                for (int s = 0; s < N/2; ++s)
                {
                    float2 d = dirFromIndex(s, N/2) * (uvRadius * 0.5);
                    float a = tex2D(_MainTex, i.uv + d).a;
                    maxA = max(maxA, a);
                }

                // outline exists where neighbors have alpha but center does not (or less)
                float outlineMask = saturate((maxA - centerA) / max(0.001, _EdgeThreshold));
                // soften outline with smoothstep for nicer edges
                outlineMask = smoothstep(0.0, 1.0, outlineMask);

                // final color: if center is opaque show texture, else show outline color * outlineMask
                fixed4 outCol;
                outCol.rgb = lerp(_OutlineColor.rgb, centerCol.rgb, centerA);
                // alpha: keep texture alpha where present; otherwise outlineMask * outline alpha
                outCol.a = max(centerA, outlineMask * _OutlineColor.a);

                // multiply by overall tint alpha
                outCol *= 1.0;

                return outCol;
            }
            ENDCG
        }
    }
}
