using UnityEngine;

public class PipeCreaterscript : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate =12f;
    public float time = 0f;
    public float heightOffset = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
       if (time < spawnRate )
        {
            time += Time.deltaTime;
        }
        else
        {   float lowstPoint = transform.position.y - heightOffset;
            float highestPoint = transform.position.y + heightOffset;
            float rangomY = Random.Range(lowstPoint,highestPoint);
            Instantiate(pipePrefab,
                new Vector3 (transform.position.x, rangomY, transform.position.z),
                transform.rotation);
            time = 0f;
        }
    }
}
