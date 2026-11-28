using UnityEngine;

public class PosePreviewHighlightable : Highlightable
{
	[SerializeField]
	private GameObject _preview;

	private void Start()
	{
		base.Active = true;
		_preview.SetActive(value: false);
	}

	public override void Highlight()
	{
		_preview.SetActive(value: true);
	}

	public override void UnHighlight()
	{
		_preview.SetActive(value: false);
	}
}
