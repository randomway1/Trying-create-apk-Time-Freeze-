using Assets.Scripts.Utility;

public abstract class Pickup : Interactable
{
	public override void Interact()
	{
		base.gameObject.SetActive(value: false);
		EventManager.Trigger<PickedUp, Pickup>(this);
		PickupAction();
	}

	public abstract void PickupAction();
}
