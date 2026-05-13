Shader "Unlit/BaseUIShader"
{
    Properties
    {
        [PerRendererData]_MainTex ("Sprite Texture", 2D) = "white" {}   // ★各Imageごとに差し替える
        _Color ("Tint", Color) = (1,1,1,1)                               // ★UIの頂点色/ティント用

        _FlashAmount("Flash Amount", Range(-1, 1)) = 0.0
        _BlendMode("Blend Mode", Float) = 0
        _BlendColor("Blend Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        // ★UIの基本タグ
        Tags { 
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
        }
        LOD 100

        Pass
        {
            // ★UIの基本ステート
            Cull Off
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                float4 color  : COLOR;        // ★頂点カラー受け取り
            };

            struct v2f
            {
                float2 uv     : TEXCOORD0;
                float4 vertex : SV_POSITION;
                fixed4 color  : COLOR;        // ★頂点カラー渡し
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _FlashAmount;
            float _BlendMode;
            float4 _BlendColor;

            // --- blends ---
            float3 OverlayBlend(float3 baseColor, float3 blendColor)
            {
                float3 r;
                [unroll] for (int i = 0; i < 3; i++)
                    r[i] = (baseColor[i] < 0.5) ? (2.0 * baseColor[i] * blendColor[i])
                                                : (1.0 - 2.0 * (1.0 - baseColor[i]) * (1.0 - blendColor[i]));
                return r;
            }
            float3 MultiplyBlend(float3 baseColor, float3 blendColor) { return baseColor * blendColor; }
            float3 AddBlend(float3 baseColor, float3 blendColor) { return saturate(baseColor + blendColor); }

            float3 RGBtoHSV(float3 c)
            {
                float4 K = float4(0., -1./3., 2./3., -1.);
                float4 p = (c.g < c.b) ? float4(c.bg, K.wz) : float4(c.gb, K.xy);
                float4 q = (c.r < p.x) ? float4(p.xyw, c.r) : float4(c.r, p.yzx);
                float d = q.x - min(q.w, q.y);
                float e = 1e-10;
                return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
            }
            float3 HSVtoRGB(float3 hsv)
            {
                float4 K = float4(1., 2./3., 1./3., 3.);
                float3 p = abs(frac(hsv.xxx + K.xyz) * 6. - K.www);
                return hsv.z * lerp(K.xxx, saturate(p - K.xxx), hsv.y);
            }
            float3 HueBlend(float3 baseColor, float3 blendColor)
            {
                float3 baseHSV = RGBtoHSV(baseColor);
                float3 blendHSV = RGBtoHSV(blendColor);
                baseHSV.x = blendHSV.x;
                return HSVtoRGB(baseHSV);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv     = TRANSFORM_TEX(v.uv, _MainTex);
                o.color  = v.color * _Color;  // ★頂点色×ティント
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= i.color; // ★UIの色乗算（アルファも）

                float3 baseColor = col.rgb;
                float3 blendColor = _BlendColor.rgb;
                float mode = _BlendMode;

                if (mode < 0.5)
                {
                    // None
                }
                else if (mode < 1.5)
                {
                    baseColor = OverlayBlend(baseColor, blendColor);
                }
                else if (mode < 2.5)
                {
                    baseColor = MultiplyBlend(baseColor, blendColor);
                }
                else if (mode < 3.5)
                {
                    baseColor = AddBlend(baseColor, blendColor); // ★Addは白で飽和しやすい
                }
                else if (mode < 4.5)
                {
                    baseColor = HueBlend(baseColor, blendColor);
                }
                else
                {
                    // カスタム例は省略
                }

                // フラッシュ（白・黒寄せ）
                if (_FlashAmount > 0.0)
                    baseColor = lerp(baseColor, 1.0.xxx, saturate(_FlashAmount));
                else if (_FlashAmount < 0.0)
                    baseColor = lerp(baseColor, 0.0.xxx, saturate(-_FlashAmount));

                return fixed4(baseColor, col.a);
            }
            ENDCG
        }
    }
}
