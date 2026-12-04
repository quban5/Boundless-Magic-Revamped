using UnityEngine;

public class ChunkScript : MonoBehaviour
{
    void Update()
    {
        if (transform.childCount == 0)
        {
            Destroy(gameObject);
        }

        float speed = GameManager.Instance.GetCurrentSpeed();
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
    }
}
