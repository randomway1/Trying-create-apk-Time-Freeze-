using Assets.Scripts.Utility;
using UnityEngine;

public class AnimatorTriggerInteractable : FocusedInteractable
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private string _trigger;

	[SerializeField]
	private GameObject[] _hidingObjects;

	[SerializeField]
	private string _sound;

	private protected override void Init()
	{
		base.Init();
		EventManager.AddListener<ClothingAdvanced, ClothesType, int>(OnClothesAdvanced);
	}

	private void OnClothesAdvanced(ClothesType arg0, int arg1)
	{
		GameObject[] hidingObjects = _hidingObjects;
		for (int i = 0; i < hidingObjects.Length; i++)
		{
			if (hidingObjects[i].activeSelf)
			{
				base.Collider.enabled = false;
				return;
			}
		}
		base.Collider.enabled = true;
	}

	public override void Interact()
	{
		_animator.SetTrigger(_trigger);
		if (_sound != null)
		{
			_soundManager.PlaySound(_sound);
		}
	}
}
