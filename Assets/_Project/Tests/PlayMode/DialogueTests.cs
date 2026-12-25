#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TheLastSignal.Dialogue;
using TheLastSignal.Investigation;
using UnityEngine;
using UnityEngine.TestTools;

public partial class InteractionTests
{
    DialogueRunner Dialogue => player.GetComponent<DialogueRunner>();
    Journal Notes => player.GetComponent<Journal>();
    JournalView NotesView => player.GetComponent<JournalView>();

    IEnumerator AtAria() => Stand(new Vector3(3f, 0f, 3f), Vector3.forward);

    IEnumerator HearIntroduction()
    {
        yield return AtAria();
        yield return PressInteract();
        for (var i = 0; i < 10 && Dialogue.IsRunning; i++) yield return PressInteract();
    }

    [UnityTest] public IEnumerator FirstTalkWithAriaPlaysTheOpeningLines()
    {
        yield return Load();
        yield return AtAria();
        yield return PressInteract();
        Assert.IsTrue(Dialogue.IsRunning);
        Assert.AreEqual("ARIA", Dialogue.Speaker);
        Assert.AreEqual("Welcome back, Commander.", Dialogue.Text);
        yield return PressInteract();
        Assert.AreEqual("Daniel", Dialogue.Speaker);
    }

    [UnityTest] public IEnumerator PlayerCannotMoveDuringDialogue()
    {
        yield return Load();
        yield return AtAria();
        yield return PressInteract();
        var start = player.transform.position;
        Press(keyboard.sKey);
        yield return Frames(30);
        Assert.Less(Vector3.Distance(start, player.transform.position), 0.05f);
    }

    [UnityTest] public IEnumerator DialogueEndsAndLeavesAClueInTheJournal()
    {
        yield return Load();
        yield return HearIntroduction();
        Assert.IsFalse(Dialogue.IsRunning);
        Assert.IsTrue(Notes.Has("aria-184-days"));
    }

    [UnityTest] public IEnumerator TheLogQuestionAppearsOnlyAfterReadingTheLog()
    {
        yield return Load();
        yield return HearIntroduction();
        yield return AtAria();
        yield return PressInteract();
        Assert.AreEqual(2, Dialogue.Choices.Count);
        yield return Tap(keyboard.digit2Key);
        Assert.IsFalse(Dialogue.IsRunning);

        yield return AtLog();
        yield return PressInteract();
        yield return PressInteract();
        yield return AtAria();
        yield return PressInteract();
        Assert.AreEqual(3, Dialogue.Choices.Count);
        yield return Tap(keyboard.digit1Key);
        StringAssert.Contains("no prior record", Dialogue.Text);
        Assert.IsTrue(Notes.Has("aria-denial"));
    }

    [UnityTest] public IEnumerator TabOpensAndClosesTheJournal()
    {
        yield return Load();
        yield return AtLog();
        yield return PressInteract();
        yield return Tap(keyboard.tabKey);
        Assert.IsFalse(NotesView.IsOpen, "journal must not stack on the examine view");
        yield return PressInteract();
        yield return Tap(keyboard.tabKey);
        Assert.IsTrue(NotesView.IsOpen);
        var start = player.transform.position;
        Press(keyboard.sKey);
        yield return Frames(20);
        Release(keyboard.sKey);
        Assert.Less(Vector3.Distance(start, player.transform.position), 0.05f);
        yield return Tap(keyboard.tabKey);
        Assert.IsFalse(NotesView.IsOpen);
    }

    [UnityTest] public IEnumerator ReadingTheLogTwiceAddsOneClue()
    {
        yield return Load();
        yield return AtLog();
        for (var i = 0; i < 4; i++) yield return PressInteract();
        Assert.AreEqual(1, Notes.Clues.Count);
    }

    [UnityTest] public IEnumerator CluesAndHeardConversationsAreSaved()
    {
        yield return Load();
        yield return HearIntroduction();
        saves.Save();
        Notes.Clear();
        Object.FindAnyObjectByType<Conversation>().Heard = false;
        Assert.IsTrue(saves.Load());
        Assert.IsTrue(Notes.Has("aria-184-days"));
        Assert.IsTrue(Object.FindAnyObjectByType<Conversation>().Heard);
    }
}
#endif
