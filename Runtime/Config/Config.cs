using System;
using Bastion.Core.Utilities;
using UnityEngine;
using Color = Bastion.Core.Utilities.Color;

namespace Bastion.Core.Config
{
    // [CreateAssetMenu(fileName = nameof(ExampleConfig), menuName = "Bastion/Configs/ExampleConfig")]
    public abstract class Config : ScriptableObject
    {
        public static T Load<T>(string path = null) where T : Config
        {
            var type = typeof(T);
            path ??= type.Name;
            var config = Resources.Load<T>(path);

            if (config != null)
                return config;

            var coloredName = LogUtility.Colorize(type.FullName, Color.Blue);
            var coloredPath = LogUtility.Colorize(path, Color.Blue);
            
            throw new NullReferenceException($"\"{coloredName}\" could not be located at path \"{coloredPath}\".");
        }
        
        protected static void LogMissingInspectorAssignment(string nameOfField)
        {
            var coloredName = LogUtility.Colorize(nameOfField, Color.Blue);
            Debug.LogWarning($"The field \"{coloredName}\" is missing. Please assign it in the inspector.");
        }
    }
}