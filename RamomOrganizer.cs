using UnityEngine;

public class RamomOrganizer : MonoBehaviour
{
    public Transform[] papers;
    public Vector3[] positions;
    void Start()
    {
        Vector3[] randomPosition = positions.Clone() as Vector3[];
        for(int i = 0; i < randomPosition.Length; i++)
        {
            int rand = Random.Range(i, randomPosition.Length);
            Vector3 temp = randomPosition[i];
            randomPosition[i] = randomPosition[rand];
            randomPosition[rand] = temp;
        }

        for(int i = 0; i < papers.Length; i++)
        {
            papers[i].position = randomPosition[i];
        }
    }
}
