using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Game
{
    public class ConfigManager : IDisposable
    {
        private Dictionary<RoleType, RoleData> roleDatas = new Dictionary<RoleType, RoleData>();

        public void Dispose()
        {
            roleDatas.Clear();
        }

        public RoleData GetRoleData(RoleType roleType)
        {
            if (roleDatas.TryGetValue(roleType, out RoleData roleData)) return roleData;

            string key = $"{ResAssetPaths.RoleDataResPath}/{roleType.ToString()}";
            RoleData loadRoleData = Resources.Load<RoleData>(key);

            if (loadRoleData == null)
            {
                Debug.LogError($"Load resources asset failed, path:{key}");
                return null;
            }

            roleDatas[roleType] = loadRoleData;

            return loadRoleData;
        }
    }

}