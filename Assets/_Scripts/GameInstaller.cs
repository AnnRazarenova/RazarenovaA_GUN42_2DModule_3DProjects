using Zenject;
using UnityEngine;

public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<StateMachine>().AsSingle();

        Container.Bind<ICharacterState>().To<IdleState>().AsTransient();
        Container.Bind<ICharacterState>().To<JumpState>().AsTransient();
        Container.Bind<ICharacterState>().To<WalkState>().AsTransient();

        Container.Bind<CharacterAI>().FromComponentInHierarchy().AsSingle();
        Container.Bind<CharacterAnimator>().FromComponentInHierarchy().AsSingle();
        Container.Bind<DOTweenMover>().FromComponentInHierarchy().AsSingle();
        Container.Bind<DOTweenEffects>().FromComponentInHierarchy().AsSingle();
    }
}
