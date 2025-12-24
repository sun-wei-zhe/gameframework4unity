using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LauncherView : MonoBehaviour
{
    [SerializeField] Transform _root;
    [SerializeField] Image _imgProgressBar;
    [SerializeField] TMP_Text _txtTips;
    [SerializeField] TMP_Text _txtProgress;

    private float _progressValue = 0f;

    public static LauncherView Instance { get; private set; }

    public float Progress
    {
        get
        {
            return _progressValue;
        }
        set
        {
            _progressValue = value;
            if (_imgProgressBar != null)
            {
                _imgProgressBar.fillAmount = value;
            }
            if (_txtProgress != null)
            {
                _txtProgress.text = $"{(int)(value * 100)}%";
            }
        }
    }

    public string Tips
    {
        set
        {
            if (_txtTips != null)
            {
                _txtTips.text = value;
            }
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    public void Show()
    {
        _root.SetActiveOptimize(true);
    }

    public void Hide()
    {
        _root.SetActiveOptimize(false);
    }
}