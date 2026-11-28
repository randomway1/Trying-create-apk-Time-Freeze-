using UnityEngine;

public class Menu : MonoBehaviour
{
	private protected bool _active;

	public virtual void Show()
	{
		base.gameObject.SetActive(value: true);
		_active = true;
	}

	public virtual void Hide()
	{
		base.gameObject.SetActive(value: false);
		_active = false;
	}

	public void Toggle()
	{
		if (_active)
		{
			Hide();
		}
		else
		{
			Show();
		}
	}
}
