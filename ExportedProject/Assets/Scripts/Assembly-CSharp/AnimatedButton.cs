using Assets.Scripts.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AnimatedButton : MonoBehaviour
{
	public UnityAction OnClickAction;

	public int PicIndex = -1;

	private Tween _current;

	private RectTransform _rectTransform;

	private void Start()
	{
		_rectTransform = GetComponent<RectTransform>();
	}

	public void OnHover()
	{
		_current.Kill();
		_current = _rectTransform.DOScale(Vector3.one * 1.2f, 0.2f).SetEase(Ease.InCubic).SetEase(Ease.OutBounce);
	}

	public void OnHoverEnd()
	{
		_current.Kill();
		_current = _rectTransform.DOScale(Vector3.one, 0.1f).SetEase(Ease.InOutQuad);
	}

	public void OnClick()
	{
		_current.Kill();
		_current = _rectTransform.DOScale(Vector3.one, 0.03f).SetEase(Ease.InOutQuad);
		OnClickAction?.Invoke();
		EventManager.Trigger<ButtonPressed, Button>(null);
	}
}
