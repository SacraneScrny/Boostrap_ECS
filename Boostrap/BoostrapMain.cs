using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using Logic.Boostrap.Enums;
using Logic.Boostrap.Utils;

using Unity.Entities;

using UnityEngine;

namespace Logic.Boostrap
{
    public class BoostrapMain : MonoBehaviour
    {
        public const string SystemLocationNamespace = "Logic";
        public List<BoostrapSystemsEnum> BoostrapOrder = new List<BoostrapSystemsEnum>();
        private static readonly List<uint> _dontActivateThisSystems = new List<uint>();
        private static readonly List<Type> systems = new List<Type>();
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartUp()
        {
            systems.Clear();
            _dontActivateThisSystems.Clear();
            systems.AddRange(SystemsUtils.GetISystemsFromNamespaces(SystemLocationNamespace));

            foreach (var system in systems)
            {
                var handle = World.DefaultGameObjectInjectionWorld.GetExistingSystem(system);
                if (!handle.Equals(default) && !handle.Equals(SystemHandle.Null))
                {
                    ref var state = ref World.DefaultGameObjectInjectionWorld.Unmanaged.ResolveSystemStateRef(handle);
                    if (!state.Enabled)
                    {
                        _dontActivateThisSystems.Add(BoostrapHash.StableHash(system.FullName));
                        continue;
                    }
                    state.Enabled = false;
                }
            }
        }
        
        private int framePassed = -1;
        private int currentSystem = 0;
        private void Update()
        {
            framePassed++;
            if (framePassed % 2 != 0) return;
            
            if (currentSystem >= BoostrapOrder.Count)
            {            
                foreach (var system in systems)
                {
                    var hash = BoostrapHash.StableHash(system.FullName);
                    if (_dontActivateThisSystems.Contains(hash))
                        continue;
                    var handle = World.DefaultGameObjectInjectionWorld.GetExistingSystem(system);
                    if (!handle.Equals(default) && !handle.Equals(SystemHandle.Null))
                    {
                        ref var state = ref World.DefaultGameObjectInjectionWorld.Unmanaged.ResolveSystemStateRef(handle);
                        state.Enabled = true;
                    }
                }
                //GeneratedEcsGroups.RegisterAll(World.DefaultGameObjectInjectionWorld);
                this.enabled = false;
                return;
            }

            foreach (var system in systems)
            {
                var hash = BoostrapHash.StableHash(system.FullName);
                if (hash != (uint)BoostrapOrder[currentSystem])
                    continue;
                if (_dontActivateThisSystems.Contains(hash))
                    continue;
                var handle = World.DefaultGameObjectInjectionWorld.GetExistingSystem(system);
                if (!handle.Equals(default) && !handle.Equals(SystemHandle.Null))
                {
                    ref var state = ref World.DefaultGameObjectInjectionWorld.Unmanaged.ResolveSystemStateRef(handle);
                    state.Enabled = true;
                    _dontActivateThisSystems.Add(hash);
                }
            }

            currentSystem++;
        }
    }
}