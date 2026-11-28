using UnityEngine;

public class IgnorePause : MonoBehaviour
{
	private void Start()
	{
		GetComponent<AudioSource>().ignoreListenerPause = true;
	}
}
