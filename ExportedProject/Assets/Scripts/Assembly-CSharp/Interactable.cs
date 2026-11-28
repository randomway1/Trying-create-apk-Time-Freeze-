using UnityEngine;
using Zenject;

public abstract class Interactable : MonoBehaviour
{
	[Inject]
	protected SoundManager _soundManager;

	public bool Active { get; set; }

	public abstract void Interact();
}
