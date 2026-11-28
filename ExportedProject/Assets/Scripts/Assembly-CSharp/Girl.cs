using Assets.Scripts.Utility;
using UnityEngine;

public class Girl : MonoBehaviour
{
	[HideInInspector]
	public int Index;

	public GirlType GirlType;

	public bool CanChangePose = true;

	public Collider MainCollider;

	public Animator Animator;

	public ClothesManager ClothesManager;

	public PoseType DefaultPose;

	public GirlStateMachine StateMachine;

	public GirlReactions GirlReactions;

	public PoseType[] Overrides;

	private SkinnedMeshRenderer[] _skinnedRenderers;

	private Material[] _previous;

	private Collider[] _colliders;

	private bool[] _prevColliders;

	[SerializeField]
	private bool _startTrigger;

	[SerializeField]
	private string[] _triggers;

	private Transform _leftHand;

	public Transform LeftHand => _leftHand;

	public void Start()
	{
		_leftHand = base.transform.Find("Walk/root/root.x/spine_01.x/spine_02.x/shoulder.l/arm_stretch.l/forearm_stretch.l/hand.l");
		_skinnedRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
		_previous = new Material[_skinnedRenderers.Length];
		_colliders = GetComponentsInChildren<Collider>(includeInactive: true);
		StateMachine = GetComponent<GirlStateMachine>();
		GirlReactions = GetComponent<GirlReactions>();
		MainCollider = GetComponent<Collider>();
		if (_startTrigger)
		{
			string[] triggers = _triggers;
			foreach (string trigger in triggers)
			{
				Animator.SetTrigger(trigger);
			}
		}
		EventManager.AddListener<InteractedWithGirl, Girl>(OnGirlInteraction);
		EventManager.AddListener<StoppedGirlInteraction, Girl>(OnEndInteraction);
	}

	private void OnGirlInteraction(Girl walkingGirl)
	{
		if (walkingGirl != this)
		{
			DisableColliders();
		}
	}

	private void OnEndInteraction(Girl walkingGirl)
	{
		if (walkingGirl != this)
		{
			CollidersToPrev();
		}
	}

	public void DisableColliders()
	{
		_prevColliders = new bool[_colliders.Length];
		for (int i = 0; i < _colliders.Length; i++)
		{
			Collider collider = _colliders[i];
			_prevColliders[i] = collider.enabled;
			collider.enabled = false;
		}
	}

	public void CollidersToPrev()
	{
		for (int i = 0; i < _colliders.Length; i++)
		{
			_colliders[i].enabled = _prevColliders[i];
		}
	}

	public void DisableRenderers()
	{
		SkinnedMeshRenderer[] skinnedRenderers = _skinnedRenderers;
		for (int i = 0; i < skinnedRenderers.Length; i++)
		{
			skinnedRenderers[i].enabled = false;
		}
	}

	public void EnableRenderers()
	{
		SkinnedMeshRenderer[] skinnedRenderers = _skinnedRenderers;
		for (int i = 0; i < skinnedRenderers.Length; i++)
		{
			skinnedRenderers[i].enabled = true;
		}
	}

	public void SetMaterial(Material material)
	{
		for (int i = 0; i < _skinnedRenderers.Length; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = _skinnedRenderers[i];
			_previous[i] = skinnedMeshRenderer.material;
			skinnedMeshRenderer.material = material;
		}
	}

	public void RevertMaterial()
	{
		for (int i = 0; i < _skinnedRenderers.Length; i++)
		{
			_skinnedRenderers[i].material = _previous[i];
		}
	}
}
