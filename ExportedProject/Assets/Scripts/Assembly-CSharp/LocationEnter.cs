using UnityEngine;
using Zenject;

public class LocationEnter : MonoBehaviour
{
	[SerializeField]
	private int _location;

	[Inject]
	private PlayerInfo _info;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			_info.Location = _location;
		}
	}
}
