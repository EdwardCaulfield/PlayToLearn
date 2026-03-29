namespace MusicTrainer2
{
    public static class DebugLogger
    {
        public static void Log(string msg)
        {
            Android.Util.Log.Debug("PTL", msg);
        }
    }
}
