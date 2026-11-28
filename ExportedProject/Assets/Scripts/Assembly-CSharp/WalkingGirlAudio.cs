using UnityEngine;

public class WalkingGirlAudio : MonoBehaviour
{
	[SerializeField]
	private AudioSource _footSteps;

	private WalkingGirl _girl;

	private void Start()
	{
		_footSteps.time = Random.Range(0f, _footSteps.clip.length - 0.01f);
		_girl = GetComponent<WalkingGirl>();
	}

	private void Update()
	{
		if (_girl.Agent.velocity.magnitude > 0.01f && !_girl.Agent.isStopped && _girl.Agent.enabled)
		{
			if (!_footSteps.isPlaying)
			{
				_footSteps.Play();
			}
		}
		else if (_footSteps.isPlaying)
		{
			_footSteps.Pause();
		}
	}
}
