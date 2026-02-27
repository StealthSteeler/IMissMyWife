using HarmonyLib;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using Zorro.Core;

namespace IMissMyWife
{
    [HarmonyPatch(typeof(CharacterItems))]
    internal static class CharacterItemsPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("DoUsing")]
        internal static bool DoUsingPrefix(CharacterItems __instance, Character ___character)
        {
            if (!___character.data.currentItem) {
                return false;
            }
            if (BingBongState.blacklist.Contains<ushort>(___character.data.currentItem.itemID)) {
                return true;
            }
            if (BingBongState.accepted == ___character.data.currentItem.data.guid)
            {
                return true;
            }
            else return false;
        }
    }

    [HarmonyPatch(typeof(Action_AskBingBong))]
    internal static class Action_AskBingBongPatch 
    {
        [HarmonyPrefix]
        [HarmonyPatch("RunAction")]
        internal static bool RunActionReplacement(Action_AskBingBong __instance, int ___debug, Item ___item, float ___lastAsked)
        {
            int num = UnityEngine.Random.Range(0, __instance.responses.Length);
            if (__instance.debugCycle)
            {
                num = ___debug;
                ___debug++;
                if (___debug >= __instance.responses.Length)
                {
                    ___debug = 0;
                }
            }
            ___item.photonView.RPC("Ask", RpcTarget.All, new object[]
            {
                num,
                Time.time < ___lastAsked + 1f
            });
            if (Time.time > ___lastAsked + 1f)
            {
                ___lastAsked = Time.time;

            }

            ItemSlot offerslot = ___item.holderCharacter.player.GetItemSlot(BingBongState.offerslot);

            //Judgement Time
            
            if (!offerslot.IsEmpty() && !BingBongState.hasBeenOffered(offerslot.data.guid) && !BingBongState.blacklist.Contains<ushort>(offerslot.prefab.itemID)) {
                //BingBong said yes
                if (num <= 8 && num != 6)
                {
                    Main.log.LogMessage("Accepted");
                    BingBongState.accepted = offerslot.data.guid;
                }
                //BingBong said no
                else if (num >= 9 && num <= 17)
                {
                    Main.log.LogMessage("Denied");
                    offerslot.EmptyOut();
                }
                //BingBong's not sure
                else
                {
                    Main.log.LogMessage("Unsure");
                    BingBongState.unsure.Add(offerslot.data.guid);
                }
            }

            return false;
        }
    }
    [HarmonyPatch(typeof(Campfire))]
    internal static class CampfirePatch {
        [HarmonyPrefix]
        [HarmonyPatch("Interact")]
        internal static void InteractPrefix(Campfire __instance, Character interactor) {
            if (__instance.Lit && interactor.data.currentItem != null) {
                if (BingBongState.unsure.Contains(interactor.data.currentItem.data.guid)) {
                    BingBongState.unsure.Remove(interactor.data.currentItem.data.guid);
                }
            };
        }
    }
}
