using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class EventAudio : MonoBehaviour
{
	[Inject]
	private SoundManager _soundManager;

	private void Start()
	{
		EventManager.AddListener<InteractedWithGirl, Girl>((Girl g) =>
		{
			_soundManager.PlaySound("Interact");
		});
		EventManager.AddListener<ClothingAdvanced, ClothesType, int>((ClothesType c1, int c2) =>
		{
			_soundManager.PlayRandomSound("Clothes");
		});
		EventManager.AddListener<ButtonPressed, Button>((Button b) =>
		{
			_soundManager.PlaySound("UIClick");
		});
		EventManager.AddListener<PickedUp, Pickup>((Pickup p) =>
		{
			_soundManager.PlaySound("PickUp");
		});
	}
}
