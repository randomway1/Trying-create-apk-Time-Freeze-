using UnityEngine;
using Zenject;

public class AnimatorHelper : MonoBehaviour
{
	[SerializeField]
	private GameObject _coom;

	[SerializeField]
	private ParticleSystem _cumParticles;

	[Inject]
	private SoundManager _soundManager;

	public void CoomStart()
	{
		_cumParticles.Play();
	}

	public void CoomEnd()
	{
		_cumParticles.Stop();
	}

	public void PlaySound(string sound)
	{
		_soundManager.PlaySound(sound);
	}

	public void PlayRandomSound(string sound)
	{
		_soundManager.PlayRandomSound(sound);
	}
}
