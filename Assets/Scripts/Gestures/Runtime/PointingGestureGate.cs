using System;

namespace IcyFlowers.Gestures
{
    /// <summary>A stable pose fires once, then must be released before it can fire again.</summary>
    public sealed class PointingGestureGate
    {
        readonly double holdSeconds, releaseSeconds;
        double candidateSince = -1, releasedSince = -1;
        bool latched;

        public PointingGestureGate(double holdSeconds = .15, double releaseSeconds = .12)
        {
            this.holdSeconds = Math.Max(0, holdSeconds);
            this.releaseSeconds = Math.Max(0, releaseSeconds);
        }

        public bool Sample(bool pointingUp, double now)
        {
            if (!pointingUp)
            {
                candidateSince = -1;
                if (releasedSince < 0) releasedSince = now;
                if (now - releasedSince >= releaseSeconds) latched = false;
                return false;
            }
            // A release long enough between samples also rearms the pose.
            if (releasedSince >= 0 && now - releasedSince >= releaseSeconds) latched = false;
            releasedSince = -1;
            if (latched) return false;
            if (candidateSince < 0) candidateSince = now;
            if (now - candidateSince + 1e-9 < holdSeconds) return false;
            latched = true;
            return true;
        }

        public void Reset()
        {
            candidateSince = releasedSince = -1;
            latched = false;
        }
    }
}
