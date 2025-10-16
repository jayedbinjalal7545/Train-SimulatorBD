using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CabController : MonoBehaviour
{
    public TrainController train;
    public Slider throttleSlider;
    public Button hornButton;
    public Text speedText;

    void Start()
    {
        if (throttleSlider != null) throttleSlider.onValueChanged.AddListener(OnThrottleChange);
        if (hornButton != null) hornButton.onClick.AddListener(OnHorn);
    }

    void Update()
    {
        if (speedText != null && train != null)
            speedText.text = Mathf.RoundToInt(train.currentSpeed * 3.6f).ToString() + " km/h";
    }

    void OnThrottleChange(float v)
    {
        if (train != null) train.maxSpeedKph = v * 140f;
    }

    void OnHorn() { Debug.Log("Horn"); }
}
