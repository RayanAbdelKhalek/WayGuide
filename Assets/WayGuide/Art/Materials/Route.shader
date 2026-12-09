Shader "WayGuide/Route"
{
    Properties { _RouteColor("Route color", Color) = (0.05,0.4,0.9,1) _Style("Style", Float) = 0 _PatternLength("Pattern length", Float) = 1.3 _Speed("Direction speed", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            CBUFFER_START(UnityPerMaterial)
            half4 _RouteColor; float _Style, _PatternLength, _Speed;
            CBUFFER_END
            Varyings vert(Attributes input) { Varyings o; o.positionCS = TransformObjectToHClip(input.positionOS.xyz); o.uv = input.uv; return o; }
            half4 frag(Varyings input) : SV_Target
            {
                float phase = frac((input.uv.x - _Time.y * _Speed) / max(.1, _PatternLength));
                if (_Style > .5 && _Style < 1.5) clip(.65 - phase);
                if (_Style > 1.5)
                {
                    float side = abs(input.uv.y - .5) * 2;
                    float halfWidth = phase < .48 ? .28 : (1 - phase) / .52;
                    clip(min(halfWidth - side, .94 - phase));
                }
                return _RouteColor;
            }
            ENDHLSL
        }
    }
}
