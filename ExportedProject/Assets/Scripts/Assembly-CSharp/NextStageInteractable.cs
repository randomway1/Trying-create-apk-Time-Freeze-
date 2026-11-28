using UnityEngine;

public class NextStageInteractable : FocusedInteractable
{
	[SerializeField]
	private ClothesType _type;

	[SerializeField]
	private bool _hide = true;

	[SerializeField]
	private string AccessoryName;

	public override void Interact()
	{
		if (_type == ClothesType.Accessory)
		{
			ClothesManager.NextStageAccessory(AccessoryName);
		}
		else
		{
			ClothesManager.NextStage(_type);
		}
	}
}
