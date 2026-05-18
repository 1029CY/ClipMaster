using System.Threading;

namespace ClipMaster
{
    internal static class SingleInstance
    {
        private static Mutex _mutex;

        public static bool TryStart()
        {
            _mutex = new Mutex(true, "ClipMaster_SingleInstance", out bool createdNew);
            return createdNew;
        }
    }
}
