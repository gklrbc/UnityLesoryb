using UnityEngine;

namespace Game.Scripts.Gameplay
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class WoodLog : MonoBehaviour
    {
        [Header("Настройки переноски")]
        [SerializeField] private float _positionSmoothSpeed = 12f; // Скорость подтягивания позиции (меньше = тяжелее бревно)
        [SerializeField] private float _rotationSmoothSpeed = 10f; // Скорость доворота

        private Rigidbody _rb;
        private Collider _collider;
        private Transform _targetHoldPoint;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
        }

        public void PickUp(Transform holdPoint)
        {
            _targetHoldPoint = holdPoint;

            _rb.isKinematic = true;
            _collider.enabled = false;
            
            // Не делаем SetParent, чтобы сохранить независимость и плавность движения
            transform.SetParent(null);
        }

        public void Drop(Vector3 throwForce)
        {
            _targetHoldPoint = null;

            _collider.enabled = true;
            _rb.isKinematic = false;

            _rb.AddForce(throwForce, ForceMode.Impulse);
        }

        private void LateUpdate()
        {
            if (_targetHoldPoint == null) return;

            // Плавное сглаживание позиции (используем Exp-формулу, чтобы скорость не зависела от FPS)
            float posLerp = 1f - Mathf.Exp(-_positionSmoothSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, _targetHoldPoint.position, posLerp);

            // Плавное сглаживание поворота
            float rotLerp = 1f - Mathf.Exp(-_rotationSmoothSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetHoldPoint.rotation, rotLerp);
        }
    }
}