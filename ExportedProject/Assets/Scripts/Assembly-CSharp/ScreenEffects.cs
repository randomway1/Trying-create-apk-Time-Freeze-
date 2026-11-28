using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Zenject;

public class ScreenEffects : MonoBehaviour
{
	[SerializeField]
	private Volume _volume;

	[SerializeField]
	private float _chromaticStrength;

	[SerializeField]
	private float _vignetteStrength;

	[SerializeField]
	private float _minVignetteStrength;

	[SerializeField]
	private float _duration;

	[Inject]
	private TimeManager _timeManager;

	private ChromaticAberration _chromatic;

	private Vignette _vignette;

	private IEnumerator _currentCoroutine;

	private SaveData _saveData => SaveManager.CurrentSaveData;

	private void Start()
	{
		_volume.profile.TryGet<ChromaticAberration>(out _chromatic);
		_volume.profile.TryGet<Vignette>(out _vignette);
	}

	public void ToggleTimeStopEffects(InputAction.CallbackContext ctx)
	{
		if (!_saveData.HasWatch)
		{
			return;
		}
		if (ctx.started)
		{
			if (_timeManager.TimePaused)
			{
				RemoveEffects();
			}
			else
			{
				ApplyEffects();
			}
		}
		if (ctx.canceled)
		{
			if (_timeManager.TimePaused)
			{
				ApplyEffects();
			}
			else
			{
				RemoveEffects();
			}
		}
	}

	private void RemoveEffects()
	{
		if (_currentCoroutine != null)
		{
			StopCoroutine(_currentCoroutine);
			_currentCoroutine = null;
		}
		_currentCoroutine = RemoveEffectsCoroutine();
		StartCoroutine(_currentCoroutine);
	}

	private void ApplyEffects()
	{
		if (_currentCoroutine != null)
		{
			StopCoroutine(_currentCoroutine);
			_currentCoroutine = null;
		}
		_currentCoroutine = ApplyEffectsCoroutine();
		StartCoroutine(_currentCoroutine);
	}

	private IEnumerator ApplyEffectsCoroutine()
	{
		float t = 0f;
		float currentChroma = _chromatic.intensity.value;
		float currentVig = _vignette.intensity.value;
		while (t < 1f)
		{
			_chromatic.intensity.value = Mathf.Lerp(currentChroma, _chromaticStrength, t);
			_vignette.intensity.value = Mathf.Lerp(currentVig, _vignetteStrength, t);
			t += Time.deltaTime / _duration;
			yield return null;
		}
	}

	private IEnumerator RemoveEffectsCoroutine()
	{
		float t = 0f;
		float currentChroma = _chromatic.intensity.value;
		float currentVig = _vignette.intensity.value;
		while (t < 1f)
		{
			_chromatic.intensity.value = Mathf.Lerp(currentChroma, 0f, t);
			_vignette.intensity.value = Mathf.Lerp(currentVig, _minVignetteStrength, t);
			t += Time.deltaTime / _duration;
			yield return null;
		}
	}
}
