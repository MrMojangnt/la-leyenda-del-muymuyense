using System;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(MostrarSiAttribute))]
public class MostrarSiDrawer : PropertyDrawer
{
    bool EsVisible(SerializedProperty property)
    {
        var attr = (MostrarSiAttribute)attribute;

        // Busca el campo condicional junto a esta variable (sirve también dentro de clases anidadas)
        string ruta = property.propertyPath;
        int punto = ruta.LastIndexOf('.');
        string rutaCampo = punto >= 0 ? ruta.Substring(0, punto + 1) + attr.campo : attr.campo;

        SerializedProperty campo = property.serializedObject.FindProperty(rutaCampo);
        if (campo == null) return true; // si el nombre está mal, se muestra igual

        foreach (var v in attr.valores)
        {
            if (campo.propertyType == SerializedPropertyType.Boolean && campo.boolValue == (bool)v) return true;
            if (campo.propertyType == SerializedPropertyType.Enum && campo.intValue == Convert.ToInt32(v)) return true;
        }
        return false;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (EsVisible(property))
            EditorGUI.PropertyField(position, property, label, true);
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EsVisible(property)
            ? EditorGUI.GetPropertyHeight(property, label, true)
            : -EditorGUIUtility.standardVerticalSpacing; // no deja espacio vacío
    }
}