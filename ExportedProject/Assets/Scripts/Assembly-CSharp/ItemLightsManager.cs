using UnityEngine;

public class ItemLightsManager : MonoBehaviour
{
	[SerializeField]
	private float _minDistance;

	[SerializeField]
	private Transform _player;

	[SerializeField]
	private Light[] _lights;

	private void Update()
	{
		Light[] lights = _lights;
		foreach (Light light in lights)
		{
			if (Vector3.Distance(light.transform.position, _player.position) < _minDistance)
			{
				if (light.enabled)
				{
					light.enabled = false;
				}
			}
			else if (!light.enabled)
			{
				light.enabled = true;
			}
		}
	}
}
