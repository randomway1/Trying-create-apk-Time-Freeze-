using UnityEngine;
using Zenject;

public abstract class FocusedInteractable : MonoBehaviour
{
	[Inject]
	protected SoundManager _soundManager;

	public InteractionMode Mode;

	[HideInInspector]
	public ClothesManager ClothesManager;

	public bool Active { get; set; }

	public Collider Collider { get; private set; }

	public abstract void Interact();

	private void Start()
	{
		Init();
	}

	private protected virtual void Init()
	{
		Collider = GetComponent<Collider>();
		ClothesManager = GetComponentInParent<ClothesManager>();
	}
}
