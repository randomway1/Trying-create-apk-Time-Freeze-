Shader "Shader Graphs/StandardSkin" {
	Properties {
		[NoScaleOffset] Texture2D_77f6a8ec7161412f85015f13d530b4ae ("MainTex", 2D) = "white" {}
		Vector1_e39c78827e9d46d0928451514fccfd74 ("EdgePower", Float) = 1
		Vector1_8399e2c1b2714364bf63e93bfae30b53 ("ShadowPower", Float) = 1
		Vector1_5658e4c746f64cf58780c62b990d97c9 ("Strength", Float) = 1
		Color_d678b4f7a0e7489a86eb65cdd9d5cf46 ("RimColor", Vector) = (1,0.05751375,0,0)
		Vector3_ae71eaafd3d949b2a47197b0bf3f656d ("RimAxis", Vector) = (0.5,1,0,0)
		Vector1_006c76a045834a929a3619787c581ada ("RimAngle", Float) = 90
		Vector1_b60d7124a2394f059d0d9bc6f5324d6f ("AlbedoBrightness", Float) = 1
		[NoScaleOffset] _ShirtMask ("ShirtMask", 2D) = "white" {}
		[NoScaleOffset] _PantsMask ("PantsMask", 2D) = "white" {}
		[NoScaleOffset] _PantiesMask ("PantiesMask", 2D) = "white" {}
		[NoScaleOffset] _ShoeLMask ("ShoeLMask", 2D) = "white" {}
		[NoScaleOffset] _ShoeRMask ("ShoeRMask", 2D) = "white" {}
		[NoScaleOffset] _Accessory ("Accessory", 2D) = "white" {}
		[NoScaleOffset] _Additional ("Additional", 2DArray) = "" {}
		_AdditionalIndex ("AdditionalIndex", Float) = -1
		_Highlight ("Highlight", Float) = 8
		[NoScaleOffset] _HighlightMask ("HighlightMask", 2D) = "white" {}
		[NoScaleOffset] _acc1 ("acc1", 2D) = "white" {}
		[NoScaleOffset] _acc2 ("acc2", 2D) = "white" {}
		[NoScaleOffset] _acc3 ("acc3", 2D) = "white" {}
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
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
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}