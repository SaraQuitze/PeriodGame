using UnityEngine;

public class RandomScale : MonoBehaviour
{
    public float scaleFactor = 1f;
    public float mgrowthSpeed = 0.1f;

    void Update()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            scaleFactor += mgrowthSpeed * Time.deltaTime;
            scaleFactor = Mathf.Min(scaleFactor, 6f);
        }
        else if (Input.GetKey(KeyCode.E))
        {
            scaleFactor -= mgrowthSpeed * Time.deltaTime;
            scaleFactor =  Mathf.Max(scaleFactor,4f);
        }

        transform.localScale = new Vector3 (scaleFactor, scaleFactor, scaleFactor);
    }

}
