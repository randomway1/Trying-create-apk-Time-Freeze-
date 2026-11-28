using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
	[SerializeField]
	private SoundManager _soundManager;

	[SerializeField]
	private ArtworksDB _artworksDB;

	public override void InstallBindings()
	{
		base.Container.BindInterfacesAndSelfTo<InputProvider>().AsSingle().NonLazy();
		base.Container.BindInterfacesAndSelfTo<SaveManager>().AsSingle().NonLazy();
		base.Container.BindInstance(_soundManager).AsSingle();
		base.Container.Bind<SimpleSceneLoader>().AsSingle();
		base.Container.Bind<PlayerInfo>().AsSingle();
		base.Container.BindInstance(_artworksDB).AsSingle();
	}
}
