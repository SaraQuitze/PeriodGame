using UnityEngine;
using UnityEngine.UI;

public class MoodScript : MonoBehaviour
{
    public Image canvasImage;
    public Color targetColor1 = new Color(1f, 0f, 0f, 0.5f); // red color
    public Color targetColor2 = new Color(0.5f, 0.5f, 0.5f, 0.5f); // grey color
    public Color OgColor = new Color(1f, 1f, 1f, 0f); // transparent
    public float colorChangeSpeed = 1f;
    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            canvasImage.color = Color.Lerp(canvasImage.color, targetColor1, colorChangeSpeed * Time.deltaTime);
            Debug.Log("Rage");
        }
        else if (Input.GetKey(KeyCode.F))
        {
            canvasImage.color = Color.Lerp(canvasImage.color, OgColor, colorChangeSpeed * Time.deltaTime);
            Debug.Log("normal");
        }
        
        if (Input.GetKey(KeyCode.T))
        {
            canvasImage.color = Color.Lerp(canvasImage.color, targetColor2, colorChangeSpeed * Time.deltaTime);
            Debug.Log("Angry");
        }
        else if (Input.GetKey(KeyCode.G))
        {
            canvasImage.color = Color.Lerp(canvasImage.color, OgColor, colorChangeSpeed * Time.deltaTime);
            Debug.Log("normal");
        }
    }
}
