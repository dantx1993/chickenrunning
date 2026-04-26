using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TheArchitect.Unity;

namespace ChickenRunning
{
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField] private MapController _mapController;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private InputController _inputController;

        [SerializeField] private float _jumpingHeight;
        [SerializeField] private float _distance;
        [SerializeField] private float _movingTime;

        [SerializeField] private float _pieceDistance = 20;
        [SerializeField] private int _totalPreloadPieces = 5;

        private bool _isPlayerMoving = false;

        private void Awake() 
        {
            _inputController.RegisterOnAddInput(OnAddInput);
            _mapController.Initialize(_totalPreloadPieces, _pieceDistance);
        }

        private void OnAddInput()
        {
            if(!_isPlayerMoving && _inputController.StackInputsCount() > 0)
            {
                _isPlayerMoving = true;
                _playerController.Move(_inputController.PeekInput(), _jumpingHeight, _movingTime, _distance, OnPlayerMoveCompleted);
                _mapController.Move(_inputController.PeekInput(), _distance, _movingTime, OnRecylePiece);
            }
        }
        private void OnPlayerMoveCompleted()
        {
            _inputController.PopInput();
            if (_inputController.StackInputsCount() > 0)
            {
                _playerController.Move(_inputController.PeekInput(), _jumpingHeight, _movingTime, _distance, OnPlayerMoveCompleted);
                _mapController.Move(_inputController.PeekInput(), _distance, _movingTime, OnRecylePiece);
            }
            else
            {
                _isPlayerMoving = false;
            }
            _mapController.CheckRecyclePiece(_playerController.transform, _pieceDistance);
        }
        private void OnRecylePiece(GameObject piece)
        {
            if(piece.transform.localPosition.x > -_pieceDistance * 2) return;
            _mapController.RecyclePiece(piece);
            _mapController.SpawnNewPiece(_pieceDistance);
        }
    }
}
