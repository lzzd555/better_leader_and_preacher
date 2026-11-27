using RimWorld;
using Verse;
using UnityEngine;

namespace BLAP
{
    /// <summary>模组设置。写在存档级的 ModSettings 里，随档保存。</summary>
    public class BLAPModSettings : ModSettings
    {
        /// <summary>兼任是否继承被兼任职位的工作禁用（roleDisabledWorkTags）。</summary>
        public bool emulationInheritsDisabledWork = true;

        /// <summary>是否输出高频/诊断调试日志（默认关闭）。</summary>
        public bool enableDebugLogging = false;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref emulationInheritsDisabledWork, "BLAP_emulationInheritsDisabledWork", true);
            Scribe_Values.Look(ref enableDebugLogging, "BLAP_enableDebugLogging", false);
            base.ExposeData();
        }
    }
}

namespace BLAP
{
    public partial class BetterLeaderAndPreacherMod
    {
        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard();
            list.Begin(inRect);
            list.CheckboxLabeled("BLAP_SettingsInheritDisabledWork".Translate(),
                ref Settings.emulationInheritsDisabledWork,
                "BLAP_SettingsInheritDisabledWorkTip".Translate());
            list.CheckboxLabeled("BLAP_SettingsDebugLogging".Translate(),
                ref Settings.enableDebugLogging,
                "BLAP_SettingsDebugLoggingTip".Translate());
            list.Gap(12f);
            list.Label("BLAP_SettingsNote".Translate());
            list.End();
        }

        public override string SettingsCategory()
        {
            return "Better Leader and Moral Guide 更好的领袖和传道者";
        }
    }
}
