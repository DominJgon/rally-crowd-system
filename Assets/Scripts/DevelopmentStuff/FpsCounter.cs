using DominJgon.Utils;
using TMPro;
using UnityEngine;

namespace DominJgon.DevelopmentStuff
{
    public class FpsCounter : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private int _averageFpsSamples = 60;

        private CircularBuffer<float> _frameDurationsBuffer;

        private void Awake()
        {
            _frameDurationsBuffer = new CircularBuffer<float>(_averageFpsSamples);
        }

        private void Update()
        {
            _frameDurationsBuffer.Push(Time.deltaTime);
            _frameDurationsBuffer.GetBuffer(out var values);
            float averageFrameTime = 0;
            
            for(int index = 0; index < values.Length; index++)
                averageFrameTime += values[index];
            averageFrameTime /= values.Length;
            float averageFps = 1f/averageFrameTime;
            
            _label.text = $"{averageFps:N0} <sub>FPS</sub>";
        }
    }
}