using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

public class SaveManager : IInitializable
{
	public static string Path = Application.persistentDataPath;

	public static SaveData CurrentSaveData;

	public bool Initialized;

	public UnityEvent InitializedEvent = new UnityEvent();

	public void Initialize()
	{
		Debug.unityLogger.filterLogType = LogType.Exception;
		Load();
		Initialized = true;
		InitializedEvent.Invoke();
		Application.quitting += Save;
	}

	public void SubscribeToInitialization(UnityAction action)
	{
		if (Initialized)
		{
			action();
		}
		else
		{
			InitializedEvent.AddListener(action);
		}
	}

	private static void Load()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		if (File.Exists(Path + "/Data.timefreeze"))
		{
			FileStream fileStream = File.Open(Path + "/Data.timefreeze", FileMode.Open);
			CurrentSaveData = binaryFormatter.Deserialize(fileStream) as SaveData;
			fileStream.Close();
			return;
		}
		CurrentSaveData = new SaveData
		{
			HasCamera = false,
			HasWatch = false,
			MusicOn = true,
			SoundsOn = true,
			UnlockedArts = new List<int>()
		};
	}

	public static void Save()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(Path + "/Data.timefreeze", FileMode.OpenOrCreate);
		binaryFormatter.Serialize(fileStream, CurrentSaveData);
		fileStream.Close();
	}
}
