using Assets.Scripts.Utility;
using UnityEngine;

public class CameraPickup : Pickup
{
	[SerializeField]
	private GameObject _handModel;

	private SaveData _saveData => SaveManager.CurrentSaveData;

	private void Start()
	{
		_handModel.SetActive(_saveData.HasCamera);
		base.Active = !_saveData.HasCamera;
		if (_saveData.HasCamera)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public override void PickupAction()
	{
		_handModel.SetActive(value: true);
		_saveData.HasCamera = true;
		EventManager.Trigger<ShowHint, string>("L Shift (hold) - focus camera \nLMB - take photo");
	}
}
