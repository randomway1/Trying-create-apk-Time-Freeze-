using Assets.Scripts.Utility;
using UnityEngine;

public abstract class Highlightable : MonoBehaviour
{
	public bool Active { get; set; }

	public bool Highlighted { get; protected set; }

	private void Start()
	{
		EventManager.AddListener<TimePaused>(() =>
		{
			Active = true;
		});
		EventManager.AddListener<TimeUnpaused>(() =>
		{
			Active = false;
		});
	}

	public abstract void Highlight();

	public abstract void UnHighlight();
}
