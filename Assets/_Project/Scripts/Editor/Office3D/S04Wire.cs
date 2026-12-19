using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jam.Editor.Office3D
{
    /// <summary>S-04 kurulumunun SerializedObject yardımcıları. Yanlış alan adı sessiz geçilmez, açık hata verir.</summary>
    internal static class S04Wire
    {
        public static SerializedProperty Prop(SerializedObject so, string name)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p == null) throw new InvalidOperationException($"{so.targetObject.GetType().Name}.{name} alanı bulunamadı (alan adı değişmiş olabilir).");
            return p;
        }

        public static void Ref(SerializedObject so, string name, Object value) => Prop(so, name).objectReferenceValue = value;

        public static void Refs(SerializedObject so, string name, IReadOnlyList<Object> values)
        {
            SerializedProperty list = Prop(so, name);
            list.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        public static void Enum(SerializedObject so, string name, int value) => Prop(so, name).intValue = value;
        public static void Str(SerializedObject so, string name, string value) => Prop(so, name).stringValue = value;

        public static SerializedObject Edit(Component component) => new SerializedObject(component);
    }
}
