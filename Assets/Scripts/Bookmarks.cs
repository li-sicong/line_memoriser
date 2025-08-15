using System.Collections.Generic;
using UnityEngine;

public class Bookmarks : MonoBehaviour
{
    List<float> markers = new List<float>();
    float sliderValue = 0.0f;
    float sliderValueMax = 100.0f;
    Rect sliderRect = new Rect(20, 20, 500, 20);

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            markers.Add(sliderValue);
        }
    }

    void OnGUI()
    {
        var sliderStyle = new GUIStyle("horizontalslider");
        var extraPadding = sliderStyle.border.horizontal + sliderStyle.margin.horizontal + sliderStyle.padding.horizontal;
        var y = sliderRect.y + sliderRect.height;

        foreach (var marker in markers)
        {
            var progress = marker / sliderValueMax;
            var xMin = sliderRect.xMin;
            var xMax = sliderRect.xMax - extraPadding;
            var x = Mathf.Lerp(xMin, xMax, progress);
            var rect = new Rect(x, y - 6, 12, 18);

            if (GUI.Button(rect, string.Empty))
            {
                sliderValue = marker;
            }
        }

        sliderValue = GUI.HorizontalSlider(sliderRect, sliderValue, 0, sliderValueMax);
    }
}