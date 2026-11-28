using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;

public class BasketPool : MonoBehaviour
{
	[SerializeField]
	private GameObject _basket;

	private List<GameObject> _baskets = new List<GameObject>();

	private Dictionary<Girl, GameObject> _activeBaskets = new Dictionary<Girl, GameObject>();

	private Girl _hidden;

	private void Start()
	{
		for (int i = 0; i < 10; i++)
		{
			GameObject gameObject = Object.Instantiate(_basket);
			gameObject.SetActive(value: false);
			_baskets.Add(gameObject);
		}
		EventManager.AddListener<InteractedWithGirl, Girl>(OnInteraction);
		EventManager.AddListener<StoppedGirlInteraction, Girl>(OnInteractionEnd);
	}

	private void OnInteraction(Girl girl)
	{
		if (_activeBaskets.ContainsKey(girl))
		{
			_hidden = girl;
			RemoveBasket(girl);
		}
	}

	private void OnInteractionEnd(Girl girl)
	{
		if (!(_hidden == null))
		{
			AddBasket(_hidden);
			_hidden = null;
		}
	}

	public void AddBasket(Girl girl)
	{
		foreach (GameObject basket in _baskets)
		{
			if (!_activeBaskets.ContainsValue(basket))
			{
				_activeBaskets[girl] = basket;
				basket.SetActive(value: true);
				break;
			}
		}
	}

	public void RemoveBasket(Girl girl)
	{
		if (_activeBaskets.ContainsKey(girl))
		{
			GameObject obj = _activeBaskets[girl];
			_activeBaskets.Remove(girl);
			obj.SetActive(value: false);
		}
	}

	private void Update()
	{
		foreach (KeyValuePair<Girl, GameObject> activeBasket in _activeBaskets)
		{
			activeBasket.Value.transform.position = activeBasket.Key.LeftHand.position;
			activeBasket.Value.transform.rotation = activeBasket.Key.transform.rotation * Quaternion.Euler(-90f, 0f, 0f);
		}
	}
}
