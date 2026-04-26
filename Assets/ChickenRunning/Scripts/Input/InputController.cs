using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace ChickenRunning
{
    public class InputController : MonoBehaviour
    {
        private Stack<MovingInput> _movingInputs = new Stack<MovingInput>();
        private Action _onAddMovingInput;

        public Stack<MovingInput> MovingInputs => _movingInputs;

        private void Update() 
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                AddInput(MovingInput.Toward);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                AddInput(MovingInput.Backward);
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                AddInput(MovingInput.Left);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                AddInput(MovingInput.Right);
            }    
        }

        public void RegisterOnAddInput(Action onAddMovingInput)
        {
            _onAddMovingInput += onAddMovingInput;
        }
        private void AddInput(MovingInput movingInput)
        {
            _movingInputs.Push(movingInput);
            _onAddMovingInput?.Invoke();
        }
        public void PopInput() => _movingInputs.Pop();
        public MovingInput PeekInput() => _movingInputs.Peek();
        public int StackInputsCount() => _movingInputs.Count;
    }
}
