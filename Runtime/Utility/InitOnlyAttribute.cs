using System;
using UnityEngine;

namespace CFS.StateMachine
{
    [AttributeUsage(AttributeTargets.Field)]
    public class InitOnlyAttribute : PropertyAttribute { }
}
