using Zenject;

public class MainInstaller : MonoInstaller
{
	public override void InstallBindings()
	{
		base.Container.Bind<GirlProvider>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<PlayerSystems>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<TimeManager>().AsSingle();
		base.Container.Bind<DelayHelper>().AsTransient();
		base.Container.Bind<FocusHandler>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<ClothesButtons>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<SexAnimationVisualizer>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<UIButtonsManager>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<NavigationManager>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<ShopQueueManager>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<SoundManager>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<PauseManager>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<SexAnimationManager>().FromComponentInHierarchy().AsSingle();
		base.Container.Bind<HeldItemManager>().FromComponentInHierarchy().AsSingle();
	}
}
