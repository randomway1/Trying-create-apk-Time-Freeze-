using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class PoseManager : MonoBehaviour
{
	[SerializeField]
	private FocusedRaycaster _focusedRaycaster;

	[SerializeField]
	private Material _poseModeMaterial;

	[Inject]
	private FocusHandler _focusHandler;

	[Inject]
	private UIButtonsManager _ui;

	private PoseInteractable[] _poseInteractables;

	private bool _selecting;

	private void Start()
	{
		EventManager.AddListener<PoseChanged, PoseType>((PoseType _) =>
		{
			EndPoseSelect();
		});
		_poseInteractables = Object.FindObjectsOfType<PoseInteractable>();
		DisableInteractables();
	}

	private void DisableInteractables()
	{
		PoseInteractable[] poseInteractables = _poseInteractables;
		for (int i = 0; i < poseInteractables.Length; i++)
		{
			poseInteractables[i].gameObject.SetActive(value: false);
		}
	}

	private void EnableInteractables()
	{
		PoseInteractable[] poseInteractables = _poseInteractables;
		for (int i = 0; i < poseInteractables.Length; i++)
		{
			poseInteractables[i].gameObject.SetActive(value: true);
		}
	}

	public void TogglePoseSelect()
	{
		if (_focusHandler.CurrentGirl.CanChangePose)
		{
			if (_selecting)
			{
				EndPoseSelect();
			}
			else
			{
				BeginPoseSelect();
			}
		}
	}

	public void BeginPoseSelect()
	{
		EnableInteractables();
		_focusHandler.CurrentGirl.SetMaterial(_poseModeMaterial);
		_focusHandler.CurrentGirl.DisableColliders();
		_selecting = true;
		_ui.DisableAll();
		_ui.EnablePose();
	}

	public void EndPoseSelect()
	{
		DisableInteractables();
		_focusHandler.CurrentGirl.RevertMaterial();
		_focusHandler.CurrentGirl.CollidersToPrev();
		_selecting = false;
		_ui.AllToPrevious();
	}
}
