using UnityEngine;

public class ColorPalette : MonoBehaviour
{
    [Header("Available Colors")]

    [SerializeField] private Color colorQ = Color.red;
    [SerializeField] private Color colorW = Color.yellow;
    [SerializeField] private Color colorE = Color.blue;

    public bool TryGetColor(int index, out Color color)
    {
        switch (index)
        {
            case 0:
                color = colorQ;
                return true;

            case 1:
                color = colorW;
                return true;

            case 2:
                color = colorE;
                return true;

            default:
                color = Color.white;
                return false;
        }
    }
}

