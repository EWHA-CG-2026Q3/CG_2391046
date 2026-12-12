Shader "CG/Final_HanjiLantern"
{
    Properties
    {
        _BaseMap ("Paper", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Ambient ("Ambient", Range(0, 1)) = 0.1
        _SpecularColor ("Specular Color", Color) = (0.25, 0.2, 0.15, 1)
        _Shininess ("Shininess", Range(1, 256)) = 16
        _Transmission ("Transmission", Range(0, 2)) = 1.2
        _TransmissionColor ("Transmission Color", Color) = (1, 0.67, 0.35, 1)
        [HDR] _GlowColor ("Glow Color", Color) = (1.5, 0.9, 0.4, 1)
        _GlowPower ("Glow Power", Range(0.5, 8)) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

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
            float4 _SpecularColor;
            float _Shininess;
            float _Transmission;
            float4 _TransmissionColor;
            float4 _GlowColor;
            float _GlowPower;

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

            float3 Shade(float3 L, float3 lightColor, float3 N, float3 V, float3 paper)
            {
                float diffuse = max(0, dot(N, L));
                float back = max(0, dot(-N, L)) * _Transmission;
                float3 H = normalize(L + V);
                float specular = pow(max(0, dot(N, H)), _Shininess);
                return lightColor * (paper * diffuse + paper * _TransmissionColor.rgb * back + _SpecularColor.rgb * specular);
            }

            float4 frag(Varyings input, bool isFront : SV_IsFrontFace) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                N = isFront ? N : -N;
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);
                float3 paper = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;

                Light mainLight = GetMainLight();
                float3 color = paper * _Ambient;
                color += Shade(mainLight.direction, mainLight.color, N, V, paper);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light light = GetAdditionalLight(lightIndex, input.positionWS);
                    color += Shade(light.direction, light.color * light.distanceAttenuation, N, V, paper);
                LIGHT_LOOP_END

                float glow = pow(max(0, dot(N, V)), _GlowPower);
                color += paper * _GlowColor.rgb * glow;
                return float4(color, 1);
            }
            ENDHLSL
        }
    }
}