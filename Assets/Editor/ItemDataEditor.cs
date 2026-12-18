using UnityEditor;

[CustomEditor(typeof(ItemData))]
public class ItemDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty tipoItem = serializedObject.FindProperty("tipoItem");
        SerializedProperty nombreItem = serializedObject.FindProperty("nombreItem");
        SerializedProperty iconoItem = serializedObject.FindProperty("iconoItem");
        SerializedProperty cantidadMaximaStackeable = serializedObject.FindProperty("cantidadMaximaStackeable");
        SerializedProperty prefabItem = serializedObject.FindProperty("prefabItem");

        //lo que siempre está visible
        EditorGUILayout.PropertyField(tipoItem);
        EditorGUILayout.PropertyField(nombreItem);
        EditorGUILayout.PropertyField(iconoItem);
        EditorGUILayout.PropertyField(cantidadMaximaStackeable);

        EditorGUILayout.Space(8);

        TipoItem tipoItemActual = (TipoItem)tipoItem.enumValueIndex;

        switch (tipoItemActual)
        {
            case TipoItem.Arma:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("weaponData"));
                break;
            case TipoItem.Pocion:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("pocionData"));
                break;
            default:
                break;
        }

        EditorGUILayout.PropertyField(prefabItem);

        serializedObject.ApplyModifiedProperties();
    }
}
