using DG.Tweening;
using UnityEngine;
using System;
using System.Collections.Generic;

public class DOTweenMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private float _rotationSpeed = 5f;

    private Tween _moveTween;
    private Vector3 _lastPosition;

    public float CurrentSpeed { get; private set; }

    private void Awake() => _lastPosition = transform.position;

    private void Update()
    {
        CurrentSpeed = Vector3.Distance(transform.position, _lastPosition) / Time.deltaTime;

        Vector3 moveDirection = transform.position - _lastPosition;
        moveDirection.y = 0f;

        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
        _lastPosition = transform.position;
    }

    // Принимает список путей и колбэк, который вызывается ПОСЛЕ каждого этапа
    public void MoveAlongSequence(List<Vector3[]> paths, Action<int> onPathCompleted)
    {
        StopMoving();

        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < paths.Count; i++)
        {
            int index = i;
            Vector3[] path = paths[i];

            float pathLength = 0f;
            for (int j = 0; j < path.Length - 1; j++)
                pathLength += Vector3.Distance(path[j], path[j + 1]);

            float duration = pathLength / _moveSpeed;

            // Добавляем сам путь
            sequence.Append(transform.DOPath(path, duration, PathType.CatmullRom).SetEase(Ease.Linear));

            // Сразу после этого пути вызываем колбэк
            sequence.AppendCallback(() => onPathCompleted?.Invoke(index));
        }

        _moveTween = sequence;
    }

    public void StopMoving()
    {
        _moveTween?.Kill();
        CurrentSpeed = 0f;
    }
}