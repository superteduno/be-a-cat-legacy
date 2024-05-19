using UnityEngine;
using TMPro;

public class FPSDisplayFR : MonoBehaviour
{
    public float updateInterval = 0.5f;
    private float accum = 0.0f;
    private int frames = 0;
    private float timeleft;
    public TextMeshPro fpsText;

    private void Start()
    {
        fpsText = GetComponent<TextMeshPro>();
        if (fpsText == null)
        {
            Debug.LogError("FPSDisplay: No TextMeshPro component found.");
        }
        timeleft = updateInterval;
    }

    private void Update()
    {
        timeleft -= Time.deltaTime;
        accum += Time.timeScale / Time.deltaTime;
        ++frames;

        if (timeleft <= 0.0)
        {
            float fps = accum / frames;
            fpsText.text = string.Format("FPS: {0:F2}", fps);

            if (fps < 30)
                fpsText.color = Color.white;
            else
                if (fps < 10)
                fpsText.color = Color.white;
            else
                fpsText.color = Color.white;

            timeleft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }
    }
}