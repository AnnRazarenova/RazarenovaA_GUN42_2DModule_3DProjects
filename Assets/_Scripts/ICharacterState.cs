public enum CharacterStateID
{
    Idle,
    Jump,
    Walk
}

public interface ICharacterState
{
    CharacterStateID GetID();

    void Enter(CharacterAI characterAI);

    void Exit(CharacterAI characterAI);

    void Update(CharacterAI characterAI);
}
