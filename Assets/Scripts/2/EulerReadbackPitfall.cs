using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    public sealed class EulerReadbackPitfall : MonoBehaviour
    {
        [SerializeField] private Transform eulerArrow;
        [SerializeField] private Transform rotateArrow;
        [SerializeField, Min(1f)] private float degreesPerSecond = 45f;

        private void Awake()
        {
            if (eulerArrow == null || rotateArrow == null)
            {
                Debug.LogError("Назначьте два Transform в EulerReadbackPitfall.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            Vector3 readBack = Quaternion.Euler(100f, 0f, 0f).eulerAngles;
            Debug.Log($"Записали (100, 0, 0), прочитали {readBack:F1}");
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.wKey.isPressed) return;

            float step = degreesPerSecond * Time.deltaTime;

            // Ошибка: читаем углы, прибавляем, записываем обратно.
            Vector3 euler = eulerArrow.eulerAngles;
            euler.x += step;
            eulerArrow.eulerAngles = euler;

            // Верно: добавляем поворот вокруг локальной оси X.
            rotateArrow.Rotate(Vector3.right, step, Space.Self);
        }
    }
}