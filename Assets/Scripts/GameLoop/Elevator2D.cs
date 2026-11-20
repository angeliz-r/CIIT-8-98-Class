using UnityEngine;

public class Elevator2D : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 1.0f;

    // Update is called once per frame
    void Update()
    {
        // Mathf.PingPong outputs a value between 0 and 1 over time
        float timeValue = Mathf.PingPong(Time.time * speed, 1f);

        // Interpolate position between the two marker points
        transform.position = Vector2.Lerp(pointA.position, pointB.position, timeValue);
    }

}
