using UnityEngine;
using UnityEngine.InputSystem;

public class DemoRotateTwo : MonoBehaviour
{
    [SerializeField] private Transform eulerArrow;
    [SerializeField] private Transform rotateArrow;
    [SerializeField, Min(1f)] private float degreesPerSecond = 45f;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.wKey.isPressed) return;

        float step = degreesPerSecond * Time.deltaTime;

        Vector3 euler = eulerArrow.eulerAngles;
        euler.x += step;
        eulerArrow.eulerAngles = euler;

        rotateArrow.Rotate(Vector3.right, step, Space.Self);
    }
}
