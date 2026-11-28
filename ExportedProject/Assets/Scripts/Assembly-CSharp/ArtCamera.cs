using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class ArtCamera : MonoBehaviour
{
	[SerializeField]
	private GameObject _overlay;

	[SerializeField]
	private Animator _cameraAnimator;

	[SerializeField]
	private CanvasGroup _group;

	[SerializeField]
	private Material _photo;

	[SerializeField]
	private ArtViewChecker _artView;

	[SerializeField]
	private Menu _artMenu;

	[SerializeField]
	private FullPic _artImage;

	[Inject]
	private PauseManager _pauseManager;

	[Inject]
	private SoundManager _soundManager;

	private bool _delayReady;

	private static readonly int TakeOut = Animator.StringToHash("TakeOut");

	private static readonly int Texture2D1 = Shader.PropertyToID("_Texture2D");

	private SaveData _saveData => SaveManager.CurrentSaveData;

	public void OnShoot(InputAction.CallbackContext ctx)
	{
		if (!_pauseManager.Paused && _saveData.HasCamera)
		{
			if (ctx.started)
			{
				_cameraAnimator.gameObject.SetActive(value: true);
				_cameraAnimator.SetBool(TakeOut, value: true);
			}
			if (ctx.canceled)
			{
				_cameraAnimator.SetBool(TakeOut, value: false);
				_overlay.gameObject.SetActive(value: false);
				_delayReady = false;
			}
			if (ctx.performed)
			{
				_cameraAnimator.gameObject.SetActive(value: false);
				_delayReady = true;
				_overlay.gameObject.SetActive(value: true);
				_soundManager.PlaySound("Focus");
			}
		}
	}

	public void OnLMB(InputAction.CallbackContext ctx)
	{
		if (ctx.performed && _delayReady)
		{
			_soundManager.PlaySound("Photo");
			_soundManager.PlaySoundDelayed("Print", 0.5f);
			_cameraAnimator.gameObject.SetActive(value: true);
			_cameraAnimator.Play("AfterPhoto");
			if (_artView.CurrentView == -1)
			{
				StartCoroutine(CaptureCoroutine());
			}
			else
			{
				StartCoroutine(ArtCoroutine(_artView.GetCurrentView()));
			}
			_overlay.gameObject.SetActive(value: false);
			_delayReady = false;
		}
	}

	private IEnumerator CaptureCoroutine()
	{
		yield return new WaitForEndOfFrame();
		Texture2D value = ScreenCapture.CaptureScreenshotAsTexture();
		_photo.SetTexture(Texture2D1, value);
		AnimateShot();
	}

	private IEnumerator ArtCoroutine(WorldArtView view)
	{
		if (!SaveManager.CurrentSaveData.UnlockedArts.Contains(_artView.CurrentView))
		{
			SaveManager.CurrentSaveData.UnlockedArts.Add(_artView.CurrentView);
		}
		_photo.SetTexture(Texture2D1, _artView.Sprite.texture);
		AnimateShot();
		yield return new WaitForSeconds(1.5f);
		_artImage.Set(view.Sprite, view.Author, view.AuthorURL);
		Debug.Log(_artView.CurrentView);
		_artMenu.Show();
	}

	private void AnimateShot()
	{
		_group.alpha = 1f;
		_group.DOFade(0f, 0.5f);
	}
}
