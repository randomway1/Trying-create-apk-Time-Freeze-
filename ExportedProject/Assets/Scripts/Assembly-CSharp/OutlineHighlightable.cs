using Assets.Scripts.Utility;
using UnityEngine;

public class OutlineHighlightable : Highlightable
{
	[SerializeField]
	private Outline _outline;

	private Color _previousColor;

	private void Start()
	{
		EventManager.AddListener<TimePaused>(() =>
		{
			base.Active = true;
		});
		EventManager.AddListener<TimeUnpaused>(() =>
		{
			base.Active = false;
		});
		_previousColor = _outline.OutlineColor;
	}

	public override void Highlight()
	{
		_previousColor = _outline.OutlineColor;
		_outline.OutlineColor = Color.yellow;
		base.Highlighted = true;
	}

	public override void UnHighlight()
	{
		_outline.OutlineColor = _previousColor;
		base.Highlighted = false;
	}
}
