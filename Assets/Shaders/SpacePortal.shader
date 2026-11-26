// 우주 면 셰이더 (2026-11-26 사용자 요청: 포털 거울을 블랙홀 말고 우주로).
// 거울 면(사각형, UV 0~1)에 그린다. 깊고 어두운 우주에 보랏빛·푸른빛 성운이 천천히 흐르고,
// 별들이 가운데에서 바깥으로 퍼지며 다가온다 (우주로 날아 들어가는 느낌). 모서리는 어둠으로 사라진다.
//  _Aspect: 면의 가로/세로 비율 (찌그러져 보이지 않게). 거울 면은 약 0.625
//  _Speed: 별이 다가오는 빠르기, _StarAmount: 별이 많은 정도(0~1)
//  _NebulaA / _NebulaB: 성운의 두 가지 색, _Brightness: 전체 밝기
Shader "LastBullet/SpacePortal"
{
    Properties
    {
        _NebulaA ("Nebula Color A", Color) = (0.42, 0.16, 0.85, 1)
        _NebulaB ("Nebula Color B", Color) = (0.08, 0.42, 0.95, 1)
        _Aspect ("Aspect (width/height)", Float) = 0.625
        _Speed ("Star Speed", Range(0, 3)) = 0.8
        _StarAmount ("Star Amount", Range(0.2, 1)) = 0.75
        _Brightness ("Brightness", Range(0, 3)) = 1.2
        _Saturation ("Saturation (0 = black and white)", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "SpaceUnlit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _NebulaA;
                float4 _NebulaB;
                float _Aspect;
                float _Speed;
                float _StarAmount;
                float _Brightness;
                float _Saturation;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x),
                            lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y);
            }

            // 구름 모양 잡음 (여러 크기를 겹친다)
            float Fbm(float2 p)
            {
                float v = 0.0;
                float a = 0.5;
                [unroll]
                for (int i = 0; i < 4; i++)
                {
                    v += Noise(p) * a;
                    p = p * 2.03 + float2(17.1, 9.7);
                    a *= 0.5;
                }
                return v;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 가운데가 (0,0), 세로 가장자리가 ±1이 되게 (가로세로 비율 보정)
                float2 p = (input.uv - 0.5) * 2.0;
                p.x *= _Aspect;
                float t = _Time.y;

                // 바탕: 아주 어두운 남색
                float3 color = float3(0.004, 0.006, 0.02);

                // 성운: 두 겹의 구름이 서로 다른 쪽으로 천천히 흐른다
                float2 drift = float2(t * 0.02, -t * 0.013);
                float cloudA = Fbm(p * 1.3 + drift);
                float cloudB = Fbm(p * 1.9 - drift * 1.4 + 5.3);
                float shapeA = smoothstep(0.38, 0.85, cloudA);
                float shapeB = smoothstep(0.42, 0.88, cloudB);
                color += _NebulaA.rgb * shapeA * 0.55;
                color += _NebulaB.rgb * shapeB * 0.45;
                // 두 성운이 겹치는 곳은 분홍빛이 살짝 돈다
                color += float3(0.5, 0.15, 0.35) * shapeA * shapeB * 0.35;

                // 별: 네 겹이 시간차를 두고 가운데에서 바깥으로 퍼지며 다가온다
                float3 stars = 0.0;
                [unroll]
                for (int i = 0; i < 4; i++)
                {
                    float depth = frac(i * 0.25 + t * _Speed * 0.1); // 0(멀리) → 1(가까이)
                    float scale = lerp(16.0, 3.5, depth);
                    float2 q = p * scale + float2(i * 17.3, i * 5.9);
                    float2 cell = floor(q);
                    float2 f = frac(q) - 0.5;
                    float h = Hash(cell);
                    float2 offset = (float2(Hash(cell + 7.1), Hash(cell + 3.3)) - 0.5) * 0.6;
                    float d = length(f - offset);
                    float radius = 0.05 + 0.07 * Hash(cell + 11.7);
                    float star = smoothstep(radius, 0.0, d);
                    star *= step(1.0 - _StarAmount * 0.35, h);              // 일부 칸에만 별이 있다
                    float fade = smoothstep(0.0, 0.2, depth) * smoothstep(1.0, 0.75, depth);
                    float twinkle = 0.75 + 0.25 * sin(t * (2.0 + h * 5.0) + h * 40.0);
                    float3 tint = lerp(float3(0.75, 0.85, 1.0), float3(1.0, 0.92, 0.75), Hash(cell + 21.3));
                    stars += tint * star * fade * twinkle * (0.5 + depth * 0.9);
                }
                color += stars;

                // 가운데는 먼 곳의 은은한 빛 (깊이감)
                float r = length(p);
                color += float3(0.25, 0.2, 0.5) * exp(-r * r * 5.0) * 0.18;

                color *= _Brightness;

                // 흑백: 밝기만 남기고 색을 뺀다 (_Saturation 0 = 완전 흑백, 1 = 원래 색)
                float gray = dot(color, float3(0.299, 0.587, 0.114));
                color = lerp(gray.xxx, color, _Saturation);

                // 모서리는 어둠으로 사라진다
                float2 e = abs(input.uv - 0.5) * 2.0;
                float vignette = 1.0 - smoothstep(0.75, 1.0, max(e.x, e.y));
                color *= vignette;
                return half4(color, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings vert(Attributes input) { Varyings o; o.positionCS = TransformObjectToHClip(input.positionOS.xyz); return o; }
            half4 frag(Varyings input) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
