using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Zenject;

public class FocusedRaycaster : MonoBehaviour
{
	[SerializeField]
	private Camera _camera;

	[SerializeField]
	private LayerMask _layerMask;

	[Inject]
	private InputProvider _inputProvider;

	private FocusedInteractable _currentInteractable;

	private Highlightable _currentHighlightable;

	public UnityEvent<FocusedInteractable> HitEvent;

	public bool Active { get; set; }

	private void Update()
	{
		if (!Active)
		{
			return;
		}
		Vector2 vector = _inputProvider.InputActions.Focused.MousePos.ReadValue<Vector2>();
		if (Physics.Raycast(_camera.ScreenPointToRay(vector), out var hitInfo, 10f, _layerMask))
		{
			if (hitInfo.collider != null && hitInfo.collider.TryGetComponent<FocusedInteractable>(out var component))
			{
				if (_currentInteractable != component)
				{
					_currentInteractable = component;
					HitEvent.Invoke(component);
				}
			}
			else if (_currentInteractable != null)
			{
				_currentInteractable = null;
				HitEvent.Invoke(null);
			}
			HandleHighlightable(hitInfo);
		}
		else
		{
			if (_currentInteractable != null)
			{
				_currentInteractable = null;
				HitEvent.Invoke(null);
			}
			if (_currentHighlightable != null)
			{
				_currentHighlightable.UnHighlight();
				_currentHighlightable = null;
			}
		}
	}

	private void HandleHighlightable(RaycastHit hit)
	{
		if (hit.collider != null && hit.collider.TryGetComponent<Highlightable>(out var component))
		{
			if (component != _currentHighlightable)
			{
				if (_currentHighlightable != null)
				{
					_currentHighlightable.UnHighlight();
				}
				_currentHighlightable = component;
				if (!_currentHighlightable.Highlighted)
				{
					if (_currentHighlightable.Active)
					{
						_currentHighlightable.Highlight();
						return;
					}
					_currentHighlightable.UnHighlight();
					_currentHighlightable = null;
				}
			}
			else if (_currentHighlightable != null && !_currentHighlightable.Active)
			{
				_currentHighlightable.UnHighlight();
				_currentHighlightable = null;
			}
		}
		else if (_currentHighlightable != null)
		{
			_currentHighlightable.UnHighlight();
			_currentHighlightable = null;
		}
	}

	public void InteractWithCurrent(InputAction.CallbackContext ctx)
	{
		if (ctx.performed && !(_currentInteractable == null))
		{
			_currentInteractable.Interact();
		}
	}
}
