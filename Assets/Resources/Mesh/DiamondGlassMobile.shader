Shader "Custom/CartoonDiamondGlass"
{
	Properties{
		_MainColor("Main Color", Color) = (1,1,1,0.8)
		_CubeMap("Environment Cubemap", Cube) = "white" {}

		_RefractIntensity("Refraction Intensity", Range(0, 1)) = 0.9
		_RefractDistort("Refraction Distortion", Range(0, 0.2)) = 0.05

		_EmissionColor("Emission Color", Color) = (0.8,0.9,1,1)
		_EmissionIntensity("Emission Intensity", Range(0, 20)) = 5.0

		_FresnelPower("Fresnel Power", Range(0, 10)) = 3.5

		_SpecularColor("Specular Color", Color) = (1,1,1,1)
		_SpecularPower("Specular Hardness", Range(0, 100)) = 60
		_SpecularIntensity("Specular Brightness", Range(0, 5)) = 2.0

		_ScatterColor("Scatter Color", Color) = (0.7,0.8,1,1)
		_ScatterIntensity("Scatter Intensity", Range(0, 3)) = 1.2

		_RimColor("Rim Light Color", Color) = (0.8,0.9,1,1)
		_RimPower("Rim Light Power", Range(0, 10)) = 3.0
		_RimIntensity("Rim Light Intensity", Range(0, 10)) = 3.0

		_Saturation("Saturation Boost", Range(1, 3)) = 1.8
		_Brightness("Brightness Boost", Range(1, 3)) = 1.5
	}

	SubShader{
		Tags{
			"Queue"="Transparent"
			"RenderType"="Transparent"
			"IgnoreProjector"="True"
		}

		Cull Back

		// Pass 1：仅写深度（无颜色），用于挡住 UI（Screen Space - Camera）
		Pass{
			ZWrite On
			ZTest LEqual
			ColorMask 0
			// 不需要混合
			CGPROGRAM
			#pragma vertex vertDepth
			#pragma fragment fragDepth
			#include "UnityCG.cginc"

			struct appdata_depth { float4 vertex: POSITION; };
			struct v2f_depth { float4 pos: SV_POSITION; };

			v2f_depth vertDepth(appdata_depth v){
				v2f_depth o;
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}

			fixed4 fragDepth(v2f_depth i): SV_Target { return 0; }
			ENDCG
		}

		// Pass 2：原优化版着色（透明渲染）
		Pass{
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			// 用 Equal 可避免边缘渗漏；如需更宽容可改回 LEqual
			ZTest LEqual

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			#include "Lighting.cginc"

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				half3 worldNormal : TEXCOORD0;
				half3 worldViewDir : TEXCOORD1;
				half3 worldPos : TEXCOORD2;
			};

			fixed4 _MainColor;
			samplerCUBE _CubeMap;

			half _RefractIntensity;
			half _RefractDistort;

			fixed4 _EmissionColor;
			half _EmissionIntensity;

			half _FresnelPower;

			fixed4 _SpecularColor;
			half _SpecularPower;
			half _SpecularIntensity;

			fixed4 _ScatterColor;
			half _ScatterIntensity;

			fixed4 _RimColor;
			half _RimPower;
			half _RimIntensity;

			half _Saturation;
			half _Brightness;

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.worldViewDir = UnityWorldSpaceViewDir(o.worldPos);
				return o;
			}

			inline half3 applySaturation(half3 color, half saturation) {
				const half3 lumaCoeff = half3(0.2126h, 0.7152h, 0.0722h);
				half luminance = dot(color, lumaCoeff);
				return lerp(half3(luminance,luminance,luminance), color, saturation);
			}

			inline half3 applyBrightness(half3 color, half brightness) {
				return color * brightness;
			}

			fixed4 frag(v2f i) : SV_Target {
				half3 N = normalize(i.worldNormal);
				half3 V = normalize(i.worldViewDir);
				half3 L = normalize(_WorldSpaceLightPos0.xyz);

				half NdotV = saturate(dot(N, V));
				half invNdotV = 1.0h - NdotV;

				half fresnel = pow(invNdotV, _FresnelPower);
				half rimTerm = pow(invNdotV, _RimPower);
				half3 rimColor = _RimColor.rgb * rimTerm * _RimIntensity;

				half3 refractDir = refract(-V, N, _RefractDistort);
				fixed4 refractColor = texCUBE(_CubeMap, refractDir);

				half3 H = normalize(V + L);
				half NdotH = saturate(dot(N, H));
				half specular = pow(NdotH, _SpecularPower) * _SpecularIntensity;
				half3 specularColor = _SpecularColor.rgb * specular * _LightColor0.rgb;

				half backTerm = saturate(dot(-V, N));
				half backTerm2 = backTerm * backTerm;
				half scatter = backTerm2 * backTerm * _ScatterIntensity;
				half3 scatterColor = _ScatterColor.rgb * scatter;

				fixed4 color = _MainColor;
				half refractLerp = _RefractIntensity * (0.7h + 0.3h * fresnel);
				color.rgb = lerp(color.rgb, refractColor.rgb, refractLerp);

				color.rgb += _EmissionColor.rgb * fresnel * _EmissionIntensity;
				color.rgb += scatterColor + specularColor + rimColor;

				color.a = _MainColor.a * (0.3h + 0.7h * fresnel);

				color.rgb = pow(color.rgb, 1.5h);
				color.rgb = applySaturation(color.rgb, _Saturation);
				color.rgb = applyBrightness(color.rgb, _Brightness);

				return color;
			}
			ENDCG
		}
	}

	FallBack "Mobile/Transparent/VertexColor"
}