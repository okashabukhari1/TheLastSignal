#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TheLastSignal.CameraSystem;
using TheLastSignal.Player;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PlayerControllerTests : InputTestFixture
{
    const string ScenePath = "Assets/_Project/Scenes/PlayerTest.unity";
    Keyboard keyboard;
    Mouse mouse;
    PlayerController player;
    ThirdPersonCameraController cameraRig;

    public override void Setup()
    {
        base.Setup();
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
        Time.captureDeltaTime = 1f / 30f;
    }

    public override void TearDown()
    {
        Time.captureDeltaTime = 0f;
        base.TearDown();
    }

    IEnumerator Load()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        player = Object.FindAnyObjectByType<PlayerController>();
        cameraRig = Object.FindAnyObjectByType<ThirdPersonCameraController>();
        Assert.NotNull(player);
        Assert.NotNull(cameraRig);
        cameraRig.SetLook(0f, 10f);
        yield return Frames(10);
    }

    static IEnumerator Frames(int count)
    {
        for (var i = 0; i < count; i++) yield return null;
    }

    void Teleport(Vector3 position)
    {
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.transform.position = position;
        body.enabled = true;
        Physics.SyncTransforms();
    }

    [UnityTest] public IEnumerator MovesInAllFourDirections()
    {
        yield return Load();
        var cases = new[] { (keyboard.wKey, Vector3.forward), (keyboard.sKey, Vector3.back), (keyboard.aKey, Vector3.left), (keyboard.dKey, Vector3.right) };
        foreach (var (key, direction) in cases)
        {
            Teleport(Vector3.zero);
            yield return Frames(5);
            var start = player.transform.position;
            Press(key);
            yield return Frames(30);
            Release(key);
            var moved = player.transform.position - start;
            Assert.Greater(Vector3.Dot(moved, direction), 0.8f, $"{key.name} moved {moved}");
            yield return Frames(15);
        }
    }

    [UnityTest] public IEnumerator WalkRunAndCrouchSpeeds()
    {
        yield return Load();
        Press(keyboard.wKey);
        yield return Frames(30);
        Assert.AreEqual(1.8f, player.CurrentSpeed, 0.15f, "walk");
        Press(keyboard.leftShiftKey);
        yield return Frames(30);
        Assert.AreEqual(3.8f, player.CurrentSpeed, 0.2f, "run");
        Release(keyboard.leftShiftKey);
        Press(keyboard.leftCtrlKey);
        yield return Frames(30);
        Assert.IsTrue(player.IsCrouching);
        Assert.AreEqual(1.0f, player.CurrentSpeed, 0.15f, "crouch");
        Assert.Less(player.GetComponent<CharacterController>().height, 1.3f);
    }

    [UnityTest] public IEnumerator AcceleratesAndDeceleratesSmoothly()
    {
        yield return Load();
        Press(keyboard.wKey);
        yield return Frames(2);
        Assert.Less(player.CurrentSpeed, 1.5f);
        yield return Frames(30);
        Release(keyboard.wKey);
        yield return Frames(2);
        Assert.Greater(player.CurrentSpeed, 0.2f);
        yield return Frames(20);
        Assert.Less(player.CurrentSpeed, 0.05f);
    }

    [UnityTest] public IEnumerator FallsAndLandsOnTheFloor()
    {
        yield return Load();
        Teleport(new Vector3(0f, 2f, 0f));
        yield return Frames(2);
        Assert.IsFalse(player.IsGrounded);
        yield return Frames(45);
        Assert.IsTrue(player.IsGrounded);
        Assert.AreEqual(0f, player.transform.position.y, 0.15f);
    }

    [UnityTest] public IEnumerator WallsStopThePlayer()
    {
        yield return Load();
        Teleport(new Vector3(0f, 0f, 6f));
        Press(keyboard.wKey);
        Press(keyboard.leftShiftKey);
        yield return Frames(60);
        Assert.Less(player.transform.position.z, 7.75f);
        Assert.Less(player.CurrentSpeed, 0.3f);
    }

    [UnityTest] public IEnumerator MouseRotatesCameraWithinLimits()
    {
        yield return Load();
        var view = Camera.main.transform;
        var before = view.position;
        Set(mouse.delta, new Vector2(300f, 0f));
        yield return Frames(1);
        Set(mouse.delta, Vector2.zero);
        yield return Frames(30);
        Assert.Greater(cameraRig.Yaw, 10f);
        Assert.Greater(Vector3.Distance(before, view.position), 0.3f);
        Set(mouse.delta, new Vector2(0f, -5000f));
        yield return Frames(1);
        Assert.AreEqual(cameraRig.MaxPitch, cameraRig.Pitch, 0.01f);
        Set(mouse.delta, new Vector2(0f, 5000f));
        yield return Frames(1);
        Assert.AreEqual(cameraRig.MinPitch, cameraRig.Pitch, 0.01f);
    }

    [UnityTest] public IEnumerator ReleasedCursorDoesNotRotateTheCamera()
    {
        yield return Load();
        Press(keyboard.escapeKey);
        yield return Frames(2);
        var yaw = cameraRig.Yaw;
        Set(mouse.delta, new Vector2(300f, 0f));
        yield return Frames(1);
        Assert.AreEqual(yaw, cameraRig.Yaw, 0.01f);
    }

    [UnityTest] public IEnumerator CameraFollowsThePlayer()
    {
        yield return Load();
        var view = Camera.main.transform;
        var startZ = view.position.z;
        Press(keyboard.wKey);
        yield return Frames(60);
        Assert.Greater(view.position.z - startZ, 2f);
    }

    [UnityTest] public IEnumerator CameraStaysInFrontOfAWallBehindThePlayer()
    {
        yield return Load();
        yield return Frames(20);
        var open = Vector3.Distance(Camera.main.transform.position, player.transform.position);
        Teleport(new Vector3(0f, 0f, -7.2f));
        yield return Frames(45);
        var view = Camera.main.transform.position;
        Assert.Greater(view.z, -7.75f, "camera went through the wall");
        Assert.Less(Vector3.Distance(view, player.transform.position), open - 1f);
    }

    [UnityTest] public IEnumerator CannotStandUpUnderALowCeiling()
    {
        yield return Load();
        Press(keyboard.leftCtrlKey);
        yield return Frames(10);
        Teleport(new Vector3(-6f, 0f, 0f));
        yield return Frames(5);
        Release(keyboard.leftCtrlKey);
        yield return Frames(15);
        Assert.IsTrue(player.IsCrouching);
        Teleport(Vector3.zero);
        yield return Frames(15);
        Assert.IsFalse(player.IsCrouching);
    }
}
#endif
