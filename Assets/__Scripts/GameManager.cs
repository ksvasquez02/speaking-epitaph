using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager current;

    [SerializeField]
    private Player player;

    [SerializeField]
    private UIManager uiManager;

    private readonly Dictionary<string, int> levelFlags = new();

    public static Player Player { get { return current.player; } }
    public static UIManager UI { get { return current.uiManager; } }
    public static Dictionary<string, int> LevelFlags {  get { return LevelFlags; } }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        current = this;
    }

    public static void SetFlag(string id, int value)
    {
        LevelFlags[id] = value;
    }

    public static int GetFlag(string id)
    {
        if (LevelFlags.TryGetValue(id, out int value)) return value;
        return -1;
    }
}
