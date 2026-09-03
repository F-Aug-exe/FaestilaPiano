using UnityEngine;

public class NoteProjectile : MonoBehaviour
{
    private Vector2 targetPosition;
    private float speed;
    private System.Action onReachTarget;

    public void Initialize(Vector2 target, float duration, System.Action callback)
    {
        targetPosition = target;
        float distance = Vector2.Distance(GetComponent<RectTransform>().anchoredPosition, target);
        speed = distance / Mathf.Max(duration, 0.1f);
        onReachTarget = callback;
    }

    void Update()
    {
        RectTransform rect = GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.MoveTowards(rect.anchoredPosition, targetPosition, speed * Time.deltaTime);

        if (Vector2.Distance(rect.anchoredPosition, targetPosition) < 2f)
        {
            onReachTarget?.Invoke();
            Destroy(gameObject);
        }
    }
}