using UnityEngine;
using System.Collections.Generic;

namespace ClubBlackout {
    [CreateAssetMenu(fileName = "RoleSpriteDatabase", menuName = "ClubBlackout/Role Sprite Database")]
    public class RoleSpriteDatabase : ScriptableObject {
        [System.Serializable]
        public class Entry { public RoleType role; public Sprite sprite; }
        public Entry[] entries;

        private Dictionary<RoleType, Sprite> _lookup;

        public Sprite GetSprite(RoleType role) {
            if (_lookup == null) {
                InitializeLookup();
            }
            if (_lookup != null && _lookup.TryGetValue(role, out Sprite sprite)) {
                return sprite;
            }
            return null;
        }

        private void InitializeLookup() {
            _lookup = new Dictionary<RoleType, Sprite>();
            if (entries == null) return;
            for (int i = 0; i < entries.Length; i++) {
                if (entries[i] != null && !_lookup.ContainsKey(entries[i].role)) {
                    _lookup[entries[i].role] = entries[i].sprite;
                }
            }
        }
    }
}