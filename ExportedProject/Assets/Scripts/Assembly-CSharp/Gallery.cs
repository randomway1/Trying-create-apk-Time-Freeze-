using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class Gallery : MonoBehaviour
{
	[SerializeField]
	private List<AnimatedButton> _buttons;

	[SerializeField]
	private Menu _pic;

	[SerializeField]
	private FullPic _bigImage;

	[Inject]
	private ArtworksDB _artworksDB;

	[Inject]
	private SaveManager _saveManager;

	private int _current = -1;

	private void Start()
	{
		_saveManager.SubscribeToInitialization(Init);
	}

	private void Init()
	{
		for (int i = 0; i < _artworksDB.Views.Count; i++)
		{
			if (SaveManager.CurrentSaveData.UnlockedArts.Contains(i))
			{
				Debug.Log(i);
				int temp = i;
				_buttons[i].OnClickAction = () =>
				{
					OpenPicture(temp);
				};
				_buttons[i].transform.GetChild(0).GetComponent<Image>().sprite = _artworksDB.Views[i].Sprite;
			}
			else
			{
				_buttons[i].transform.GetChild(0).GetComponent<Image>().sprite = _artworksDB.Views[i].Preview;
			}
		}
	}

	public void OpenPicture(int index)
	{
		_pic.Show();
		WorldArtView worldArtView = _artworksDB.Views[index];
		_bigImage.Set(worldArtView.Sprite, worldArtView.Author, worldArtView.AuthorURL);
		_current = index;
	}

	public void Next()
	{
		if (_current + 1 >= _artworksDB.Views.Count)
		{
			_current = 0;
		}
		for (int i = _current; i < _artworksDB.Views.Count; i++)
		{
			if (SaveManager.CurrentSaveData.UnlockedArts.Contains(i))
			{
				OpenPicture(i);
				break;
			}
		}
	}

	public void Previous()
	{
		if (_current - 1 < 0)
		{
			_current = _artworksDB.Views.Count - 1;
		}
		for (int num = _current; num >= 0; num--)
		{
			if (SaveManager.CurrentSaveData.UnlockedArts.Contains(num))
			{
				OpenPicture(num);
				break;
			}
		}
	}
}
