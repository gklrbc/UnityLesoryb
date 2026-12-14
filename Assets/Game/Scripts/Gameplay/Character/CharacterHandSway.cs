using UnityEngine;
using Zenject;
using Game.Scripts.Core;
using Game.Scripts.Gameplay.Views;

namespace Game.Scripts.Gameplay
{
    public class CharacterHandSway : IInitializable, ITickable
    {
        private readonly IInputService _input;
        private readonly Transform _handContainer;
        private readonly CharacterController _characterController;

        private readonly float _bobFrequency = 9f;
        private readonly float _bobHorizontal = 0.03f;
        private readonly float _bobVertical = 0.025f;
        private readonly float _tiltAngle = 2.5f;
        private readonly float _smoothSpeed = 8f;

        private Vector3 _initialLocalPos;
        private Quaternion _initialLocalRot;
        private float _bobTimer;

        public CharacterHandSway(IInputService input, CharacterView characterView)
        {
            _input = input;
            _handContainer = characterView.HandContainer;
            _characterController = characterView.CharacterController;
        }

        public void Initialize()
        {
            if (_handContainer == null) return;

            _initialLocalPos = _handContainer.localPosition;
            _initialLocalRot = _handContainer.localRotation;
        }

        public void Tick()
        {
            if (_handContainer == null) return;

            Vector2 moveInput = _input.Direction;
            bool isMoving = moveInput.sqrMagnitude > 0.01f && 
                            (_characterController == null || _characterController.isGrounded);

            Vector3 targetPos = _initialLocalPos;
            Quaternion targetRot = _initialLocalRot;

            if (isMoving)
            {
                _bobTimer += Time.deltaTime * _bobFrequency;

                float offsetX = Mathf.Cos(_bobTimer * 0.5f) * _bobHorizontal;
                float offsetY = Mathf.Abs(Mathf.Sin(_bobTimer)) * _bobVertical;

                targetPos += new Vector3(offsetX, -offsetY, 0f);

                float tiltZ = -moveInput.x * _tiltAngle;
                targetRot *= Quaternion.Euler(0f, 0f, tiltZ);
            }
            else
            {
                _bobTimer = 0f;
            }

            float lerpFactor = 1f - Mathf.Exp(-_smoothSpeed * Time.deltaTime);
            _handContainer.localPosition = Vector3.Lerp(_handContainer.localPosition, targetPos, lerpFactor);
            _handContainer.localRotation = Quaternion.Slerp(_handContainer.localRotation, targetRot, lerpFactor);
        }
    }
}
