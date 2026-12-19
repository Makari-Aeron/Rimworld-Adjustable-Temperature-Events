using RimWorld;
using System;
using Verse;

namespace AdjustableTemperatureEvents
{
    public class ColdSnap : GameCondition
    {
        private int tempC = 0;

        public override float TemperatureOffset()
        {
            if (tempC == 0)
            {
                Random r = new Random(Find.TickManager.TicksGame);

                tempC = r.Next(Settings.ColdSnapMin, Settings.ColdSnapMax);

                int tempF = (int)Math.Round(tempC * 1.8, 0);

                Log.Message(string.Format("Cold Snap temperature offset: {0}C ({1}F)", tempC.ToString(), tempF.ToString()));
            }

            return GameConditionUtility.LerpInOutValue(this, 12000, tempC);
        }
    }
}