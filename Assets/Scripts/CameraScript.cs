using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private int trackCount = 3;

    void Awake()
    {
        Camera cam = GetComponent<Camera>();
        float visibleWidth = laneWidth * trackCount;
        cam.orthographicSize = visibleWidth / (2f * cam.aspect);
    }
}