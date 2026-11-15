using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInputService
{
    public event Action JumpPressed;
    public event Action UseStarted;
    public event Action UseStopped;
    
    public Vector2 Direction { get; }
    public bool IsUsing { get;}
}
