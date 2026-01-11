using System.Collections.Generic;
using UnityEngine;

namespace Bastion.Core.Utilities
{
    public static class DebugOverlay
    {
        private static readonly Dictionary<string, string> _entries = new();
        
#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            Clear();
        }
#endif

        internal static IReadOnlyDictionary<string, string> Entries => _entries;

        public static void Set(string key, string value)
            => _entries[key] = value;

        public static void Remove(string key)
            => _entries.Remove(key);

        public static void Clear()
            => _entries.Clear();
    }

}