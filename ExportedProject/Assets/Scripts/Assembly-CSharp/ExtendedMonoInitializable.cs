using UnityEngine;
using UnityEngine.Events;

public abstract class ExtendedMonoInitializable : MonoBehaviour
{
	[HideInInspector]
	public UnityEvent InitializedEvent = new UnityEvent();

	public bool Initialized { get; private set; }

	public void ExecuteAfterInitialization(UnityAction action)
	{
		if (Initialized)
		{
			action();
		}
		else
		{
			InitializedEvent.AddListener(LocalAction);
		}
		void LocalAction()
		{
			InitializedEvent.RemoveListener(LocalAction);
			action();
		}
	}

	protected void SetInitialized()
	{
		Initialized = true;
		InitializedEvent.Invoke();
	}
}
