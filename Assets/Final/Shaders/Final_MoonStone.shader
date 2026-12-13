Shader "CG/Final_MoonStone"
{
    Properties
    {
        _BaseMap ("Stone", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Ambient ("Ambient", Range(0, 1)) = 0.05
        _ShadowColor ("Shadow Color", Color) = (0.12, 0.16, 0.3, 1)
        _LightColor ("Light Color", Color) = (0.75, 0.85, 1, 1)
        _LightBoost ("Light Boost", Range(0, 8)) = 3
        _RimColor ("Rim Color", Color) = (0.4, 0.55, 1, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            float4 _BaseMap_ST;
            float4 _BaseColor;
            float _Ambient;
            float4 _ShadowColor;
            float4 _LightColor;
            float _LightBoost;
            float4 _RimColor;
            float _RimPower;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.uv         = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);
                float3 stone = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;

                Light mainLight = GetMainLight();
                float wrap = dot(N, mainLight.direction) * 0.5 + 0.5;
                wrap = wrap * wrap;
                float3 moon = lerp(_ShadowColor.rgb, _LightColor.rgb * mainLight.color * _LightBoost, wrap);
                float3 color = stone * (_Ambient + moon);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light light = GetAdditionalLight(lightIndex, input.positionWS);
                    float h = dot(N, light.direction) * 0.5 + 0.5;
                    color += stone * light.color * light.distanceAttenuation * h * h;
                LIGHT_LOOP_END

                float rim = pow(1 - saturate(dot(N, V)), _RimPower);
                color += _RimColor.rgb * rim * wrap;
                return float4(color, 1);
            }
            ENDHLSL
        }
    }
}