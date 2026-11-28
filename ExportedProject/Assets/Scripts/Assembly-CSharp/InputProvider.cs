public class InputProvider
{
	private InputActions _inputActions;

	public InputActions InputActions => GetInputActions();

	private InputActions GetInputActions()
	{
		if (_inputActions == null)
		{
			_inputActions = new InputActions();
			_inputActions.Enable();
		}
		return _inputActions;
	}
}
