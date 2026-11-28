using System;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ClothesButtons : MonoBehaviour
{
	[SerializeField]
	private RectTransform _root;

	[SerializeField]
	private RectTransform _accRoot;

	[SerializeField]
	private Button _clothesButton;

	[SerializeField]
	private Button _accessory;

	[SerializeField]
	private NamedSprite[] _sprites;

	[SerializeField]
	private Button _accessoryOpenButton;

	[Inject]
	private FocusHandler _focusHandler;

	private Button[] _buttons;

	private bool[] _enabledPrev;

	private ClothesManager _clothesManager => _focusHandler.CurrentGirl.ClothesManager;

	private void Start()
	{
		EventManager.AddListener<InteractedWithGirl, Girl>((Girl _) =>
		{
			OnInteraction();
		});
		EventManager.AddListener<StoppedGirlInteraction, Girl>((Girl _) =>
		{
			OnInteractionStop();
		});
	}

	private void OnInteractionStop()
	{
		Button[] buttons = _buttons;
		for (int i = 0; i < buttons.Length; i++)
		{
			UnityEngine.Object.Destroy(buttons[i].gameObject);
		}
		_buttons = Array.Empty<Button>();
	}

	private void OnInteraction()
	{
		_buttons = new Button[_clothesManager.ClothPieces.Length];
		int num = 1;
		for (int i = 0; i < _clothesManager.ClothPieces.Length; i++)
		{
			ClothPiece clothPiece = _clothesManager.ClothPieces[i];
			Transform parent = _root;
			Button original = _clothesButton;
			if (clothPiece.Type == ClothesType.Accessory)
			{
				parent = _accRoot;
				original = _accessory;
			}
			Button button = UnityEngine.Object.Instantiate(original, parent);
			if (clothPiece.Type == ClothesType.Accessory)
			{
				button.GetComponentInChildren<TMP_Text>().text = num.ToString();
				num++;
			}
			else
			{
				Sprite sprite = null;
				NamedSprite[] sprites = _sprites;
				foreach (NamedSprite namedSprite in sprites)
				{
					if (namedSprite.Name == clothPiece.Type.ToString())
					{
						sprite = namedSprite.Sprite;
					}
				}
				button.transform.GetChild(0).GetComponent<Image>().sprite = sprite;
			}
			if (num == 1)
			{
				_accessoryOpenButton.interactable = false;
			}
			else
			{
				_accessoryOpenButton.interactable = true;
			}
			button.onClick.AddListener(() =>
			{
				OnButtonClick(clothPiece);
			});
			_buttons[i] = button;
		}
	}

	public void DisableAll()
	{
		_enabledPrev = new bool[_buttons.Length];
		for (int i = 0; i < _buttons.Length; i++)
		{
			Button button = _buttons[i];
			_enabledPrev[i] = button.interactable;
			button.interactable = false;
		}
	}

	public void AllToPrevious()
	{
		for (int i = 0; i < _buttons.Length; i++)
		{
			_buttons[i].interactable = _enabledPrev[i];
		}
	}

	public void DisableButton(int index)
	{
		_buttons[index].enabled = false;
	}

	public void EnableButton(int index)
	{
		_buttons[index].enabled = true;
	}

	private void OnButtonClick(ClothPiece piece)
	{
		if (piece.CurrentStage >= 999)
		{
			_clothesManager.PutOn(piece);
		}
		else
		{
			_clothesManager.TakeOffFromButton(piece);
		}
	}
}
