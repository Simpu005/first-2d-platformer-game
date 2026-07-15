using System.Collections;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public PlayerControls PlayerControls;

    [SerializeField] private float squishTime = 0.06f;
    [SerializeField] private float stretchTime = 0.08f;

    [SerializeField] private Vector3 squishScale = new(1.2f, 0.6f, 1);
    [SerializeField] private Vector3 stretchScale = new(0.9f, 1.15f, 1);

    private Vector3 OriginalScale;

    private void Awake()
    {
        OriginalScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if(true)
        {
            // PlayerControls.PerformBounce();
            StartCoroutine(Bounce());
        }
    }
    IEnumerator Bounce()
    {
        yield return ScaleTo(squishScale, squishTime);
        PlayerControls.PerformBounce();
        yield return ScaleTo(stretchScale, stretchTime);
        yield return ScaleTo(OriginalScale, stretchTime);
    }
    IEnumerator ScaleTo(Vector3 targetScale, float scalingTime)
    {
        Vector3 start = transform.localScale;

        float timer = 0;
        while(timer < scalingTime)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(start, targetScale, timer/scalingTime);
            yield return null;
        }
        transform.localScale = targetScale;
    }
}
