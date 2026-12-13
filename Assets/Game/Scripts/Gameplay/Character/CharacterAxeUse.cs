using System;
using UnityEngine;
using Zenject;
using Game.Scripts.Core;
using Game.Scripts.Gameplay.Views;

namespace Game.Scripts.Gameplay
{
    public class CharacterAxeUse : IInitializable, ITickable, IDisposable
    {
        private readonly IInputService _input;
        private readonly Transform _cameraTransform;
        private readonly Transform _axeTransform;
        private readonly CharacterCarryLog _carryLog;
        
        private readonly float _chopDistance = 2.5f;
        private readonly int _axeDamage = 25;

        // Настройки поворота при ударе
        private readonly Vector3 _swingEulerOffset = new Vector3(55f, -15f, 10f); // Угол удара (наклон вперед)
        private readonly float _swingDuration = 0.35f; // Длительность всего удара в секундах

        private Quaternion _initialAxeRot;
        private float _swingTimer;
        private bool _isSwinging;

        public CharacterAxeUse(
            IInputService input, 
            CharacterView characterView, 
            CharacterCarryLog carryLog)
        {
            _input = input;
            _cameraTransform = characterView.CameraTransform;
            _axeTransform = characterView.AxeModel != null ? characterView.AxeModel.transform : null;
            _carryLog = carryLog;

            _input.UseToolPressed += OnUseToolPressed;
        }

        public void Initialize()
        {
            if (_axeTransform != null)
            {
                _initialAxeRot = _axeTransform.localRotation;
            }
        }

        private void OnUseToolPressed()
        {
            // Блокируем, если несем бревно или топор еще не закончил предыдущий удар
            if (_carryLog.IsCarrying || _isSwinging) return;

            if (_cameraTransform == null)
            {
                Debug.LogError("ОШИБКА: CameraTransform не назначен в CharacterView!");
                return;
            }

            // Запускаем анимацию поворота топора
            _isSwinging = true;
            _swingTimer = 0f;

            // Проверяем попадание по дереву
            if (Physics.Raycast(_cameraTransform.position, _cameraTransform.forward, out RaycastHit hit, _chopDistance))
            {
                Tree tree = hit.collider.GetComponentInParent<Tree>();
                if (tree != null)
                {
                    tree.TakeDamage(_axeDamage);
                }
            }
        }

        public void Tick()
        {
            if (!_isSwinging || _axeTransform == null) return;

            _swingTimer += Time.deltaTime;
            float progress = _swingTimer / _swingDuration;

            if (progress >= 1f)
            {
                // Удар завершен — возвращаем топор в точное исходное положение
                _axeTransform.localRotation = _initialAxeRot;
                _isSwinging = false;
                return;
            }

            // Кривая удара: быстрый замах вперед и плавный возврат (через Sin от 0 до Pi)
            float swingCurve = Mathf.Sin(progress * Mathf.PI);
            Quaternion targetRot = _initialAxeRot * Quaternion.Euler(_swingEulerOffset);
            
            _axeTransform.localRotation = Quaternion.Slerp(_initialAxeRot, targetRot, swingCurve);
        }

        public void Dispose()
        {
            _input.UseToolPressed -= OnUseToolPressed;
        }
    }
}
