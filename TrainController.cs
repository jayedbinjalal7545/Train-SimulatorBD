using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TrainController : MonoBehaviour
{
    public Transform[] pathPoints;
    public float maxSpeedKph = 80f;
    public float acceleration = 1.5f;
    public float brakingForce = 5f;
    public bool isPlayer = false;
    [HideInInspector] public float currentSpeed = 0f; // m/s
    private int index = 0;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (pathPoints == null || pathPoints.Length == 0) enabled = false;
    }

    void Update()
    {
        if (pathPoints == null || pathPoints.Length == 0) return;
        float targetSpeed = maxSpeedKph * 1000f / 3600f;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        Vector3 targetPos = pathPoints[index].position;
        Vector3 dir = (targetPos - transform.position);
        float dist = dir.magnitude;

        if (dist < 1f)
        {
            index = Mathf.Min(index + 1, pathPoints.Length - 1);
            if (index == pathPoints.Length - 1) currentSpeed = 0f;
        }
        else
        {
            transform.position += transform.forward * currentSpeed * Time.deltaTime;
            Quaternion look = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 2f);
        }
    }

    public void SetTargetSpeedKph(float kph)
    {
        maxSpeedKph = kph;
    }

    public void EmergencyBrake()
    {
        StopAllCoroutines();
        StartCoroutine(BrakeRoutine());
    }

    IEnumerator BrakeRoutine()
    {
        while (currentSpeed > 0.1f)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakingForce * Time.deltaTime);
            yield return null;
        }
    }
}
