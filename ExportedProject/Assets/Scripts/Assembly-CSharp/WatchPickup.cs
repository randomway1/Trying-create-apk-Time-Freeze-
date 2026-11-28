using Assets.Scripts.Utility;
using UnityEngine;

public class WatchPickup : Pickup
{
	[SerializeField]
	private GameObject _handModel;

	private void Start()
	{
		_handModel.SetActive(SaveManager.CurrentSaveData.HasWatch);
		base.Active = !SaveManager.CurrentSaveData.HasWatch;
		if (SaveManager.CurrentSaveData.HasWatch)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public override void PickupAction()
	{
		_handModel.SetActive(value: true);
		SaveManager.CurrentSaveData.HasWatch = true;
		EventManager.Trigger<ShowHint, string>("RMB (hold) - freeze / unfreeze time");
	}
}
