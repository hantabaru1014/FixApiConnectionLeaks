using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using ResoniteModLoader;
using SkyFrost.Base.Utility;

namespace FixApiConnectionLeaks
{
    /// <summary>
    /// HttpClientUtilities.CreateHttpClient が HttpClient を生成する直前に handler を
    /// RetryableResponseBufferingHandler で包む。
    /// SkyFrostInterface の ApiClient.Client / SafeHttpClient はどちらもここで作られる。
    /// </summary>
    [HarmonyPatch(typeof(HttpClientUtilities), nameof(HttpClientUtilities.CreateHttpClient))]
    class HttpClientUtilitiesPatch
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = instructions.ToList();
            var httpClientCtor = AccessTools.Constructor(typeof(HttpClient), new[] { typeof(HttpMessageHandler) });
            var wrapHandler = AccessTools.Method(typeof(HttpClientUtilitiesPatch), nameof(WrapHandler));

            var targets = codes.Where(c => c.opcode == OpCodes.Newobj && c.operand is ConstructorInfo ctor && ctor == httpClientCtor).ToList();
            if (targets.Count != 1)
            {
                ResoniteMod.Error($"Expected exactly one `new HttpClient(HttpMessageHandler)` in CreateHttpClient, found {targets.Count}. Patch skipped.");
                return codes;
            }

            // new HttpClient(handler) -> new HttpClient(WrapHandler(handler))
            // 既存の newobj 命令を call に書き換えてから newobj を後ろへ足すことで、元の命令への分岐 (ラベル) があっても必ずフックを通す。
            var callWrap = targets[0];
            var index = codes.IndexOf(callWrap);
            callWrap.opcode = OpCodes.Call;
            callWrap.operand = wrapHandler;
            codes.Insert(index + 1, new CodeInstruction(OpCodes.Newobj, httpClientCtor));

            ResoniteMod.Msg("Patched HttpClientUtilities.CreateHttpClient");
            return codes;
        }

        static HttpMessageHandler WrapHandler(HttpMessageHandler handler)
        {
            return new RetryableResponseBufferingHandler(handler);
        }
    }
}
