using UnityEngine;

[CreateAssetMenu]
public class Mask : ScriptableObject
{
	public ClothesType Type;

	public string ShaderName;

	public Texture2D MaskTex;
}
