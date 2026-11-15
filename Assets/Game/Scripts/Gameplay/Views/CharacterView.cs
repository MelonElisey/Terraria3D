using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterView : MonoBehaviour
{
    [field: SerializeField] public CharacterController CharacterController { get; private set; }
    [field: SerializeField] public float MaxSpeed { get; private set; } = 2.5f;
    [field: SerializeField] public float JumpSpeed { get; private set; } = 3.0f;
    [field: SerializeField] public float ReachDistance { get; private set; } = 3.0f;
    [field: SerializeField] public LayerMask InteractableLayer { get; private set; }
}
