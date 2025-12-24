using UnityEngine;

namespace IngameDebugConsole
{
    public class DebugLogConsoleActivator : MonoBehaviour
    {
        [SerializeField] int tapThreshold = 5;
        [SerializeField] float resetDelay = 2f;
        [SerializeField] float zoneWidth = 80f;
        [SerializeField] float zoneHeight = 80f;

        private int _tapCount;
        private float _lastTapTime;

        private void Update()
        {
            // todo: GM身份校验
            if (false)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                var pos = Input.mousePosition;
                if (pos.x <= zoneWidth && pos.y <= zoneHeight)
                {
                    OnTapZoneClicked();
                }
            }
        }

        private void OnTapZoneClicked()
        {
            if (Time.time - _lastTapTime > resetDelay)
                _tapCount = 0;

            _tapCount++;
            _lastTapTime = Time.time;

            if (_tapCount >= tapThreshold)
            {
                _tapCount = 0;
                ActiveLogConsole();
            }
        }

        private void ActiveLogConsole()
        {
            DebugLogManager.Instance.gameObject.SetActive(!DebugLogManager.Instance.gameObject.activeSelf);
        }
    }
}