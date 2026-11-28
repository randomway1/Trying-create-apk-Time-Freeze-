using UnityEngine;

public class URLButton : MonoBehaviour
{
	public void OpenURL(string url)
	{
		Application.OpenURL(url);
	}
}
