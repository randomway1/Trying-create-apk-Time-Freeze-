using System;
using UnityEngine.Serialization;

[Serializable]
public struct Pose
{
	public string Name;

	public bool HasXray;

	public float Thrusts;

	public float NormalizedOffset;

	public Force Force;

	[FormerlySerializedAs("_animType")]
	public AnimType AnimType;

	public ClothesStage[] Stages;
}
