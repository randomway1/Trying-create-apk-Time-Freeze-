using UnityEngine;

[CreateAssetMenu]
public class Obstruction : ScriptableObject
{
	public ClothesType Obstructing;

	public ClothesType Obstructed;

	[Space]
	public int ObstructingStage;

	public int ObstructedStage;

	[Space]
	public string ObstructingAccessoryName;

	public string ObstructedAccessoryName;
}
