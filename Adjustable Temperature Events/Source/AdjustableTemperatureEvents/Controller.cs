using System.Runtime;
using UnityEngine;
using Verse;

namespace AdjustableTemperatureEvents
{
    public class Controller : Mod
    {
        public static Settings Settings;

        public Controller(ModContentPack content)
          : base(content)
        {
            Controller.Settings = this.GetSettings<Settings>();
            Log.Message("Adjustable Temperature Events :: Initialized");
        }

        public override string SettingsCategory() => "Adjustable Temperature Events";

        public override void DoSettingsWindowContents(Rect canvas) => Controller.Settings.DoWindowContents(canvas);
    }
}
