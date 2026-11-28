using System.Collections;
using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class Xray : MonoBehaviour
{
	[SerializeField]
	private GameObject _image;

	[SerializeField]
	private Animator _animator;

	[Inject]
	private FocusHandler _focusHandler;

	private static readonly int SexSpeed = Animator.StringToHash("SexSpeed");

	private void Start()
	{
		EventManager.AddListener<InteractedWithGirl, Girl>((Girl _) =>
		{
			ToIdle();
		});
		EventManager.AddListener<SelectedAnimation, Pose>(OnSelected);
	}

	private void OnSelected(Pose pose)
	{
		if (pose.Name == null)
		{
			ToIdle();
		}
		else if (!pose.HasXray)
		{
			ToIdle();
		}
		else
		{
			StartCoroutine(PlayAnimation(pose));
		}
	}

	private void ToIdle()
	{
		_animator.Play("Idle");
	}

	private IEnumerator PlayAnimation(Pose pose)
	{
		yield return new WaitForEndOfFrame();
		float normalizedTime = _focusHandler.CurrentGirl.Animator.GetCurrentAnimatorStateInfo(1).normalizedTime * pose.Thrusts + pose.NormalizedOffset;
		if (pose.AnimType == AnimType.Cyclic)
		{
			if (pose.Force == Force.Light)
			{
				_animator.Play("Light", 0, normalizedTime);
			}
			if (pose.Force == Force.Medium)
			{
				_animator.Play("Medium", 0, normalizedTime);
			}
			if (pose.Force == Force.Hard)
			{
				_animator.Play("Hard", 0, normalizedTime);
			}
		}
		if (pose.AnimType == AnimType.Insert)
		{
			_animator.Play("Insert", 0, normalizedTime);
		}
		if (pose.AnimType == AnimType.Coom)
		{
			_animator.Play("Coom", 0, normalizedTime);
		}
		yield return new WaitForEndOfFrame();
		AnimatorClipInfo animatorClipInfo = _focusHandler.CurrentGirl.Animator.GetCurrentAnimatorClipInfo(1)[0];
		float num = animatorClipInfo.clip.length / pose.Thrusts;
		float value = _animator.GetCurrentAnimatorClipInfo(0)[0].clip.length / num;
		_animator.SetFloat(SexSpeed, value);
	}
}
