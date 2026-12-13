Shader "Shader Graphs/MaskedStandard" {
	Properties {
		_TextureColor ("Color", Vector) = (1,1,1,0)
		[NoScaleOffset] _LightMap ("LightMap", 2D) = "white" {}
		_Offset ("Offset", Float) = 0
		_LightOffset ("LightOffset", Float) = 0.01
		[NoScaleOffset] _Mask ("Mask", 2D) = "white" {}
		[NoScaleOffset] _StandardEffects_8f4ba1a2713346489b2dbf374fe82078_Texture2Ddfdeaee7265549a7bd23481e47dfa3ca_1434973375 ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_55538b93a12c42ae985fbc1dff5a6b89_Texture_1 ("Texture2D", 2D) = "white" {}
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
}