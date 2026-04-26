using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Random = UnityEngine.Random;

using TheArchitect.Unity;
using System;

using DG.Tweening;

namespace ChickenRunning
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _mapPieces = new List<GameObject>();

        private List<GameObject> _spawnedPieces = new List<GameObject>();

        public void Initialize(int totalPreloadPieces, float pieceDistance)
        {
            for (int i = 0; i < totalPreloadPieces; i++)
            {
                SpawnNewPiece(pieceDistance);
            }
        }
        public void SpawnNewPiece(float pieceDistance)
        {
            float startX = _spawnedPieces.Count <= 0 ? 0 : _spawnedPieces[0].transform.localPosition.x;
            int randomeIndex = Random.Range(0, _mapPieces.Count);

            GameObject newPiece = _mapPieces[randomeIndex].Spawn(this.transform);
            newPiece.transform.localPosition = new Vector3(startX + pieceDistance * _spawnedPieces.Count, 0, 0);
            newPiece.transform.localRotation = Quaternion.identity;

            _spawnedPieces.Add(newPiece);
        }
        public void RecyclePiece(GameObject piece)
        {
            _spawnedPieces.Remove(piece);
            piece.Recycle();
        }
        public void CheckRecyclePiece(Transform player, float pieceDistance)
        {
            _spawnedPieces.ForEach(p =>
            {
                GameObject currentPiece = p;
                if (currentPiece.transform.localPosition.x <= player.transform.localPosition.x - pieceDistance * 2)
                {
                    RecyclePiece(currentPiece);
                    SpawnNewPiece(pieceDistance);
                }
            });
        }
        public void Move(MovingInput movingInput, float distance, float movingTime, Action<GameObject> onCompleted = null)
        {
            return;
            if (movingInput <= MovingInput.Backward)
            {
                _spawnedPieces.ForEach(p =>
                {
                    GameObject currentPiece = p;
                    float currentX = currentPiece.transform.localPosition.x;
                    currentPiece.transform
                        .DOLocalMoveX(currentX + (movingInput == MovingInput.Toward ? -1 : 1) * distance, movingTime)
                        .SetEase(Ease.Linear)
                        .OnComplete(() => 
                        {
                            onCompleted?.Invoke(currentPiece);
                        });
                });
            }
            else
            {
                _spawnedPieces.ForEach(p =>
                {
                    float currentZ = p.transform.localPosition.z;
                    p.transform
                        .DOLocalMoveZ(currentZ + (movingInput == MovingInput.Toward ? 1 : -1) * distance, movingTime)
                        .SetEase(Ease.Linear);
                });
            }
        }
    }
}
