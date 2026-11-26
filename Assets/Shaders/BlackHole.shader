// 블랙홀 면 셰이더 (2026-11-26 사용자 요청: 미술관 포털의 거울을 블랙홀처럼, 빨려 들어가는 느낌으로).
// 거울 면(사각형, UV 0~1)에 그린다. 가운데는 빛도 못 빠져나오는 까만 구멍이고,
// 둘레의 빛 줄기가 소용돌이치며 안쪽으로 빨려 들어간다. 모서리는 어둠으로 사라진다.
//  _Aspect: 면의 가로/세로 비율 (찌그러져 보이지 않게). 거울 면은 약 0.625
//  _PullSpeed: 빨려 들어가는 빠르기, _Twist: 소용돌이가 감기는 정도
//  _GlowColor: 둘레 빛 색, _CoreSize: 가운데 구멍 크기
Shader "LastBullet/BlackHole"
{
    Properties
    {
        _GlowColor ("Glow Color", Color) = (0.55, 0.3, 1, 1)
        _HotColor ("Hot Color", Color) = (1, 0.75, 0.45, 1)
        _Aspect ("Aspect (width/height)", Float) = 0.625
        _CoreSize ("Core Size", Range(0.02, 0.4)) = 0.12
        _PullSpeed ("Pull Speed", Range(0, 3)) = 0.9
        _Twist ("Twist", Range(0, 12)) = 5
        _Brightness ("Brightness", Range(0, 3)) = 1.4
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "BlackHoleUnlit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _GlowColor;
                float4 _HotColor;
                float _Aspect;
                float _CoreSize;
                float _PullSpeed;
                float _Twist;
                float _Brightness;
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

            half4 frag(Varyings input) : SV_Target
            {
                // 가운데가 (0,0), 짧은 쪽 가장자리가 ±1이 되게 (가로세로 비율 보정)
                float2 p = (input.uv - 0.5) * 2.0;
                p.x *= _Aspect;
                p *= 1.6; // 세로 기준 ±1.6 정도로 맞춘다
                float r = length(p);
                float a = atan2(p.y, p.x);

                // 안쪽일수록 빨리 도는 소용돌이: 각도에 (1/r)을 더하고, 시간이 갈수록 안쪽으로 흘러간다
                float t = _Time.y * _PullSpeed;
                float swirl = a + _Twist / (r + 0.35) - t * 2.0;
                float flow = r * 3.0 + t * 1.5; // 바깥 → 안쪽으로 흐르는 줄기 위치
                float arms = Noise(float2(swirl * 2.2, flow)) * 0.65 + Noise(float2(swirl * 5.0, flow * 2.0)) * 0.35;
                arms = smoothstep(0.35, 0.95, arms);

                // 둘레 빛 띠: 가운데 구멍 바로 바깥이 가장 밝고, 멀어질수록 어두워진다
                float ring = exp(-pow((r - _CoreSize * 1.6) * 4.0, 2.0));
                float falloff = saturate(1.0 - r / 1.7);
                float glow = (arms * falloff * 0.9 + ring * 1.2);

                // 구멍: 가운데는 완전히 까맣다
                float hole = smoothstep(_CoreSize * 0.75, _CoreSize * 1.25, r);

                half3 color = lerp(_GlowColor.rgb, _HotColor.rgb, saturate(ring * 1.2 + (1.0 - r) * 0.3)) * glow * _Brightness;
                color *= hole;

                // 모서리는 어둠으로 사라진다
                float2 e = abs(input.uv - 0.5) * 2.0;
                float vignette = 1.0 - smoothstep(0.7, 1.0, max(e.x, e.y));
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
