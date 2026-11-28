using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;

public class ButtonAudio : MonoBehaviour
{
	private void Start()
	{
		Button button = GetComponent<Button>();
		button.onClick.AddListener(() =>
		{
			EventManager.Trigger<ButtonPressed, Button>(button);
		});
	}
}
