using UnityEngine;

public class OHTDashboard : MonoBehaviour
{
    [Header("关联的天车脚本（留空也会自动查找）")]
    public OHTMover oht;

    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle buttonStyle;
    private bool stylesReady = false;

    void Start()
    {
        // 自动查找场景里的天车脚本
        if (oht == null)
        {
            oht = FindFirstObjectByType<OHTMover>();
        }
    }

    void OnDestroy()
    {
        // 退出时恢复正常 1 倍速
        Time.timeScale = 1f;
    }

    void InitStyles()
    {
        if (stylesReady) return;

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = new Color(1f, 0.78f, 0.25f);

        textStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15
        };
        textStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 14
        };

        stylesReady = true;
    }

    void OnGUI()
    {
        if (oht == null) return;
        InitStyles();

        // 按屏幕高度自动缩放，保证在 2K 屏和普通窗口下都清晰
        float uiScale = Mathf.Clamp(Screen.height / 800f, 1f, 2f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(uiScale, uiScale, 1f));

        // 左上角监控卡片背景
        GUI.Box(new Rect(18, 18, 330, 274), "");

        GUI.Label(new Rect(32, 28, 300, 28), "半导体天车数字孪生监控台", titleStyle);
        GUI.Label(new Rect(32, 62, 300, 24), $"当前状态：{oht.currentState}", textStyle);
        GUI.Label(new Rect(32, 88, 300, 24), $"已完成搬运：{oht.completedTrips} 次", textStyle);
        GUI.Label(new Rect(32, 114, 300, 24), $"仿真倍速：{Time.timeScale:F0}x   |   车速：{oht.speed:F1} m/s", textStyle);

        // 实时调速滑块
        oht.speed = GUI.HorizontalSlider(new Rect(32, 145, 295, 20), oht.speed, 1f, 12f);

        // 暂停 / 继续 按钮
        string pauseText = oht.isRunning ? "暂停天车" : "继续运行";
        if (GUI.Button(new Rect(32, 174, 95, 32), pauseText, buttonStyle))
        {
            oht.isRunning = !oht.isRunning;
        }

        // 倍速按钮
        if (GUI.Button(new Rect(134, 174, 58, 32), "1x", buttonStyle)) Time.timeScale = 1f;
        if (GUI.Button(new Rect(198, 174, 58, 32), "3x", buttonStyle)) Time.timeScale = 3f;
        if (GUI.Button(new Rect(262, 174, 65, 32), "5x", buttonStyle)) Time.timeScale = 5f;

        // 清空计数按钮
        if (GUI.Button(new Rect(32, 212, 295, 28), "清空搬运计数", buttonStyle))
        {
            oht.completedTrips = 0;
        }

        // 退出仿真按钮
        if (GUI.Button(new Rect(32, 248, 295, 30), "退出仿真", buttonStyle))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}