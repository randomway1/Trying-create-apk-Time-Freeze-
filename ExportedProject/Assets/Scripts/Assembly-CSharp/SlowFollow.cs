using UnityEngine;

public class SlowFollow : MonoBehaviour
{
	[SerializeField]
	private Transform _target;

	[SerializeField]
	private float _damping;

	private void LateUpdate()
	{
		base.transform.position = _target.position;
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, _target.rotation, _damping);
	}
}
