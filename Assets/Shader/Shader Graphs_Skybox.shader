Shader "Shader Graphs/Skybox" {
	Properties {
		[NoScaleOffset] _MainTex ("MainTexture", 2D) = "white" {}
		_Tiling ("Tiling", Float) = 1
		_Offset ("Offset", Float) = 0
		[NoScaleOffset] _StandardEffects_afc297b77e6449f7b8ea25f8b7c345f6_Texture2D58317a7a9786471a9e27e2d56ac2567c_4143127236 ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _StandardEffects_afc297b77e6449f7b8ea25f8b7c345f6_Texture2Ddfdeaee7265549a7bd23481e47dfa3ca_1434973375 ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_55538b93a12c42ae985fbc1dff5a6b89_Texture_1 ("Texture2D", 2D) = "white" {}
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy);
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
}