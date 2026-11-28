using UnityEngine;

[CreateAssetMenu]
public class PoseType : ScriptableObject
{
	public string Name;

	public Pose[] Poses;

	public Pose[] Extra;

	public bool HasInitial;

	public string Initial;
}
