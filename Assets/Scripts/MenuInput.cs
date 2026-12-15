using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>Keep mouse clicks working if Unity switches input backends after the first scene import.</summary>
[DefaultExecutionOrder(-500)]
[RequireComponent(typeof(EventSystem))]
public sealed class MenuInput : MonoBehaviour
{
    private void Awake()
    {
#if ENABLE_INPUT_SYSTEM
        var legacy = GetComponent<StandaloneInputModule>();
        if (legacy != null) legacy.enabled = false;
        var active = GetComponent<InputSystemUIInputModule>();
        if (active == null) active = gameObject.AddComponent<InputSystemUIInputModule>();
#else
        var active = GetComponent<StandaloneInputModule>();
        foreach (var other in GetComponents<BaseInputModule>())
            if (other != active) other.enabled = false;
        if (active == null) active = gameObject.AddComponent<StandaloneInputModule>();
#endif
        active.enabled = true;
    }
}
