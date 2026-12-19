using System.Diagnostics;
using Verse;

namespace AdjustableTemperatureEvents
{
    public static class Logger
    {
        public static string Identifier => "Adustable Temperature Events";

        public static string FormatMessage(string msg) => Logger.Identifier + " :: " + msg;

        [Conditional("DEBUG")]
        public static void Debug(string msg) => Log.Message(Logger.FormatMessage(msg));

        [Conditional("TRACE")]
        public static void Trace(string msg) => Log.Error(Logger.FormatMessage(msg));

        public static void Error(string msg) => Log.Error(Logger.FormatMessage(msg));

        public static void Message(string msg) => Log.Message(Logger.FormatMessage(msg));
    }
}
