using System;
using System.Collections.Generic;
using UnityEngine;

using DG.Tweening;
using Unity.VisualScripting;

namespace ChickenRunning
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;

        public void Move(MovingInput movingInput, float jumpingHeight, float movingTime, float distance, Action onCompleted = null)
        {
            // _rigidbody.useGravity = false;
            float currentY = this.transform.localPosition.y;
            this.transform
                .DOLocalMoveY(currentY + jumpingHeight, movingTime / 2)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    this.transform
                        .DOMoveY(currentY, movingTime / 2)
                        .SetEase(Ease.Linear)
                        .OnComplete(() =>
                        {
                            // _rigidbody.useGravity = true;
                            onCompleted?.Invoke();
                        });
                });
            if (movingInput <= MovingInput.Backward)
            {
                float currentX = this.transform.localPosition.x;
                this.transform
                        .DOLocalMoveX(currentX + (movingInput == MovingInput.Toward ? 1 : -1) * distance, movingTime)
                        .SetEase(Ease.Linear);
            }
            else
            {
                float currentZ = this.transform.localPosition.z;
                this.transform
                        .DOLocalMoveZ(currentZ + (movingInput == MovingInput.Left ? 1 : -1) * distance, movingTime)
                        .SetEase(Ease.Linear);
            }
        }
    }
}