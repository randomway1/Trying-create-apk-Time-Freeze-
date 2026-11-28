using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Raycaster : MonoBehaviour
{
	[SerializeField]
	private Camera _camera;

	[SerializeField]
	private float _distance = 5f;

	[SerializeField]
	private Interactable _currentInteractable;

	private Highlightable _currentHighlightable;

	public UnityEvent<Interactable> NewInteractable;

	public bool Active { get; private set; } = true;

	public void Disable()
	{
		Active = false;
		if (_currentHighlightable != null)
		{
			_currentHighlightable.UnHighlight();
		}
		_currentHighlightable = null;
		_currentInteractable = null;
	}

	public void Enable()
	{
		Active = true;
	}

	private void Update()
	{
		if (!Active)
		{
			return;
		}
		if (Physics.Raycast(_camera.ViewportPointToRay(new Vector3(0.5f, 0.5f)), out var hitInfo, _distance))
		{
			if (hitInfo.collider != null && hitInfo.collider.TryGetComponent<Interactable>(out var component))
			{
				_currentInteractable = component;
				NewInteractable.Invoke(component);
			}
			else
			{
				_currentInteractable = null;
				NewInteractable.Invoke(null);
			}
			HandleHighlightable(hitInfo);
		}
		else
		{
			_currentInteractable = null;
			NewInteractable.Invoke(null);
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
		if (ctx.performed && _currentInteractable != null && _currentInteractable.Active)
		{
			_currentInteractable.Interact();
		}
	}
}
