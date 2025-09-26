using System;
using UnityEngine;
using UnityEngine.Events;

namespace EzLerp
{
    [Serializable]
    public class LerpBetweenSettings<T>
    {
        [Header("Values")]
        [field: SerializeField] public T InitialValue { get; private set; }
        [field: SerializeField] public T FinalValue { get; private set; }
    
        [Header("Timing")]
        [field: SerializeField] public float Duration { get; private set; }
        [field: SerializeField] public float StartDelay { get; private set; }
        [field: SerializeField] public float EndDelay { get; private set; }
        [field: SerializeField] public Ease Ease { get; private set; } = Ease.Linear;

        [Header("Events")]
        [field: SerializeField] public UnityEvent OnStart { get; private set; }
        [field: SerializeField] public UnityEvent OnEnd { get; private set; }
    }
}
