using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NonPlayerPaperDollLayerGroup : MonoBehaviour
{
    [Header("Ordered Bottom-to-Top UI Image Layers")]
    public Image baseBodyLayer;
    public Image outerwearLayer;
    public Image hairLayer;

    public void HideAllLayers()
    {
        baseBodyLayer.gameObject.SetActive(false);
        outerwearLayer.gameObject.SetActive(false);
    }

    public void ShowAllLayers()
    {
        baseBodyLayer.gameObject.SetActive(true);
        outerwearLayer.gameObject.SetActive(true);
    }

}