using IcyFlowers.Gestures;
using NUnit.Framework;

public class PointingGestureGateTests
{
    [Test] public void BriefPoseDoesNotFire()
    {
        var gate = new PointingGestureGate();
        Assert.IsFalse(gate.Sample(true, 0));
        Assert.IsFalse(gate.Sample(false, .10));
        Assert.IsFalse(gate.Sample(true, .11));
        Assert.IsTrue(gate.Sample(true, .26));
    }
    [Test] public void HoldingPoseFiresOnlyOnce()
    {
        var gate = new PointingGestureGate();
        gate.Sample(true, 0);
        Assert.IsTrue(gate.Sample(true, .15));
        Assert.IsFalse(gate.Sample(true, .5));
        Assert.IsFalse(gate.Sample(true, 10));
    }
    [Test] public void ShortTrackingDropDoesNotRetrigger()
    {
        var gate = new PointingGestureGate();
        gate.Sample(true, 0); gate.Sample(true, .15);
        gate.Sample(false, .2);
        Assert.IsFalse(gate.Sample(true, .25));
        Assert.IsFalse(gate.Sample(true, .6));
    }
    [Test] public void ReleaseThenStablePoseCanFireAgain()
    {
        var gate = new PointingGestureGate();
        gate.Sample(true, 0); gate.Sample(true, .15);
        gate.Sample(false, .2); gate.Sample(false, .4);
        Assert.IsFalse(gate.Sample(true, .5));
        Assert.IsTrue(gate.Sample(true, .65));
    }
    [Test] public void ResetAllowsNewHandAfterDisable()
    {
        var gate = new PointingGestureGate();
        gate.Sample(true, 0); gate.Sample(true, .15); gate.Reset();
        Assert.IsFalse(gate.Sample(true, 1));
        Assert.IsTrue(gate.Sample(true, 1.15));
    }
}
