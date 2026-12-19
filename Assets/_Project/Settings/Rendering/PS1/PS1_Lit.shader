// Jam/PS1_Lit — ofisin tek materyal tipi (ART_DIRECTION §3.4).
// Vertex snapping (ekran uzayı ızgarası, şiddet ayarlı) · Point filtreli doku · vertex başına ışık (Gouraud)
// · 4×4 Bayer dithering + renk seviyesi kısma · URP sis. Işık döngüsü Forward yolunu kullanır
// (Jam > Setup > 14 renderer'ı Forward'a alır; Forward+ ek ışıkları vertex'te vermez).
Shader "Jam/PS1_Lit"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)
        _EmissionMap ("Emission Map", 2D) = "white" {}
        [Toggle] _Unlit ("Unlit (ışıktan etkilenmez)", Float) = 0
        [Toggle] _WorldUV ("World UV (kutu eşleme)", Float) = 0
        _WorldTiling ("World UV Tiling (1/m)", Float) = 0.5
        _SnapStrength ("Vertex Snap Strength", Range(0, 1)) = 1
        _SnapGrid ("Snap Grid (x, y)", Vector) = (160, 90, 0, 0)
        _DitherStrength ("Dither Strength", Range(0, 1)) = 0.6
        _ColorLevels ("Color Levels", Float) = 32
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        _FogAmount ("Fog Amount (1 = sahne sisi tam)", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _EmissionColor;
            float4 _EmissionMap_ST;
            half _Unlit;
            half _WorldUV;
            float _WorldTiling;
            half _SnapStrength;
            float4 _SnapGrid;
            half _DitherStrength;
            half _ColorLevels;
            half _Cull;
            half _FogAmount;
        CBUFFER_END

        // Klip uzayında NDC'yi _SnapGrid ızgarasına yuvarlar (PS1'in tamsayı vertex titremesi).
        float4 PS1Snap(float4 positionCS)
        {
            if (positionCS.w <= 0.0) return positionCS;
            float2 halfGrid = max(_SnapGrid.xy, 1.0) * 0.5;
            float2 ndc = positionCS.xy / positionCS.w;
            float2 snapped = round(ndc * halfGrid) / halfGrid;
            positionCS.xy = lerp(ndc, snapped, _SnapStrength) * positionCS.w;
            return positionCS;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            TEXTURE2D(_EmissionMap);
            SAMPLER(sampler_point_repeat);

            static const float Bayer4[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 lighting : TEXCOORD1;
                half fogFactor : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            half3 VertexLight(float3 positionWS, half3 normalWS)
            {
                half3 color = SampleSH(normalWS);
                Light mainLight = GetMainLight();
                color += mainLight.color * mainLight.distanceAttenuation * saturate(dot(normalWS, mainLight.direction));
            #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX)
                uint count = GetAdditionalLightsCount();
                for (uint i = 0u; i < count; i++)
                {
                    Light light = GetAdditionalLight(i, positionWS);
                    color += light.color * light.distanceAttenuation * saturate(dot(normalWS, light.direction));
                }
            #endif
                return color;
            }

            float2 BoxUV(float3 positionWS, half3 normalWS)
            {
                half3 n = abs(normalWS);
                float2 uv = n.y > max(n.x, n.z) ? positionWS.xz : (n.x > n.z ? positionWS.zy : positionWS.xy);
                return uv * _WorldTiling + _BaseMap_ST.zw;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                half3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float4 positionCS = TransformWorldToHClip(positionWS);

                output.positionCS = PS1Snap(positionCS);
                output.uv = _WorldUV > 0.5 ? BoxUV(positionWS, normalWS) : TRANSFORM_TEX(input.uv, _BaseMap);
                output.lighting = _Unlit > 0.5 ? half3(1, 1, 1) : VertexLight(positionWS, normalWS);
                output.fogFactor = ComputeFogFactor(positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_point_repeat, input.uv) * _BaseColor;
                half3 emission = _EmissionColor.rgb * SAMPLE_TEXTURE2D(_EmissionMap, sampler_point_repeat, input.uv).rgb;
                half3 color = albedo.rgb * input.lighting + emission;
                color = lerp(color, MixFog(color, input.fogFactor), _FogAmount);

                uint2 pixel = (uint2)input.positionCS.xy & 3u;
                half threshold = (Bayer4[pixel.y * 4u + pixel.x] + 0.5h) / 16.0h - 0.5h;
                half levels = max(_ColorLevels, 2.0h) - 1.0h;
                color = max(floor(color * levels + 0.5h + threshold * _DitherStrength) / levels, 0.0h);
                return half4(color, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing

            struct DepthAttributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 DepthVert(DepthAttributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return PS1Snap(TransformObjectToHClip(input.positionOS.xyz));
            }

            half DepthFrag() : SV_Target { return 0; }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
