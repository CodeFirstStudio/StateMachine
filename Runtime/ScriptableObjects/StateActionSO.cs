using System.Collections.Generic;
using UnityEngine;

namespace PrismSoft.StateMachine.ScriptableObjects
{
    public abstract class StateActionSO : BaseSO
    {
        /// <summary>
        /// Will create a new custom <see cref="StateAction"/> or return an existing one inside <paramref name="createdInstances"/>
        /// </summary>
        internal StateAction GetAction(StateMachine stateMachine, ref Dictionary<ScriptableObject, object> createdInstances)
        {
            if (createdInstances.TryGetValue(this, out var obj))
            {
                return (StateAction)obj;
            }

            var action = CreateAction();
            action._originSO = this;
            action.Awake(stateMachine);

            createdInstances.Add(this, action);

            return action;
        }

        protected abstract StateAction CreateAction();
    }

    public abstract class StateActionSO<T> : StateActionSO where T : StateAction, new()
    {
        protected override StateAction CreateAction() => new T();
    }
}
