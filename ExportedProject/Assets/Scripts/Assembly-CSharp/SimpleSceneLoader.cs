using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleSceneLoader
{
	public float Progress;

	public AsyncOperation LoadSceneAsync(string scene)
	{
		return SceneManager.LoadSceneAsync(scene);
	}
}
