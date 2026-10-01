using HarmonyLib;
using ResoniteModLoader;

namespace FixApiConnectionLeaks
{
    public class FixApiConnectionLeaks : ResoniteMod
    {
        public override string Name => "FixApiConnectionLeaks";
        public override string Author => "hantabaru1014";
        public override string Version => "1.0.0";
        public override string Link => "https://github.com/hantabaru1014/FixApiConnectionLeaks";

        public override void OnEngineInit()
        {
            // SkyFrost の HttpClient は Engine.InitializeSkyFrost で作られる。
            // OnEngineInit はそれより前 (InitializeFrooxEngine 中) に呼ばれるので、ここで CreateHttpClient にパッチを当てておけば全ての HttpClient に効く。
            new Harmony("dev.baru.resonite.FixApiConnectionLeaks").PatchAll();
        }
    }
}
