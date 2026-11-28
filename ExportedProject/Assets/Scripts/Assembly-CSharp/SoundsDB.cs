using System;
using UnityEngine;

[CreateAssetMenu(menuName = "SoundsDB", fileName = "SoundsDB", order = 0)]
public class SoundsDB : ScriptableObject
{
	[Serializable]
	public class SoundPair
	{
		public string Name;

		public AudioClip Sound;

		public float Volume = 1f;
	}

	[Serializable]
	public class MultipleSoundPair
	{
		public string Name;

		public AudioClip[] Sounds;

		public float Volume = 1f;
	}

	public SoundPair[] Sounds;

	public MultipleSoundPair[] RandomizedSounds;
}
