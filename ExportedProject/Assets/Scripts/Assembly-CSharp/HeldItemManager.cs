using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class HeldItemManager : MonoBehaviour
{
	[SerializeField]
	private GameObject[] _held;

	[SerializeField]
	private DildoPickup[] _pickups;

	[SerializeField]
	private Transform _throwRoot;

	[Inject]
	private PlayerInfo _playerInfo;

	private Dildo _previous;

	private void Start()
	{
		if (_playerInfo.HeldItem != Dildo.None)
		{
			_held[(int)_playerInfo.HeldItem].SetActive(value: true);
		}
		EventManager.AddListener<InteractedWithGirl, Girl>(OnInteraction);
		EventManager.AddListener<StoppedGirlInteraction, Girl>(OnInteractionEnd);
	}

	private void OnInteractionEnd(Girl arg0)
	{
		Dildo heldItem = _playerInfo.HeldItem;
		if (heldItem != Dildo.None)
		{
			_held[(int)heldItem].SetActive(value: true);
		}
	}

	private void OnInteraction(Girl arg0)
	{
		HideAll();
	}

	public void GetItem(Dildo item)
	{
		_previous = _playerInfo.HeldItem;
		_playerInfo.HeldItem = item;
		HideAll();
		if (item != Dildo.None)
		{
			_held[(int)item].SetActive(value: true);
		}
		ThrowPrevious();
	}

	private void ThrowPrevious()
	{
		if (_previous != Dildo.None)
		{
			ThrowItem(_previous);
		}
	}

	private void ThrowItem(Dildo thrown)
	{
		_pickups[(int)thrown].gameObject.SetActive(value: true);
		_pickups[(int)thrown].transform.position = _throwRoot.position;
		_pickups[(int)thrown].transform.rotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
		_pickups[(int)thrown].SetRigidbodyLive();
		_pickups[(int)thrown].ApplyForce(_throwRoot.forward * 5f);
	}

	public void Throw(InputAction.CallbackContext ctx)
	{
		if (ctx.performed)
		{
			ThrowCurrentItem();
		}
	}

	private void ThrowCurrentItem()
	{
		if (_playerInfo.HeldItem != Dildo.None)
		{
			HideAll();
			ThrowItem(_playerInfo.HeldItem);
			_playerInfo.HeldItem = Dildo.None;
		}
	}

	private void HideAll()
	{
		GameObject[] held = _held;
		for (int i = 0; i < held.Length; i++)
		{
			held[i].SetActive(value: false);
		}
	}
}
