using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PrismSoft.StateMachine
{
   interface IStateComponent
   {
      /// <summary>
      /// Called when entering the state.
      /// </summary>
      void OnStateEnter();

      /// <summary>
      /// Called when exiting the state.
      /// </summary>
      void OnStateExit();
   }
}
