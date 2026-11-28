using UnityEngine;

public class OutlineHighlightableUnpaused : Highlightable
{
	[SerializeField]
	private Outline _outline;

	private Color _previousColor;

	private void Start()
	{
		_previousColor = _outline.OutlineColor;
		base.Active = true;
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
