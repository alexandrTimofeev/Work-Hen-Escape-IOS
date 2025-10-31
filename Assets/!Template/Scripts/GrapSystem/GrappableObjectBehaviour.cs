using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// Базовый класс всех захватываемых объектов.
/// </summary>
[CreateAssetMenu(fileName = "GrappableObjectBehaviour", menuName = "SGames/GrapSystem/GrappableObjectBehaviour")]
public class GrappableObjectBehaviour : ScriptableObject
{
    public string ID;
    [SerializeReference]
    public List<GrappableObjectBehaviourAction> behaviourActions;

    public T GetBehaviourAction<T>() where T : GrappableObjectBehaviourAction
    {
        foreach (var behaviourAction in behaviourActions)
        {
            T action = behaviourAction as T;
            if (action != null)
            {
                return action;
            }
        }
        return null;
    }
}

[System.Serializable]
public abstract class GrappableObjectBehaviourAction
{
    public string Title;
}
