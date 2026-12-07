using UnityEngine;

public class LifecycleLogger : MonoBehaviour
{
    // Per-frame events only log for this many frames after each enable,
    // so the Console doesn't fill up with thousands of lines.
    [SerializeField] private int framesToLog = 3;

    private int enabledAtFrame;

    void Awake()       => Log("Awake");
    void OnEnable()    { enabledAtFrame = Time.frameCount; Log("OnEnable"); }
    void Start()       => Log("Start");

    void FixedUpdate() { if (ShouldLogFrame()) Log("FixedUpdate"); }
    void Update()      { if (ShouldLogFrame()) Log("Update"); }
    void LateUpdate()  { if (ShouldLogFrame()) Log("LateUpdate"); }

    void OnDisable()   => Log("OnDisable");
    void OnDestroy()   => Log("OnDestroy");

    bool ShouldLogFrame() => Time.frameCount - enabledAtFrame < framesToLog;

    // Frame number + object name + event, e.g. "[f 12] Player: Update"
    void Log(string evt) => Debug.Log($"[f {Time.frameCount}] {name}: {evt}");
}