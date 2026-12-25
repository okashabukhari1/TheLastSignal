#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TheLastSignal.Interaction;
using TheLastSignal.Player;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public partial class InteractionTests : InputTestFixture
{
    const string ScenePath = "Assets/_Project/Scenes/InteractionTest.unity";
    Keyboard keyboard;
    PlayerController player;
    PlayerInteractor interactor;
    KeyRing keys;
    Door door;
    PowerSwitch power;
    AccessCardPickup card;
    ExamineViewer viewer;
    SaveSystem saves;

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

    IEnumerator Load()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        player = Object.FindAnyObjectByType<PlayerController>();
        interactor = player.GetComponent<PlayerInteractor>();
        keys = player.GetComponent<KeyRing>();
        door = Object.FindAnyObjectByType<Door>();
        power = Object.FindAnyObjectByType<PowerSwitch>();
        card = Object.FindAnyObjectByType<AccessCardPickup>();
        viewer = player.GetComponent<ExamineViewer>();
        saves = player.GetComponent<SaveSystem>();
        saves.FilePath = System.IO.Path.Combine(Application.temporaryCachePath, "test-save.json");
        System.IO.File.Delete(saves.FilePath);
        yield return Frames(10);
    }

    IEnumerator Load_KeepingSave()
    {
        var bytes = System.IO.File.ReadAllBytes(saves.FilePath);
        yield return Load();
        System.IO.File.WriteAllBytes(saves.FilePath, bytes);
    }

    static IEnumerator Frames(int count)
    {
        for (var i = 0; i < count; i++) yield return null;
    }

    IEnumerator Stand(Vector3 position, Vector3 facing)
    {
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.transform.SetPositionAndRotation(position, Quaternion.LookRotation(facing));
        body.enabled = true;
        Physics.SyncTransforms();
        yield return Frames(3);
    }

    IEnumerator PressInteract()
    {
        Press(keyboard.eKey);
        yield return Frames(2);
        Release(keyboard.eKey);
        yield return Frames(2);
    }

    IEnumerator AtCard() => Stand(new Vector3(-3f, 0f, -0.8f), Vector3.forward);
    IEnumerator AtDoor() => Stand(new Vector3(0f, 0f, 3f), Vector3.forward);
    IEnumerator AtSwitch() => Stand(new Vector3(3f, 0f, -0.8f), Vector3.forward);

    [UnityTest] public IEnumerator NothingIsTargetedInOpenSpace()
    {
        yield return Load();
        Assert.IsNull(interactor.Current);
    }

    [UnityTest] public IEnumerator CardIsPickedUpWithE()
    {
        yield return Load();
        yield return AtCard();
        Assert.AreSame(card, interactor.Current);
        StringAssert.Contains("Maintenance Access Card", interactor.Current.Prompt);
        yield return PressInteract();
        Assert.IsTrue(keys.Has("echo7-maintenance"));
        Assert.IsFalse(card.gameObject.activeSelf);
        Assert.IsNull(interactor.Current);
    }

    [UnityTest] public IEnumerator ObjectsBehindThePlayerAreNotTargeted()
    {
        yield return Load();
        yield return Stand(new Vector3(-3f, 0f, -0.8f), Vector3.back);
        Assert.IsNull(interactor.Current);
    }

    [UnityTest] public IEnumerator ObjectsBehindAWallAreNotTargeted()
    {
        yield return Load();
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = new Vector3(-3f, 1.5f, -0.35f);
        wall.transform.localScale = new Vector3(2f, 3f, 0.1f);
        yield return AtCard();
        Assert.IsNull(interactor.Current);
    }

    [UnityTest] public IEnumerator LockedDoorStaysClosedWithoutTheCard()
    {
        yield return Load();
        yield return AtDoor();
        Assert.AreSame(door, interactor.Current);
        yield return PressInteract();
        Assert.IsFalse(door.IsOpen);
        StringAssert.Contains("Locked", interactor.Message);
    }

    [UnityTest] public IEnumerator DoorOpensWithTheCardAndCanBeWalkedThrough()
    {
        yield return Load();
        keys.Add("echo7-maintenance");
        yield return AtDoor();
        yield return PressInteract();
        Assert.IsTrue(door.IsOpen);
        yield return Frames(45);
        Press(keyboard.wKey);
        yield return Frames(60);
        Assert.Greater(player.transform.position.z, 5f);
    }

    [UnityTest] public IEnumerator ClosedDoorBlocksThePlayer()
    {
        yield return Load();
        yield return AtDoor();
        Press(keyboard.wKey);
        yield return Frames(60);
        Assert.Less(player.transform.position.z, 4f);
    }

    [UnityTest] public IEnumerator SwitchTurnsTheLightOnAndOff()
    {
        yield return Load();
        var lamp = GameObject.Find("PoweredLight").GetComponent<Light>();
        Assert.IsFalse(lamp.enabled);
        yield return AtSwitch();
        yield return PressInteract();
        Assert.IsTrue(power.IsOn);
        Assert.IsTrue(lamp.enabled);
        yield return PressInteract();
        Assert.IsFalse(lamp.enabled);
    }

    IEnumerator Tap(UnityEngine.InputSystem.Controls.ButtonControl key)
    {
        Press(key);
        yield return Frames(2);
        Release(key);
        yield return Frames(2);
    }

    IEnumerator AtLog() => Stand(new Vector3(-3f, 0f, 3f), Vector3.forward);

    [UnityTest] public IEnumerator ExaminingTheLogShowsItsTextAndEClosesIt()
    {
        yield return Load();
        yield return AtLog();
        yield return PressInteract();
        Assert.IsTrue(viewer.IsOpen);
        StringAssert.Contains("184 days", viewer.Body);
        yield return PressInteract();
        Assert.IsFalse(viewer.IsOpen);
    }

    [UnityTest] public IEnumerator PlayerCannotMoveWhileExamining()
    {
        yield return Load();
        yield return AtLog();
        yield return PressInteract();
        var start = player.transform.position;
        Press(keyboard.sKey);
        yield return Frames(30);
        Assert.Less(Vector3.Distance(start, player.transform.position), 0.05f);
    }

    [UnityTest] public IEnumerator PickingUpTheCardShowsIt()
    {
        yield return Load();
        yield return AtCard();
        yield return PressInteract();
        Assert.IsTrue(viewer.IsOpen);
        StringAssert.Contains("ECHO-7", viewer.Body);
    }

    [UnityTest] public IEnumerator LoadRestoresWorldCardsAndPosition()
    {
        yield return Load();
        yield return AtCard();
        yield return PressInteract();
        yield return PressInteract();
        yield return AtSwitch();
        yield return PressInteract();
        yield return AtDoor();
        yield return PressInteract();
        yield return Tap(keyboard.f5Key);
        var saved = player.transform.position;

        yield return Load_KeepingSave();
        Assert.IsFalse(door.IsOpen);
        yield return Tap(keyboard.f9Key);

        Assert.IsTrue(keys.Has("echo7-maintenance"));
        Assert.IsFalse(card.gameObject.activeSelf);
        Assert.IsTrue(power.IsOn);
        Assert.IsTrue(door.IsOpen);
        Assert.Less(Vector3.Distance(saved, player.transform.position), 0.1f);
    }

    [UnityTest] public IEnumerator LoadUndoesChangesMadeAfterSaving()
    {
        yield return Load();
        saves.Save();
        yield return AtCard();
        yield return PressInteract();
        yield return PressInteract();
        Assert.IsTrue(saves.Load());
        yield return Frames(2);
        Assert.IsTrue(card.gameObject.activeSelf);
        Assert.IsFalse(keys.Has("echo7-maintenance"));
    }

    [UnityTest] public IEnumerator MissingOrBrokenSaveIsIgnored()
    {
        yield return Load();
        Assert.IsFalse(saves.Load());
        System.IO.File.WriteAllText(saves.FilePath, "not json");
        Assert.IsFalse(saves.Load());
    }
}
#endif
