using UnityEngine;
using Yarn.Unity;

public class ArcheryQuest : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public InMemoryVariableStorage variableStorage;

    private int _hits;

    public void UpdateYarnStats(int currentHits)
    {
        var storage = FindObjectOfType<InMemoryVariableStorage>();
        if (storage != null)
        {
            storage.SetValue("$playerHits", currentHits);
            storage.SetValue("$playerName", "Игрок");
        }
    }
    public void RegisterHit()
    {
        _hits++;
        variableStorage.SetValue("$playerHits", _hits);
    }

    [YarnCommand("start_archery_event")]
    public void StartArchery()
    {
        _hits = 0;
        variableStorage.SetValue("$playerHits", 0);
        Debug.Log("Мини-игра началась!");
    }

    [YarnCommand("give_bow")]
    public void GiveBow()
    {
    }

    [YarnCommand("move_to_targets")]
    public void MoveToTargets()
    {
    }
}