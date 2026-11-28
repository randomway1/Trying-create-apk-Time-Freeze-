using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

public class CursorGraphic : MonoBehaviour
{
	[Inject]
	private InputProvider _inputProvider;

	[SerializeField]
	private FocusedRaycaster _focusedRaycaster;

	[SerializeField]
	private Sprite[] _sprites;

	[SerializeField]
	private CanvasScaler _canvasScaler;

	private RectTransform _rectTransform;

	private Image _image;

	private Vector2 _absolutePosition;

	private void Start()
	{
		_rectTransform = GetComponent<RectTransform>();
		_image = GetComponent<Image>();
		_focusedRaycaster.HitEvent.AddListener(OnFocusedRaycastHit);
	}

	private void OnFocusedRaycastHit(FocusedInteractable focused)
	{
		if (focused == null)
		{
			_image.sprite = _sprites[0];
		}
		else
		{
			_image.sprite = _sprites[(int)focused.Mode];
		}
	}

	private void Update()
	{
		_absolutePosition = _inputProvider.InputActions.Focused.MousePos.ReadValue<Vector2>();
		_rectTransform.anchoredPosition = _absolutePosition * _canvasScaler.referenceResolution.x / Screen.width;
	}

	public void OnRMB(InputAction.CallbackContext ctx)
	{
		if (ctx.started)
		{
			Hide();
		}
		if (ctx.canceled)
		{
			Show();
		}
	}

	private void Hide()
	{
		_image.enabled = false;
	}

	private void Show()
	{
		_image.enabled = true;
	}
}
