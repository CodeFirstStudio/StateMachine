using UnityEngine;

namespace PrismSoft.StateMachine.ScriptableObjects
{
    /// <summary>
    /// Base class for ScriptableObjects that need a public description field.
    /// </summary>
    public class BaseSO : ScriptableObject
    {
        [TextArea, SerializeField] private string description;

        public string GetDescription()
        {
            return description ?? string.Empty;
        }
    }
}