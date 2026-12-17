using System.Collections;
using UnityEngine;

public class OHTMover : MonoBehaviour
{
    [Header("天车运行参数")]
    public float speed = 4f;               // 轨道行驶速度（米/秒）
    public float turnSpeed = 10f;          // 转弯平滑速度
    public float hoistSpeed = 2.5f;        // 吊爪升降速度（米/秒）
    public bool isRunning = true;          // 运行开关

    [Header("搬运对象与统计（实时查看）")]
    public Transform waferBox;             // 稍后把 Hierarchy 里的 WaferBox 拖到这里
    public string currentState = "初始化"; // 当前状态（可在 Inspector 实时观察）
    public int completedTrips = 0;         // 已完成搬运次数

    private Vector3[] waypoints;
    private int currentIndex = 0;
    private bool isBusy = false;           // 是否正在停站吊装
    private bool isCarrying = false;       // 是否正挂着晶圆盒

    private LineRenderer hoistLine;        // 自动生成的吊装钢索
    private float machineTopY = 2.3f;      // 晶圆盒放在机台顶部的高度
    private float carryOffsetY = 0.85f;    // 晶圆盒挂在天车正下方的距离

    void Start()
    {
        float y = transform.position.y;
        // 屋顶环形轨道 6 个关键点（包含 A、B 两台机台正上方停靠点）
        waypoints = new Vector3[]
        {
            new Vector3(-5f, y,  0f), // 0: MachineA 正上方（取货站）
            new Vector3(-5f, y,  3f), // 1: 左后拐角
            new Vector3( 5f, y,  3f), // 2: 右后拐角
            new Vector3( 5f, y,  0f), // 3: MachineB 正上方（放货站）
            new Vector3( 5f, y, -3f), // 4: 右前拐角
            new Vector3(-5f, y, -3f)  // 5: 左前拐角
        };

        SetupHoistLine();

        if (waferBox == null)
        {
            Debug.LogWarning("请把 Hierarchy 里的 WaferBox 拖到 OHT_Vehicle 的 Wafer Box 槽位里！");
        }
        else
        {
            waferBox.position = new Vector3(-5f, machineTopY, 0f);
        }

        currentState = "前往 A 机台取货";
    }

    void Update()
    {
        if (!isRunning) return;

        // 载货行驶时，让晶圆盒紧紧挂在天车正下方同步移动
        if (isCarrying && waferBox != null && !isBusy)
        {
            waferBox.position = transform.position + new Vector3(0f, -carryOffsetY, 0f);
            waferBox.rotation = transform.rotation;
        }

        // 停站吊装期间暂停往前开
        if (isBusy) return;

        Vector3 target = waypoints[currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        Vector3 dir = target - transform.position;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            if (currentIndex == 0 && !isCarrying && waferBox != null)
            {
                // 到达 A 机台且空车 -> 吊起晶圆盒
                StartCoroutine(PickUpRoutine());
            }
            else if (currentIndex == 3 && isCarrying && waferBox != null)
            {
                // 到达 B 机台且载货 -> 放下晶圆盒
                StartCoroutine(DropOffRoutine());
            }
            else
            {
                // 空车经过左前拐角时，模拟 A 机台又产出新晶圆盒等待搬运
                if (currentIndex == 5 && !isCarrying && waferBox != null)
                {
                    waferBox.position = new Vector3(-5f, machineTopY, 0f);
                    waferBox.rotation = Quaternion.identity;
                }
                currentIndex = (currentIndex + 1) % waypoints.Length;
            }
        }
    }

    // 取货动作：放绳 -> 抓取 -> 升起 -> 出发去 B 机台
    IEnumerator PickUpRoutine()
    {
        isBusy = true;
        currentState = "在 A 机台下放吊爪";

        Vector3 ohtBottom = transform.position + new Vector3(0f, -0.45f, 0f);
        Vector3 waferTop = waferBox.position + new Vector3(0f, 0.3f, 0f);

        hoistLine.enabled = true;
        Vector3 hookPos = ohtBottom;
        while (Vector3.Distance(hookPos, waferTop) > 0.02f)
        {
            if (isRunning)
                hookPos = Vector3.MoveTowards(hookPos, waferTop, hoistSpeed * Time.deltaTime);
            UpdateHoistLine(ohtBottom, hookPos);
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        currentState = "在 A 机台吊起晶圆盒";
        Vector3 carriedPos = transform.position + new Vector3(0f, -carryOffsetY, 0f);
        while (Vector3.Distance(waferBox.position, carriedPos) > 0.02f)
        {
            if (isRunning)
                waferBox.position = Vector3.MoveTowards(waferBox.position, carriedPos, hoistSpeed * Time.deltaTime);
            UpdateHoistLine(ohtBottom, waferBox.position + new Vector3(0f, 0.3f, 0f));
            yield return null;
        }

        hoistLine.enabled = false;
        isCarrying = true;
        currentState = "载货前往 B 机台";
        currentIndex = (currentIndex + 1) % waypoints.Length;
        isBusy = false;
    }

    // 放货动作：放低晶圆盒 -> 收绳 -> 统计次数+1 -> 空车返航
    IEnumerator DropOffRoutine()
    {
        isBusy = true;
        currentState = "在 B 机台下放晶圆盒";

        Vector3 ohtBottom = transform.position + new Vector3(0f, -0.45f, 0f);
        Vector3 dropPos = new Vector3(5f, machineTopY, 0f);

        hoistLine.enabled = true;
        while (Vector3.Distance(waferBox.position, dropPos) > 0.02f)
        {
            if (isRunning)
                waferBox.position = Vector3.MoveTowards(waferBox.position, dropPos, hoistSpeed * Time.deltaTime);
            UpdateHoistLine(ohtBottom, waferBox.position + new Vector3(0f, 0.3f, 0f));
            yield return null;
        }

        isCarrying = false;
        yield return new WaitForSeconds(0.2f);

        currentState = "在 B 机台收回吊爪";
        Vector3 hookPos = waferBox.position + new Vector3(0f, 0.3f, 0f);
        while (Vector3.Distance(hookPos, ohtBottom) > 0.02f)
        {
            if (isRunning)
                hookPos = Vector3.MoveTowards(hookPos, ohtBottom, hoistSpeed * Time.deltaTime);
            UpdateHoistLine(ohtBottom, hookPos);
            yield return null;
        }

        hoistLine.enabled = false;
        completedTrips++;
        Debug.Log($"[OHT调度] 已完成第 {completedTrips} 次晶圆搬运（A → B）！");

        currentState = "空车返回 A 机台";
        currentIndex = (currentIndex + 1) % waypoints.Length;
        isBusy = false;
    }

    void SetupHoistLine()
    {
        hoistLine = gameObject.AddComponent<LineRenderer>();
        hoistLine.positionCount = 2;
        hoistLine.startWidth = 0.06f;
        hoistLine.endWidth = 0.06f;
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            hoistLine.material = new Material(shader);
        }
        hoistLine.startColor = Color.white;
        hoistLine.endColor = Color.yellow;
        hoistLine.enabled = false;
    }

    void UpdateHoistLine(Vector3 top, Vector3 bottom)
    {
        hoistLine.SetPosition(0, top);
        hoistLine.SetPosition(1, bottom);
    }
}