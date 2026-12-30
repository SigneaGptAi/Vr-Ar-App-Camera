using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Overlay system for detected objects
/// </summary>
public class ObjectOverlay : MonoBehaviour
{
    public ARObjectDetector detector;
    public Canvas overlayCanvas;
    public GameObject boundingBoxPrefab; // UI Image + Text

    private List<GameObject> activeBoxes = new List<GameObject>();

    void Update()
    {
        if (detector == null) return;

        ClearBoxes();

        var detections = detector.GetDetections();
        foreach (var det in detections)
        {
            CreateBox(det);
        }
    }

    void CreateBox(ARObjectDetector.Detection det)
    {
        if (boundingBoxPrefab == null || overlayCanvas == null) return;

        GameObject box = Instantiate(boundingBoxPrefab, overlayCanvas.transform);
        
        RectTransform rt = box.GetComponent<RectTransform>();
        // Convert normalized rect to screen space
        float screenW = Screen.width;
        float screenH = Screen.height;

        rt.anchoredPosition = new Vector2(
            (det.boundingBox.x + det.boundingBox.width * 0.5f) * screenW - screenW * 0.5f,
            (1f - (det.boundingBox.y + det.boundingBox.height * 0.5f)) * screenH - screenH * 0.5f
        );
        rt.sizeDelta = new Vector2(det.boundingBox.width * screenW, det.boundingBox.height * screenH);

        // Set label
        Text label = box.GetComponentInChildren<Text>();
        if (label != null)
            label.text = $"{det.label} {(det.confidence * 100f):F0}%";

        activeBoxes.Add(box);
    }

    void ClearBoxes()
    {
        foreach (var box in activeBoxes)
        {
            if (box != null) Destroy(box);
        }
        activeBoxes.Clear();
    }
}
