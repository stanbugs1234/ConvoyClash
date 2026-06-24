using UnityEngine;
using TMPro;

namespace ConvoyClash.UI.Battle
{
    public class TimerView : MonoBehaviour
    {
        [SerializeField] TMP_Text _label;
        [SerializeField] Color _normalColor = Color.white;
        [SerializeField] Color _overtimeColor = Color.red;

        bool _isOvertime;

        public void SetTime(float secondsRemaining)
        {
            int minutes = Mathf.FloorToInt(secondsRemaining / 60f);
            int seconds = Mathf.FloorToInt(secondsRemaining % 60f);
            _label.text = $"{minutes}:{seconds:D2}";

            bool pulse = secondsRemaining < 30f;
            _label.color = _isOvertime ? _overtimeColor : _normalColor;

            if (pulse)
                _label.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.1f,
                    Mathf.PingPong(Time.time * 2f, 1f));
        }

        public void SetOvertimeMode(bool overtime)
        {
            _isOvertime = overtime;
            _label.color = overtime ? _overtimeColor : _normalColor;
        }
    }
}
