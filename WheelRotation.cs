using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelRotation : MonoBehaviour
{
    public TrainController train;
    public float wheelRadius = 0.45f;

    void Update()
    {
        if (train == null) return;
        float speed = train.currentSpeed; // m/s
        float angular = speed / wheelRadius; // rad/s
        transform.Rotate(Vector3.right, angular * Mathf.Rad2Deg * Time.deltaTime);
    }
}
