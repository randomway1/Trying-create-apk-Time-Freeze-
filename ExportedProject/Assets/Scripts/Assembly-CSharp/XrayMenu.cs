using UnityEngine;
using UnityEngine.UI;

public class XrayMenu : Menu
{
	[SerializeField]
	private Image _image;

	public override void Show()
	{
		_image.enabled = true;
		_active = true;
	}

	public override void Hide()
	{
		_image.enabled = false;
		_active = false;
	}
}
