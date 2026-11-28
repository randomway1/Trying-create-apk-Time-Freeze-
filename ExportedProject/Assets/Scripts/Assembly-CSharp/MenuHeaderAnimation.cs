using DG.Tweening;
using UnityEngine;

public class MenuHeaderAnimation : MonoBehaviour
{
	[SerializeField]
	private float _delay;

	[SerializeField]
	private float _angle;

	private RectTransform _rectTransform;

	private void Start()
	{
		_rectTransform = GetComponent<RectTransform>();
		_rectTransform.DORotate(new Vector3(0f, 0f, _angle), _delay).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
		_rectTransform.DOScale(new Vector3(1f, 1f, 0f) * 1.04f, _delay).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutElastic, 0.5f);
	}
}
