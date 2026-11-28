using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SexAnimationVisualizer : MonoBehaviour
{
	[SerializeField]
	private Button _prefab;

	[SerializeField]
	private RectTransform _root;

	[SerializeField]
	private RectTransform _extraRoot;

	[SerializeField]
	private GameObject _extraMenu;

	private Button[] _extra;

	private Button[] _buttons;

	private Button _noAnim;

	private bool[] _enabledPrev;

	public List<int> _enabledExtra = new List<int>();

	public Button[] Buttons => _buttons;

	public Button[] Extra => _extra;

	public void GenerateButtons(PoseType poseType)
	{
		_buttons = new Button[poseType.Poses.Length];
		for (int i = 0; i < poseType.Poses.Length; i++)
		{
			_ = ref poseType.Poses[i];
			Button button = UnityEngine.Object.Instantiate(_prefab, _root);
			button.GetComponentInChildren<TMP_Text>().text = (i + 1).ToString();
			Buttons[i] = button;
		}
		if (poseType.Extra == null || poseType.Extra.Length == 0 || _enabledExtra.Count == 0)
		{
			_extraMenu.SetActive(value: false);
			return;
		}
		_extraMenu.SetActive(value: true);
		_extra = new Button[poseType.Extra.Length];
		for (int j = 0; j < poseType.Extra.Length; j++)
		{
			_ = ref poseType.Extra[j];
			Button button2 = UnityEngine.Object.Instantiate(_prefab, _extraRoot);
			button2.GetComponentInChildren<TMP_Text>().text = (j + 1).ToString();
			_extra[j] = button2;
			if (!_enabledExtra.Contains(j))
			{
				button2.gameObject.SetActive(value: false);
			}
		}
	}

	public void DeleteButtons()
	{
		Button[] buttons = _buttons;
		for (int i = 0; i < buttons.Length; i++)
		{
			UnityEngine.Object.Destroy(buttons[i].gameObject);
		}
		_buttons = Array.Empty<Button>();
		if (_extra == null)
		{
			return;
		}
		buttons = _extra;
		foreach (Button button in buttons)
		{
			if (button != null)
			{
				UnityEngine.Object.Destroy(button.gameObject);
			}
		}
		_extra = Array.Empty<Button>();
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
		if (index < _buttons.Length)
		{
			_buttons[index].interactable = false;
		}
	}

	public void EnableButton(int index)
	{
		if (index < _buttons.Length)
		{
			_buttons[index].interactable = true;
		}
	}

	public void DisableExtraButton(int index)
	{
		if (_extra != null && index < _extra.Length)
		{
			_extra[index].interactable = false;
		}
	}

	public void EnableExtraButton(int index)
	{
		if (_extra != null && index < _extra.Length)
		{
			_extra[index].interactable = true;
		}
	}
}
