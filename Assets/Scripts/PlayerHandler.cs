using System;
using UnityEngine;
using System.Collections;

public class PlayerHandler : MonoBehaviour
{
    [SerializeField] private float moveDuration = 10f;
    [SerializeField] private float stoppingDistance = 0.1f;

    private Coroutine moveCoroutine;

    private void OnEnable()
    {
        EventHandler.StartMove += StartMove;
    }

    private void OnDisable()
    {
        EventHandler.StartMove -= StartMove;

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
    }



    private void StartMove(Vector3 targetPosition)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(MoveToPosition(targetPosition));
    }

    private IEnumerator MoveToPosition(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        Vector3 directionToTarget = (targetPosition - startPosition).normalized;
        Vector3 finalTargetPosition = targetPosition - (directionToTarget * stoppingDistance);

        while (elapsedTime < moveDuration)
        {
            transform.position = Vector3.Lerp(startPosition, finalTargetPosition, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            EventHandler.UpdateTimer?.Invoke(elapsedTime);
            yield return null;
        }

        transform.position = finalTargetPosition;

        EventHandler.RespawnEntities?.Invoke();
        moveCoroutine = null;
    }
}
