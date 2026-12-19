using UnityEngine;


#if UNITY_EDITOR
using UnityEditor;
#endif

public interface ISaveable
{
    string SaveId { get; }
    string Capture();
    void Restore(string json);
}

public abstract class SaveableBehaviour : MonoBehaviour, ISaveable
{
    [SerializeField] string saveId;

    public string SaveId => saveId;

    public abstract string Capture();
    public abstract void Restore(string json);

    #if UNITY_EDITOR
    
    void OnValidate()
    {
        if (!Application.isPlaying && string.IsNullOrEmpty(saveId))
        {
            saveId = System.Guid.NewGuid().ToString("N");
            EditorUtility.SetDirty(this);
        }
    }
    [ContextMenu("Regenerar Save Id")]
    void RegenerarId()
    {
        saveId = System.Guid.NewGuid().ToString("N");
        EditorUtility.SetDirty(this);
    }
    #endif
}
