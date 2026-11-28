using Assets.Scripts.Services;
using Zenject;

public class CursorMenu : Menu
{
	[Inject]
	private FocusHandler _focusHandler;

	public override void Show()
	{
		base.Show();
		CursorManager.FreeCursor();
	}

	public override void Hide()
	{
		base.Hide();
		if (_focusHandler.Focused)
		{
			CursorManager.FreeCursor();
		}
		else
		{
			CursorManager.LockCursor();
		}
	}
}
