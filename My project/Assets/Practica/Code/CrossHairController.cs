using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    [Header("UI Reference")]
    public Image crosshairImage;

    [Header("Crosshair States")]
    public Sprite emptyCrosshair;
    public Sprite blueCrosshair;
    public Sprite orangeCrosshair;
    public Sprite bothCrosshair;

    public void UpdateCrosshair(bool hasBluePortal, bool hasOrangePortal)
    {
        if (hasBluePortal && hasOrangePortal)
        {
            crosshairImage.sprite = emptyCrosshair;
        }
        else if (hasBluePortal)
        {
            crosshairImage.sprite = orangeCrosshair;
        }
        else if (hasOrangePortal)
        {
            crosshairImage.sprite = blueCrosshair;
        }
        else
        {
            crosshairImage.sprite = bothCrosshair;
        }
    }
}