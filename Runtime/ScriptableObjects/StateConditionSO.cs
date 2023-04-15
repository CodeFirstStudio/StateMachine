using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PrismSoft.StateMachine.ScriptableObjects
{
   public abstract class StateConditionSO : BaseSO
   {
      /// <summary>
      /// Will create a new custom <see cref="Condition"/> or use an existing one inside <paramref name="createdInstances"/>.
      /// </summary>
      internal Condition GetCondition(StateMachine stateMachine, bool expectedResult, Dictionary<ScriptableObject, object> createdInstances)
      {
         if (!createdInstances.TryGetValue(this, out var obj))
         {
            var condition = CreateCondition();
            condition._originSO = this;
            createdInstances.Add(this, condition);
            condition.Awake(stateMachine);

            obj = condition;
         }

         return new Condition(stateMachine, (StateCondition)obj, expectedResult);
      }
      protected abstract StateCondition CreateCondition();
   }


   public abstract class StateConditionSO<T> : StateConditionSO where T : StateCondition, new()
   {
      protected override StateCondition CreateCondition() => new T();
   }
}