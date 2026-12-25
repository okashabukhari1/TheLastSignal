using NUnit.Framework;
using TheLastSignal.Player;
using UnityEngine;

public class MovementMathTests
{
    static void AssertVector(Vector3 expected, Vector3 actual) =>
        Assert.That(Vector3.Distance(expected, actual), Is.LessThan(0.001f), $"expected {expected}, got {actual}");

    [Test] public void ForwardAtYawZeroIsWorldForward() => AssertVector(Vector3.forward, MovementMath.CameraRelative(Vector2.up, 0f));
    [Test] public void ForwardFollowsCameraYaw() => AssertVector(Vector3.right, MovementMath.CameraRelative(Vector2.up, 90f));
    [Test] public void StrafeRightAtYawZero() => AssertVector(Vector3.right, MovementMath.CameraRelative(Vector2.right, 0f));
    [Test] public void DiagonalIsNotFaster() => Assert.That(MovementMath.CameraRelative(Vector2.one, 30f).magnitude, Is.EqualTo(1f).Within(0.001f));
    [Test] public void NoInputMeansNoSpeed() => Assert.AreEqual(0f, MovementMath.TargetSpeed(Vector2.zero, true, false, 2f, 4f, 1f));
    [Test] public void WalkByDefault() => Assert.AreEqual(2f, MovementMath.TargetSpeed(Vector2.up, false, false, 2f, 4f, 1f));
    [Test] public void ShiftRuns() => Assert.AreEqual(4f, MovementMath.TargetSpeed(Vector2.up, true, false, 2f, 4f, 1f));
    [Test] public void CrouchBeatsRun() => Assert.AreEqual(1f, MovementMath.TargetSpeed(Vector2.up, true, true, 2f, 4f, 1f));
    [Test] public void PitchIsClamped()
    {
        Assert.AreEqual(60f, MovementMath.ClampPitch(90f, -30f, 60f));
        Assert.AreEqual(-30f, MovementMath.ClampPitch(-90f, -30f, 60f));
    }
}
