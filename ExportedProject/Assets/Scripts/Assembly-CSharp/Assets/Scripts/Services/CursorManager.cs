using UnityEngine;

namespace Assets.Scripts.Services
{
	public class CursorManager
	{
		public static bool IsLocked { get; private set; }

		public static void LockCursor()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			IsLocked = true;
		}

		public static void FreeCursor()
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			IsLocked = false;
		}
	}
}
