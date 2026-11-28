using System.Collections;
using UnityEngine;
using Zenject;

public abstract class GirlReactions : MonoBehaviour
{
	[Inject]
	public TimeManager TimeManager;

	public abstract bool CoomedIn { get; set; }

	public abstract void OnNaked();

	public abstract void OnWrongState();

	public abstract void OnShopLook();

	public IEnumerator WaitForSecondsWithTimeStop(float seconds)
	{
		float t = 0f;
		while (t < 1f)
		{
			if (!TimeManager.TimePaused)
			{
				t += Time.deltaTime / seconds;
			}
			yield return null;
		}
	}
}
