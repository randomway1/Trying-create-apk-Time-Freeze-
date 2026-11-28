using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using Zenject;

public class CursorMovementMenuVisibility : MonoBehaviour
{
	[SerializeField]
	private float _delay = 1f;

	private CanvasGroup _canvasGroup;

	[Inject]
	private InputProvider _inputProvider;

	private InputActions _controls;

	private TweenerCore<float, float, FloatOptions> _tween;

	private float _lastFired;

	private void Start()
	{
		_controls = _inputProvider.InputActions;
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void Update()
	{
		if (_controls.Player.MouseDelta.ReadValue<Vector2>().magnitude > 1f)
		{
			if (_tween != null)
			{
				_tween.Kill();
			}
			_tween = _canvasGroup.DOFade(1f, 0.1f);
			_lastFired = Time.time;
		}
		else if (Time.time - _lastFired > _delay)
		{
			if (_tween != null)
			{
				_tween.Kill();
			}
			_tween = _canvasGroup.DOFade(0f, 1f);
		}
	}
}
