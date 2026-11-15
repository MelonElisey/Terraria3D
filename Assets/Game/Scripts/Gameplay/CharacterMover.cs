using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CharacterMover : ITickable
{
    private IInputService _input;
    private CharacterView _characterView;
    
    private float _maxSpeed;
    private float _jumpSpeed;
    
    private Vector3 _velocity;
    private float _gravity = 9.81f;

    public CharacterMover(IInputService input, CharacterView characterView)
    {
        _input = input;
        _characterView = characterView;
        _input.JumpPressed += Jump;
        
        _maxSpeed = _characterView.MaxSpeed;
        _jumpSpeed = _characterView.JumpSpeed;
    }
    
    public void Jump()
    {
        if (_characterView.CharacterController.isGrounded == false)
            return;
        _velocity.y = _jumpSpeed;
    }
    
    private void Move()
    {
        _velocity = _characterView.CharacterController.transform.TransformDirection(_velocity);
        _characterView.CharacterController.Move(_velocity * Time.deltaTime);
    }


    public void Tick()
    {
        Move();
    }
}
