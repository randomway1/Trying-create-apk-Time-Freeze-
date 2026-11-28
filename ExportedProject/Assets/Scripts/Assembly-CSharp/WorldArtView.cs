using UnityEngine;

[CreateAssetMenu]
public class WorldArtView : ScriptableObject
{
	public int Location = -1;

	public GirlType GirlType;

	public ArtViewClothesState[] WearedClothes;

	public int[] WearedAccessories;

	public string State;

	public bool CoomedIn;

	public Sprite Sprite;

	public Sprite Preview;

	public bool Focused;

	public int SexAnimation;

	public string Pose;

	public bool IsExtra;

	public string Author;

	public string AuthorURL;
}
