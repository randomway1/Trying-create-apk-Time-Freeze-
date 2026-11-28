using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
	public bool HasWatch = true;

	public bool HasCamera = true;

	public bool SoundsOn = true;

	public bool MusicOn = true;

	public bool ShowedInitialHint;

	public bool ShowedCashierHint;

	public List<int> UnlockedArts = new List<int>();
}
