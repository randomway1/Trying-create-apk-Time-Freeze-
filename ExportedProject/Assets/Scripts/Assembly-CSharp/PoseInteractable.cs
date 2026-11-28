using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class PoseInteractable : FocusedInteractable
{
	[SerializeField]
	private PoseType _poseType;

	[Inject]
	private FocusHandler _focusHandler;

	public override void Interact()
	{
		Transform transform = _focusHandler.CurrentGirl.transform;
		transform.position = base.transform.position;
		transform.rotation = base.transform.rotation;
		_focusHandler.Focus(transform);
		EventManager.Trigger<PoseChanged, PoseType>(_poseType);
	}
}
