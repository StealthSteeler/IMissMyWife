using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;
using BepInEx;
using BepInEx.Logging;

namespace IMissMyWife
{
    
    
    [BepInPlugin(GUID,Name,Version)]
    [HarmonyPatch(typeof(Item))]
    public class Main : BaseUnityPlugin
    {
        const string GUID = "peak.stealthsteeler.imissmywife";
        const string Name = "IMissMyWife";
        const string Version = "0.1";

        internal static ManualLogSource log;
        private void Awake() {
            Logger.LogInfo("I miss my wife");
            log = Logger;
            Harmony harmony = new Harmony(GUID);
            harmony.PatchAll();
        }
    }
}
