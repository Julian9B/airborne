namespace Airborne.Core.Camera
{
    public static class CameraInputState
    {
        public static bool IsZoomBlocked { get; private set; }

        public static void SetZoomBlocked(bool isBlocked)
        {
            IsZoomBlocked = isBlocked;
        }
    }
}
