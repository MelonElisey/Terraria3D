using Zenject;


public class CoreInstaler : MonoInstaller
{
    public override void InstallBindings()
    {
        BindInputService();
    }

    private void BindInputService()
    {
        Container
            .BindInterfacesAndSelfTo<InputService>()
            .AsSingle()
            .NonLazy();
    }
}    
