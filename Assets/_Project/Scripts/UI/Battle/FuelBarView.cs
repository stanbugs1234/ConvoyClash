using UnityEngine;
using UnityEngine.UI;

namespace ConvoyClash.UI.Battle
{
    public class FuelBarView : MonoBehaviour
    {
        [SerializeField] Image[] _segments;
        [SerializeField] Color _fullColor = Color.green;
        [SerializeField] Color _lowColor = new Color(1f, 0.6f, 0f);

        const float LowFuelThreshold = 3f;
        const float FuelCap = 10f;

        public void SetFuel(float fuel)
        {
            int filledCount = Mathf.FloorToInt(fuel);
            bool isLow = fuel < LowFuelThreshold;

            for (int i = 0; i < _segments.Length; i++)
            {
                _segments[i].enabled = i < filledCount;
                _segments[i].color = isLow ? _lowColor : _fullColor;
            }
        }
    }
}
