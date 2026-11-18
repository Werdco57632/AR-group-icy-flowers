using System.Collections;
using IcyFlowers.Gestures;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UpwardGustTests
{
    GameObject player;
    Rigidbody body;
    UpwardGust gust;
    [SetUp] public void SetUp()
    {
        Time.timeScale = 1;
        player = new GameObject("Gust physics test", typeof(Rigidbody), typeof(CapsuleCollider));
        body = player.GetComponent<Rigidbody>();
        body.position = new Vector3(1000, 1000, 0);
        gust = player.AddComponent<UpwardGust>();
    }
    [TearDown] public void TearDown() { Time.timeScale = 1; Object.Destroy(player); }
    [Test] public void LaunchPreservesLateralMotionAndStopsFalling()
    {
        body.linearVelocity = new Vector3(4,-8,2);
        Assert.IsTrue(gust.TryActivate());
        Assert.That(body.linearVelocity.x, Is.EqualTo(4));
        Assert.That(body.linearVelocity.z, Is.EqualTo(2));
        Assert.That(body.linearVelocity.y, Is.GreaterThan(0));
        Assert.IsFalse(gust.TryActivate());
    }
    [Test] public void PausedDisabledOrDeadPlayerCannotActivate()
    {
        Time.timeScale = 0; Assert.IsFalse(gust.TryActivate()); Time.timeScale = 1;
        body.isKinematic = true; Assert.IsFalse(gust.TryActivate()); body.isKinematic = false;
        player.GetComponent<Collider>().enabled = false; Assert.IsFalse(gust.TryActivate());
    }
    [UnityTest] public IEnumerator GustLiftsCapsSpeedAndExpires()
    {
        Assert.IsTrue(gust.TryActivate());
        float start = body.position.y;
        for (int i = 0; i < 40; i++)
        {
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity.y, Is.LessThanOrEqualTo(10.001f));
        }
        Assert.That(body.position.y - start, Is.GreaterThan(3));
        Assert.IsFalse(gust.IsActive);
        Assert.IsFalse(gust.TryActivate(), "Cooldown must outlast the visible gust.");
    }
    [UnityTest] public IEnumerator DisabledColliderCancelsLift()
    {
        gust.TryActivate(); player.GetComponent<Collider>().enabled = false;
        yield return new WaitForFixedUpdate();
        Assert.IsFalse(gust.IsActive);
    }
    [Test] public void CancelAndDisableStopGust()
    {
        gust.TryActivate(); gust.CancelGust(); Assert.IsFalse(gust.IsActive);
        gust.enabled = false; Assert.IsFalse(gust.TryActivate());
    }
}
