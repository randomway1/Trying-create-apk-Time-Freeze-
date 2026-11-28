using System.Collections;
using DG.Tweening;
using UnityEngine;

public class MenuGirlAnimation : MonoBehaviour
{
	private RectTransform _image;

	[SerializeField]
	private float _shift;

	[SerializeField]
	private float _scaleFactor = 1.02f;

	private void Start()
	{
		_image = GetComponent<RectTransform>();
		StartCoroutine(AnimationCoroutine());
	}

	private IEnumerator AnimationCoroutine()
	{
		yield return new WaitForSeconds(_shift);
		while (true)
		{
			float num = 1.2f;
			_image.DOScaleY(_scaleFactor, num);
			_image.DOScaleX(1f / _scaleFactor, num);
			yield return new WaitForSeconds(num);
			float num2 = 2f;
			_image.DOScaleY(1f, num2).SetEase(Ease.InOutCubic);
			_image.DOScaleX(1f, num2);
			yield return new WaitForSeconds(num2);
		}
	}
}
