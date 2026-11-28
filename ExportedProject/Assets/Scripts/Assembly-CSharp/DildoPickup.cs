using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class DildoPickup : Pickup
{
	public Dildo Type;

	[Inject]
	private HeldItemManager _itemManager;

	[Inject]
	private PlayerInfo _playerInfo;

	private Rigidbody _rigidbody;

	private float _lastLive;

	private float _delay = 2f;

	private float _lastHeld;

	private float _despawnDelay = 60f;

	private Vector3 _initialPosition;

	private Quaternion _initialRotation;

	private void Start()
	{
		base.Active = true;
		_rigidbody = GetComponent<Rigidbody>();
		if (_playerInfo.HeldItem == Type)
		{
			base.gameObject.SetActive(value: false);
		}
		_initialPosition = base.transform.position;
		_initialRotation = base.transform.rotation;
	}

	private void FixedUpdate()
	{
		if (!_rigidbody.isKinematic)
		{
			if (_rigidbody.velocity.magnitude < 0.1f && _lastLive - Time.time > _delay)
			{
				_rigidbody.isKinematic = true;
			}
			if (base.gameObject.activeSelf && Time.time - _lastLive > _despawnDelay)
			{
				_rigidbody.isKinematic = true;
				base.transform.position = _initialPosition;
				base.transform.rotation = _initialRotation;
			}
		}
	}

	public override void PickupAction()
	{
		_itemManager.GetItem(Type);
		EventManager.Trigger<ChangedHeldItem, Dildo>(Type);
		if (!SaveManager.CurrentSaveData.ShowedCashierHint)
		{
			EventManager.Trigger<ShowHint, string>("Q - throw away\n\n<size=28>Hmm...\nI like that cashier girl!..");
			SaveManager.CurrentSaveData.ShowedCashierHint = true;
		}
	}

	public void SetRigidbodyLive()
	{
		_rigidbody.isKinematic = false;
		_lastLive = Time.time;
	}

	public void ApplyForce(Vector3 force)
	{
		_rigidbody.AddForce(force, ForceMode.Impulse);
	}
}
