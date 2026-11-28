using Assets.Scripts.Utility;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class HintManager : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private float _delayPerSymbol = 0.2f;

	private TMP_Text _text;

	private Tween _tween;

	private void Start()
	{
		_text = _canvasGroup.GetComponent<TMP_Text>();
		EventManager.AddListener<ShowHint, string>(ShowHint);
		Invoke("LateStart", 0.5f);
	}

	private void LateStart()
	{
		if (!SaveManager.CurrentSaveData.ShowedInitialHint)
		{
			EventManager.Trigger<ShowHint, string>("WASD - move \nSpace - jump \nE - interact");
			SaveManager.CurrentSaveData.ShowedInitialHint = true;
		}
	}

	private void ShowHint(string hint)
	{
		if (_tween != null)
		{
			_tween.Kill();
		}
		_text.text = hint;
		_canvasGroup.alpha = 0f;
		Sequence s = DOTween.Sequence();
		s.Append(_canvasGroup.DOFade(1f, 0.5f));
		s.AppendInterval((float)hint.Length * _delayPerSymbol);
		s.Append(_canvasGroup.DOFade(0f, 0.7f));
	}
}
