using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable] public class CatRecord { public string id, name; public float trust, hunger, health; }
[Serializable] public class SaveData { public string protagonistName = "Elena"; public int rescues; public List<CatRecord> cats = new List<CatRecord>(); }

public class GameSession : MonoBehaviour
{
    public static GameSession Instance;
    public SaveData Data = new SaveData();
    private CatBehaviour nearest;
    private string status = "Explorá la ciudad y buscá un gato.";

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject); Load();
    }

    void Update()
    {
        nearest = null;
        float best = 2.4f;
        var player = FindObjectOfType<ProtectoraPlayer>();
        if (!player) return;
        foreach (var cat in FindObjectsOfType<CatBehaviour>())
        {
            float distance = Vector3.Distance(player.transform.position, cat.transform.position);
            if (distance < best && !cat.rescued) { best = distance; nearest = cat; }
        }
        bool interactPressed = MobileControls.InteractPressed;
        bool feedPressed = MobileControls.FeedPressed;
        MobileControls.InteractPressed = false;
        MobileControls.FeedPressed = false;
        if (Input.GetKeyDown(KeyCode.E) || interactPressed) Interact();
        if ((Input.GetKeyDown(KeyCode.F) || feedPressed) && nearest)
        {
            nearest.Feed(); status = "Le diste comida a " + nearest.catName + ".";
        }
    }

    void Interact()
    {
        if (!nearest) { status = "No hay ningún gato cerca."; return; }
        if (nearest.trust >= 45)
        {
            nearest.Rescue(); Data.rescues++;
            Data.cats.Add(new CatRecord { id = nearest.GetInstanceID().ToString(), name = nearest.catName,
                trust = nearest.trust, hunger = nearest.hunger, health = nearest.health });
            status = "¡Rescataste a " + nearest.catName + "!"; Save();
        }
        else { nearest.Pet(); status = "Te acercaste con calma. Confianza: " + Mathf.RoundToInt(nearest.trust) + "%."; }
    }

    void OnGUI()
    {
        GUI.skin.box.fontSize = 15; GUI.skin.button.fontSize = 15; GUI.skin.label.fontSize = 15;
        GUI.Box(new Rect(12, 12, 310, 96), "LA PROTECTORA  •  Una aventura entre bigotes");
        GUI.Label(new Rect(25, 48, 285, 25), "Protagonista: " + Data.protagonistName);
        GUI.Label(new Rect(25, 73, 285, 25), "Gatos rescatados: " + Data.rescues);
        GUI.Box(new Rect(12, Screen.height - 92, Mathf.Min(490, Screen.width - 24), 78),
            status + "\nWASD mover  •  Shift correr  •  E interactuar  •  F alimentar");
        if (nearest && !nearest.rescued)
            GUI.Box(new Rect(Screen.width * .5f - 120, Screen.height - 145, 240, 42),
                nearest.catName + "  |  Confianza " + Mathf.RoundToInt(nearest.trust) + "%");
        if (GUI.Button(new Rect(Screen.width - 125, 12, 112, 38), "Guardar")) Save();
    }

    public void Save() { PlayerPrefs.SetString("LaProtectoraSave", JsonUtility.ToJson(Data)); PlayerPrefs.Save(); }
    public void Load()
    {
        if (!PlayerPrefs.HasKey("LaProtectoraSave")) return;
        try { Data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString("LaProtectoraSave")) ?? new SaveData(); }
        catch (Exception) { Data = new SaveData(); }
    }
}