using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] private float trackWidth = 2.44f;
    [SerializeField] private int trackCount = 3;

    void Awake()
    {
        Camera cam = GetComponent<Camera>();
        float visibleWidth = trackWidth * trackCount;
        cam.orthographicSize = visibleWidth / (2f * cam.aspect);
    }
}