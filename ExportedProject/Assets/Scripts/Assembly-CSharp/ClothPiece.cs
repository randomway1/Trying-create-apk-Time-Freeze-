using System;
using UnityEngine;

[Serializable]
public class ClothPiece
{
	public ClothesType Type;

	public int CurrentStage;

	public Stage[] Stages;

	public string AccessoryName;

	[HideInInspector]
	public bool TakenOff;
}
