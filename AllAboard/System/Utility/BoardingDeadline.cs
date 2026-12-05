namespace AllAboard.System.Utility
{
    internal static class BoardingDeadline
    {
        internal static bool IsExceeded(uint frame, uint departureFrame, uint minutes)
        {
            // Zero means no departure is scheduled. Signed modular subtraction
            // distinguishes a future departure and supports the uint frame wrap.
            if (departureFrame == 0) return false;
            int elapsed = unchecked((int)(frame - departureFrame));
            return elapsed > 0 && (ulong)elapsed * 90 > (ulong)minutes * 16384;
        }
    }
}
