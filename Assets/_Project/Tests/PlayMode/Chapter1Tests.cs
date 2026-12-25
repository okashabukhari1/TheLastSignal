#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TheLastSignal.Dialogue;
using TheLastSignal.Interaction;
using TheLastSignal.Investigation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class Chapter1Tests : InputTestFixture
{
    Keyboard keyboard;
    Transform player;

    public override void Setup()
    {
        base.Setup();
        keyboard = InputSystem.AddDevice<Keyboard>();
        InputSystem.AddDevice<Mouse>();
        Time.captureDeltaTime = 1f / 30f;
    }

    public override void TearDown()
    {
        Time.captureDeltaTime = 0f;
        base.TearDown();
    }

    static IEnumerator Frames(int count)
    {
        for (var i = 0; i < count; i++) yield return null;
    }

    IEnumerator Load()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
            "Assets/_Project/Scenes/Chapter1.unity", new LoadSceneParameters(LoadSceneMode.Single));
        player = GameObject.Find("Player").transform;
        yield return Frames(15);
    }

    IEnumerator Stand(Vector3 position, Vector3 facing)
    {
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.SetPositionAndRotation(position, Quaternion.LookRotation(facing));
        body.enabled = true;
        Physics.SyncTransforms();
        yield return Frames(3);
    }

    IEnumerator Tap(UnityEngine.InputSystem.Controls.ButtonControl key)
    {
        Press(key);
        yield return Frames(2);
        Release(key);
        yield return Frames(2);
    }

    IEnumerator Use() => Tap(keyboard.eKey);

    IEnumerator Walk(int frames)
    {
        Press(keyboard.wKey);
        yield return Frames(frames);
        Release(keyboard.wKey);
        yield return Frames(3);
    }

    static T Find<T>(string name) where T : Component => GameObject.Find(name).GetComponent<T>();
    static Light Lamp => GameObject.Find("PoweredLights").GetComponentInChildren<Light>(true);
    ExamineViewer Viewer => player.GetComponent<ExamineViewer>();
    Journal Notes => player.GetComponent<Journal>();

    IEnumerator AtAirlock() => Stand(new Vector3(0f, 0f, 7f), Vector3.forward);
    IEnumerator AtCard() => Stand(new Vector3(-2f, 0f, 15f), Vector3.left);
    IEnumerator AtControlDoor() => Stand(new Vector3(0f, 0f, 19f), Vector3.forward);
    IEnumerator AtSwitch() => Stand(new Vector3(-2f, 0f, 22f), Vector3.left);
    IEnumerator AtTerminal() => Stand(new Vector3(0f, 0f, 23.4f), Vector3.forward);

    [UnityTest] public IEnumerator PlayerStartsStandingInTheDockingBayWithPowerOff()
    {
        yield return Load();
        Assert.Less(Mathf.Abs(player.position.y), 0.1f);
        Assert.Less(player.position.z, 8f);
        Assert.IsFalse(Lamp.enabled);
    }

    [UnityTest] public IEnumerator AirlockBlocksUntilOpenedThenCanBeWalkedThrough()
    {
        yield return Load();
        yield return AtAirlock();
        yield return Walk(45);
        Assert.Less(player.position.z, 8f);
        yield return AtAirlock();
        yield return Use();
        Assert.IsTrue(Find<Door>("AirlockDoor").IsOpen);
        yield return Frames(60);
        yield return Walk(60);
        Assert.Greater(player.position.z, 9f);
    }

    [UnityTest] public IEnumerator DockingBayWallsHoldThePlayerIn()
    {
        yield return Load();
        yield return Stand(new Vector3(4f, 0f, 2f), Vector3.forward);
        Press(keyboard.dKey);
        yield return Frames(60);
        Assert.Less(player.position.x, 5.5f);
    }

    [UnityTest] public IEnumerator AriaSpeaksHerOpeningLine()
    {
        yield return Load();
        yield return Stand(new Vector3(2f, 0f, 11f), Vector3.right);
        yield return Use();
        Assert.AreEqual("Welcome back, Commander.", player.GetComponent<DialogueRunner>().Text);
    }

    [UnityTest] public IEnumerator TerminalStaysDeadWithoutPower()
    {
        yield return Load();
        yield return AtTerminal();
        yield return Use();
        Assert.IsFalse(Viewer.IsOpen);
        StringAssert.Contains("No power", player.GetComponent<PlayerInteractor>().Message);
        Assert.IsFalse(Notes.Has("transmission"));
    }

    [UnityTest] public IEnumerator ChapterCanBeCompletedInOrder()
    {
        yield return Load();
        yield return AtControlDoor();
        yield return Use();
        Assert.IsFalse(Find<Door>("ControlDoor").IsOpen, "locked without the card");

        yield return AtCard();
        yield return Use();
        Assert.IsTrue(player.GetComponent<KeyRing>().Has("echo7-maintenance"));
        yield return Use();

        yield return AtControlDoor();
        yield return Use();
        yield return Frames(60);
        yield return Walk(45);
        Assert.Greater(player.position.z, 20.5f);

        yield return AtSwitch();
        var lever = GameObject.Find("SM_Elec_PowerSwitchBox_Lever").transform;
        var resting = lever.rotation;
        yield return Use();
        Assert.IsTrue(Lamp.enabled);
        Assert.Greater(Quaternion.Angle(resting, lever.rotation), 30f, "the lever should move");

        yield return AtTerminal();
        yield return Use();
        Assert.IsTrue(Viewer.IsOpen);
        StringAssert.Contains("do not trust ARIA", Viewer.Body);
        Assert.IsTrue(Notes.Has("transmission"));
    }
}
#endif
