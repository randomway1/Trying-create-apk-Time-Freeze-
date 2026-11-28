using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FullPic : MonoBehaviour
{
	[SerializeField]
	private Image _image;

	[SerializeField]
	private Button _button;

	public void Set(Sprite sprite, string authorName, string url)
	{
		_image.sprite = sprite;
		_button.GetComponentInChildren<TMP_Text>().text = "by: " + authorName;
		_button.onClick.AddListener(() =>
		{
			Application.OpenURL(url);
		});
	}
}
