using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private float angle;
    private void OnTriggerEnter2D(Collider2D other)
    {
        transform.Rotate(new Vector3(0, 0, -angle));
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        transform.Rotate(new Vector3(0, 0, angle));
    }
}
