using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SignalState { Red, Yellow, Green }

public class SignalController : MonoBehaviour
{
    public SignalState state = SignalState.Green;
    public Light redLight, yellowLight, greenLight;

    void Start() { UpdateVisual(); }

    public void SetState(SignalState s)
    {
        state = s; UpdateVisual();
    }

    void UpdateVisual()
    {
        if (redLight) redLight.enabled = (state == SignalState.Red);
        if (yellowLight) yellowLight.enabled = (state == SignalState.Yellow);
        if (greenLight) greenLight.enabled = (state == SignalState.Green);
    }
}
