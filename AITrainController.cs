using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AITrainController : MonoBehaviour
{
    public TrainController trainController;
    public int priority = 0;
    public float yieldTime = 8f;

    void Start()
    {
        if (trainController == null) trainController = GetComponent<TrainController>();
    }

    public void YieldTo(TrainController other)
    {
        if (trainController == null) return;
        StartCoroutine(YieldRoutine());
    }

    IEnumerator YieldRoutine()
    {
        trainController.EmergencyBrake();
        yield return new WaitForSeconds(yieldTime);
    }
}
