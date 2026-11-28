using System;
using UnityEngine;

[Serializable]
public class Stage
{
	public GameObject GO;

	public StageType StageType = StageType.GameObject;

	public string Trigger;

	public Texture2D Texture;

	public Collider Collider;

	public int BlendShape = -1;

	public Mask Mask;

	public void Activate(bool value)
	{
		if (GO != null)
		{
			GO.SetActive(value);
		}
		Collider.enabled = value;
	}
}
