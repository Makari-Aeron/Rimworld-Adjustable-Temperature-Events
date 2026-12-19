using System;
using UnityEngine;
using Verse;

namespace AdjustableTemperatureEvents
{
    public class Settings : ModSettings
    {
        public static int ColdSnapMin = -23;
        public static int ColdSnapMax = -12;

        public static int HeatWaveMin = 10;
        public static int HeatWaveMax = 20;

        public void DoWindowContents(Rect canvas)
        {
            Listing_Standard listingStandard = new Listing_Standard
            {
                ColumnWidth = canvas.width,
            };
            listingStandard.Begin(canvas);
            listingStandard.Label("Minimum and Maximum temperature changes for Cold Snap and Heat Wave Events:");

            IntRange coldRange = new IntRange(Settings.ColdSnapMin, Settings.ColdSnapMax);
            listingStandard.Label(string.Format("Cold Snap (Min:{0}, Max:{1})", Settings.ColdSnapMin, Settings.ColdSnapMax));
            listingStandard.IntRange(ref coldRange, -50, 0);
            Settings.ColdSnapMin = coldRange.min;
            Settings.ColdSnapMax = coldRange.max;

            IntRange heatRange = new IntRange(Settings.HeatWaveMin, Settings.HeatWaveMax);
            listingStandard.Label(string.Format("Heat Wave (Min:{0}, Max:{1})", Settings.HeatWaveMin, Settings.HeatWaveMax));
            listingStandard.IntRange(ref heatRange, 0, 50);
            Settings.HeatWaveMin = heatRange.min;
            Settings.HeatWaveMax = heatRange.max;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref Settings.ColdSnapMin, "ColdSnapMin", -23, false);
            Scribe_Values.Look(ref Settings.ColdSnapMax, "ColdSnapMax", -12, false);
            Scribe_Values.Look(ref Settings.HeatWaveMin, "HeatWaveMin", 10, false);
            Scribe_Values.Look(ref Settings.HeatWaveMax, "HeatWaveMax", 20, false);
        }
    }
}
