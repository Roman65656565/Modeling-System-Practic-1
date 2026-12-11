using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    public sealed class RotationOrderDemo : MonoBehaviour
    {
        [SerializeField] private Transform pitchThenYaw;
        [SerializeField] private Transform yawThenPitch;
        [SerializeField, Range(0f, 180f)] private float angle = 90f;

        private void Awake()
        {
            if (pitchThenYaw == null || yawThenPitch == null)
            {
                Debug.LogError("Назначьте два Transform в RotationOrderDemo.", this);
                
                enabled = false;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.digit1Key.wasPressedThisFrame) Apply();
            if (keyboard.digit0Key.wasPressedThisFrame) ResetBoth();
            if (keyboard.digit3Key.wasPressedThisFrame) CheckUnityEulerOrder();
        }

        private void Apply()
        {
            Quaternion pitch = Quaternion.AngleAxis(angle, Vector3.right);
            Quaternion yaw = Quaternion.AngleAxis(angle, Vector3.up);

            pitchThenYaw.rotation = pitch * yaw;
            yawThenPitch.rotation = yaw * pitch;

            Debug.Log($"pitch * yaw: forward = {pitchThenYaw.forward:F2}");
            Debug.Log($"yaw * pitch: forward = {yawThenPitch.forward:F2}");
        }

        private void ResetBoth()
        {
            pitchThenYaw.rotation = Quaternion.identity;
            yawThenPitch.rotation = Quaternion.identity;
        }

        private void CheckUnityEulerOrder()
        {
            Vector3 euler = new Vector3(30f, 45f, 60f);
            Quaternion fromUnity = Quaternion.Euler(euler);
            Quaternion manual = Quaternion.AngleAxis(euler.y, Vector3.up)
                * Quaternion.AngleAxis(euler.x, Vector3.right)
                * Quaternion.AngleAxis(euler.z, Vector3.forward);

            float difference = Quaternion.Angle(fromUnity, manual);
            Debug.Log($"Euler(30,45,60) и Y·X·Z отличаются на {difference:F4}°");
        }
    }
}