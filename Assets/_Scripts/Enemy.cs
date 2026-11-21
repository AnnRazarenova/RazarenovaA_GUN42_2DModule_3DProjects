using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void OnEnable()
    {
        if(!EnemyRegistry.Enemies.Contains(transform))
            EnemyRegistry.Enemies.Add(transform);
    }

    private void OnDisable()
    {
        EnemyRegistry.Enemies.Remove(transform);
    }
}
