using System;
using UnityEngine;
using Game.Scripts.Core;
using Game.Scripts.Gameplay.Views;

namespace Game.Scripts.Gameplay
{
    public class CharacterCarryLog : IDisposable
    {
        private readonly IInputService input;
        private readonly CharacterView characterView;
        private readonly Transform cameraTransform;
        private readonly Transform holdPoint;

        private readonly float interactDistance = 2.5f;
        private readonly float throwForce = 8f;

        private WoodLog carriedLog;

        public bool IsCarrying => carriedLog != null;

        public CharacterCarryLog(IInputService input, CharacterView characterView)
        {
            this.input = input;
            this.characterView = characterView;
            cameraTransform = characterView.CameraTransform;
            holdPoint = characterView.HoldPoint;

            this.input.UseObjPressed += OnUseObjPressed;
        }

        private void OnUseObjPressed()
        {
            if (carriedLog != null)
            {
                ThrowLog();
                return;
            }

            TryPickUpLog();
        }

        private void TryPickUpLog()
        {
            if (cameraTransform == null || holdPoint == null)
            {
                Debug.LogError("ОШИБКА: CameraTransform или HoldPoint не назначены в CharacterView!");
                return;
            }

            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactDistance))
            {
                WoodLog log = hit.collider.GetComponentInParent<WoodLog>();
                if (log != null)
                {
                    carriedLog = log;
                    carriedLog.PickUp(holdPoint);
                    characterView.SetAxeVisible(false);
                }
            }
        }

        private void ThrowLog()
        {
            Vector3 force = (cameraTransform.forward + Vector3.up * 0.2f).normalized * throwForce;
            
            carriedLog.Drop(force);
            carriedLog = null;
            characterView.SetAxeVisible(true);
        }

        public void Dispose()
        {
            input.UseObjPressed -= OnUseObjPressed;
        }
    }
}
