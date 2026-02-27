using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMissMyWife
{
    internal static class BingBongState
    {
        internal static byte offerslot = 0;
        internal static Guid accepted;
        internal static List<Guid> unsure = new List<Guid> { };

        internal static ushort[] blacklist = new ushort[] { 59 /*Passport*/, 6 /*Backpack*/, 13 /*Bing Bong*/, 124 /*Bing Bong Prop*/ };

        internal static bool hasBeenOffered(Guid guid) {
            return guid == accepted | unsure.Contains(guid);
        }
    }
}
