Shader "LotoSim/SurfaceLit"
{
    // Superficie PBR con textura y relieve proyectados desde los tres ejes, en metros.
    // No depende de los UV: sirve igual para los FBX y para primitivas estiradas. La textura acompaña al
    // objeto cuando se mueve (palancas, protector). _HighlightColor aclara el objeto con su propio color, sin dibujar contorno.
    Properties
    {
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _BaseMap ("Textura", 2D) = "white" {}
        [NoScaleOffset] _BumpMap ("Relieve", 2D) = "bump" {}
        _BumpScale ("Fuerza del relieve", Range(0, 2)) = 1
        _Meters ("Metros que cubre la textura", Float) = 1
        _Metallic ("Metálico", Range(0, 1)) = 0
        _Smoothness ("Brillo", Range(0, 1)) = 0.4
        // Los modelos traen los cantos marcados en el color de vértice (0 = canto). Sin color de vértice no hay desgaste.
        _Wear ("Desgaste de los cantos", Range(0, 1)) = 0
        _WearColor ("Color debajo de la pintura", Color) = (0.6, 0.62, 0.63, 1)
        _Grime ("Suciedad", Range(0, 1)) = 0.3
        [HideInInspector] _HighlightColor ("Resaltado", Color) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _HighlightColor;
            float _Meters;
            half _BumpScale;
            half _Metallic;
            half _Smoothness;
            half4 _WearColor;
            half _Wear;
            half _Grime;
        CBUFFER_END

        float3 ObjectScale()
        {
            float4x4 m = GetObjectToWorldMatrix();
            return float3(length(m._m00_m10_m20), length(m._m01_m11_m21), length(m._m02_m12_m22));
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half edge : COLOR;
                float3 positionWS : TEXCOORD0;
                float3 meters : TEXCOORD1;   // posición propia del objeto, en metros
                float3 normal : TEXCOORD2;   // normal propia, sin la escala
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 scale = ObjectScale();
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.edge = 1.0 - input.color.r;
                output.meters = input.positionOS.xyz * scale;
                output.normal = input.normalOS / max(scale, 1e-5);
                return output;
            }

            half3 Bump(float2 uv)
            {
                return UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 n = normalize(input.normal);
                float3 w = pow(abs(n), 6.0);
                w /= w.x + w.y + w.z;
                float3 p = input.meters / max(_Meters, 0.01);

                half3 tint = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, p.zy).rgb * w.x
                           + SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, p.xz).rgb * w.y
                           + SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, p.xy).rgb * w.z;

                half3 bx = Bump(p.zy), by = Bump(p.xz), bz = Bump(p.xy);
                float3 nx = float3(bx.xy + n.zy, abs(bx.z) * n.x).zyx;
                float3 ny = float3(by.xy + n.xz, abs(by.z) * n.y).xzy;
                float3 nz = float3(bz.xy + n.xy, abs(bz.z) * n.z);
                float3 bumped = normalize(nx * w.x + ny * w.y + nz * w.z);
                float3 normalWS = normalize(mul((float3x3)GetObjectToWorldMatrix(), bumped / max(ObjectScale(), 1e-5)));

                InputData data = (InputData)0;
                data.positionWS = input.positionWS;
                data.positionCS = input.positionCS;
                data.normalWS = normalWS;
                data.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                data.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                data.bakedGI = SampleSH(normalWS);
                data.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                // Dos muestras más de la misma textura, a otra escala: rompen la repetición y dan manchas y saltaduras.
                half blotch = saturate((SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, (p.xy + p.zz * float2(0.37, 0.61)) * 0.29).g - 0.84) * 6.5);
                half chip = saturate((SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, (p.xy + p.zz * float2(0.71, 0.43)) * 3.1).g - 0.84) * 6.5);
                half worn = input.edge * _Wear * smoothstep(0.3, 0.75, chip * 0.6 + blotch * 0.4 + _Wear * 0.2);
                half dirt = _Grime * (1.0 - blotch);
                surface.albedo = lerp(_BaseColor.rgb * tint * (1.0 - dirt * 0.22), _WearColor.rgb, worn);
                surface.metallic = lerp(_Metallic, max(_Metallic, 0.55), worn);
                // Lo gastado o sucio (más oscuro en la textura) brilla un poco menos.
                surface.smoothness = saturate(_Smoothness - (1.0 - tint.g) * 0.25 - dirt * 0.16);
                surface.normalTS = half3(0, 0, 1);
                surface.occlusion = 1;
                surface.alpha = 1;
                half rim = pow(1.0 - saturate(dot(normalWS, data.viewDirectionWS)), 2.5);
                surface.emission = _HighlightColor.rgb * (surface.albedo * 0.7 + 0.05 + 0.12 * rim);

                return half4(UniversalFragmentPBR(data, surface).rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 lightDirection = normalize(_LightPosition - positionWS);
            #else
                float3 lightDirection = _LightDirection;
            #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirection)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half Frag(Varyings input) : SV_Target { return input.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            // La usa la oclusión ambiental (sombras de contacto).
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target { return half4(normalize(input.normalWS), 0); }
            ENDHLSL
        }
    }
    FallBack Off
}
