using UnityEngine;

public class ColorPalette : MonoBehaviour
{
    [Header("Available Colors")]

    [SerializeField] private Color colorZ = Color.red;
    [SerializeField] private Color colorX = Color.yellow;
    [SerializeField] private Color colorC = Color.blue;

    public bool TryGetColor(int index, out Color color)
    {
        switch (index)
        {
            case 0:
                color = colorZ;
                Destroy(gameObject);
                return true;

            case 1:
                color = colorX;
                Destroy(gameObject);
                return true;

            case 2:
                color = colorC;
                Destroy(gameObject);
                return true;

            default:
                color = Color.white;
                return false;
        }
    }
}

