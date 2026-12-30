using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main App Manager
/// Flavius × Elon Musk × Grok
/// </summary>
public class AppManager : MonoBehaviour
{
    [Header("Core Systems")]
    public ARObjectDetector objectDetector;
    public PlanePlacement planePlacement;

    [Header("UI")]
    public Button startDetectionButton;
    public Button stopDetectionButton;
    public Button clearObjectsButton;
    public Text statusText;

    void Start()
    {
        if (startDetectionButton != null)
            startDetectionButton.onClick.AddListener(OnStartDetection);

        if (stopDetectionButton != null)
            stopDetectionButton.onClick.AddListener(OnStopDetection);

        if (clearObjectsButton != null)
            clearObjectsButton.onClick.AddListener(OnClearObjects);

        UpdateStatus("Ready – Flavius × Grok AR System");
    }

    void OnStartDetection()
    {
        if (objectDetector != null)
        {
            objectDetector.StartDetection();
            UpdateStatus("Detecting objects...");
        }
    }

    void OnStopDetection()
    {
        if (objectDetector != null)
        {
            objectDetector.StopDetection();
            UpdateStatus("Detection stopped");
        }
    }

    void OnClearObjects()
    {
        // Distruge toate obiectele plasate (tag "PlacedObject" de exemplu)
        GameObject[] placed = GameObject.FindGameObjectsWithTag("PlacedObject");
        foreach (var obj in placed)
            Destroy(obj);

        UpdateStatus("Objects cleared");
    }

    void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log($"[AppManager] {message}");
    }
}
