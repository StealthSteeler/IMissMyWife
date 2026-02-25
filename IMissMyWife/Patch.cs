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
    [HarmonyPatch(typeof(Item))]
    internal class Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch("FinishCastPrimary")]
        [HarmonyPatch("FinishCastSecondary")]
        static bool Prefix(Item __instance, ref Character ____holderCharacter)
        {
            __instance.finishedCast = true;
            __instance.lastFinishedCast = Time.time;
            AccessTools.Property(typeof(Item), "castProgress").SetValue(__instance, 0f); //what the fuck is a property

            //find Bing Bong
            bool bingBongFound = false;
            
            //get Bing Bong from inventory
            for (int i = 0; i < 3; i++) {
                if (____holderCharacter.player.itemSlots[i].prefab != null && ____holderCharacter.player.itemSlots[i].prefab.GetName() == "BING BONG")
                {
                    bingBongFound = true;
                    break;
                }
            }

            //If no Bing Bong then no IMissMyWife (also some Exceptions)
            string itemName = __instance.GetName();
            if (!bingBongFound | itemName == "BING BONG" | itemName == "BACKPACK")
            {
                return true;
            }

            int number = UnityEngine.Random.Range(0, 26);

            GameObject tempBong = PhotonNetwork.Instantiate("0_Items/BingBong", __instance.transform.position, Quaternion.identity, 0, null);

            BingBongMouth tempMouth = tempBong.GetComponent<BingBongMouth>();
            Item itemBong = tempBong.GetComponent<Item>();

            //local

            //required for bingbong to speak
            itemBong.holderCharacter = ____holderCharacter;

            //so you can't pick him up
            itemBong.itemState = ItemState.Held;

            //so you can't collide with him
            AccessTools.Method(typeof(Item), "SetColliders").Invoke(itemBong, new object[] { false, true, false });

            itemBong.photonView.RPC("SetKinematicRPC", RpcTarget.All, new object[] {
                true,
                __instance.transform.position,
                Quaternion.identity
            });

            itemBong.photonView.RPC("Ask", RpcTarget.All, new object[] { 
                number,
                false
            });

            Task.Run(async () =>
            {
                await Task.Delay(5000); // wait clip length seconds
                itemBong.StartCoroutine(itemBong.ConsumeDelayed(true));    //delete tempBong
            });

            /*
            BingBongMouth bingBongMouth = tempBong.GetComponent<BingBongMouth>();
            GameObject tempAudio = new GameObject("bingaudio", typeof(AudioSource));
          
            tempAudio.GetComponent<AudioSource>().PlayOneShot(bingBongMouth.action.responses[number].sfx.clips[0]);
            PhotonNetwork.Destroy(tempBong);
            GameObject.Destroy(tempAudio, 5);
            */

            //BingBong said yes
            if (number <= 8 && number != 6)
            {
                return true;
            }
            //BingBong said no
            else if (number >= 9 && number <= 17)
            {
                __instance.StartCoroutine(__instance.ConsumeDelayed(true)); //delete item
                return false;
            }
            //BingBong's not sure
            else
            {
                return false;
            }
        }
    }
}
