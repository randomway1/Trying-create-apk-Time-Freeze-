using DG.Tweening;
using UnityEngine;

public class UITransition : MonoBehaviour
{
	[SerializeField]
	private RectTransform _rectTransform;

	[SerializeField]
	private CanvasGroup _canvas;

	[SerializeField]
	private bool _enableOnStartup;

	private float _duration = 1f;

	private float _openDuration = 0.3f;

	public float Duration => _duration;

	private void Start()
	{
		if (_enableOnStartup)
		{
			Open();
		}
	}

	public void Open()
	{
		_canvas.alpha = 1f;
		_canvas.gameObject.SetActive(value: true);
		_rectTransform.localScale = Vector3.zero;
		_rectTransform.DOScale(Vector2.one * 2f, _duration).SetEase(Ease.InQuad).onComplete = () =>
		{
			_canvas.gameObject.SetActive(value: false);
		};
		_canvas.DOFade(0f, _duration).SetEase(Ease.InOutCubic);
	}

	public void Close()
	{
		_canvas.alpha = 1f;
		_canvas.gameObject.SetActive(value: true);
		_rectTransform.localScale = Vector3.one * 2f;
		_rectTransform.DOScale(Vector2.zero, _duration);
	}
}
