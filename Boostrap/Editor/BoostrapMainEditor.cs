using System;
using System.Collections.Generic;
using System.Linq;

using Logic.Boostrap;
using Logic.Boostrap.Editor;
using Logic.Boostrap.Enums;
using Logic.Boostrap.Utils;

using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(BoostrapMain))]
public class BoostrapMainEditor : Editor
{
    private string searchTerm = "";
    private string lastSearchTerm = "";
    private List<Type> allLogicSystems = new List<Type>();
    private List<Type> filteredSystems = new List<Type>();
    private BoostrapMain bootstrapTarget;
    private bool showBootstrapList = true;

    private ReorderableList reorderableList;

    private void OnEnable()
    {
        bootstrapTarget = (BoostrapMain)target;

        // Кэшируем все системы один раз
        allLogicSystems = SystemsUtils.GetISystemsFromNamespaces(BoostrapMain.SystemLocationNamespace);
        filteredSystems = new List<Type>(allLogicSystems);

        // ReorderableList для BoostrapOrder
        reorderableList = new ReorderableList(bootstrapTarget.BoostrapOrder, typeof(BoostrapSystemsEnum), true, true, false, false);

        reorderableList.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(rect, "Current Bootstrap List");
        };

        reorderableList.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            const float removeButtonWidth = 70f;

            var labelRect = new Rect(rect.x, rect.y, rect.width - removeButtonWidth - 5, EditorGUIUtility.singleLineHeight);
            var buttonRect = new Rect(rect.x + rect.width - removeButtonWidth, rect.y, removeButtonWidth, EditorGUIUtility.singleLineHeight);

            EditorGUI.LabelField(labelRect, bootstrapTarget.BoostrapOrder[index].ToString());

            if (GUI.Button(buttonRect, "Remove"))
            {
                bootstrapTarget.BoostrapOrder.RemoveAt(index);
                GUIUtility.ExitGUI();
            }
        };
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Bootstrap Order Editor", EditorStyles.boldLabel);

        // Поле поиска
        EditorGUILayout.BeginHorizontal();
        searchTerm = EditorGUILayout.TextField("Search:", searchTerm);
        if (GUILayout.Button("Clear", GUILayout.Width(50)))
            searchTerm = "";
        EditorGUILayout.EndHorizontal();

        // Фильтруем только если searchTerm изменился
        if (searchTerm != lastSearchTerm)
        {
            lastSearchTerm = searchTerm;
            if (string.IsNullOrEmpty(searchTerm))
                filteredSystems.Clear();
            else
            {
                filteredSystems = allLogicSystems
                    .Where(t => t.FullName.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                    .Where(t =>
                    {
                        var hash = (BoostrapSystemsEnum)BoostrapHash.StableHash(t.FullName);
                        return !bootstrapTarget.BoostrapOrder.Contains(hash);
                    })
                    .ToList();
            }
        }

        // Список совпадений только если searchTerm не пустой
        if (!string.IsNullOrEmpty(searchTerm) && filteredSystems.Count > 0)
        {
            EditorGUILayout.LabelField("Matches:");
            foreach (var sys in filteredSystems)
            {
                if (GUILayout.Button(sys.Name))
                {
                    var hash = (BoostrapSystemsEnum)BoostrapHash.StableHash(sys.FullName);
                    if (!bootstrapTarget.BoostrapOrder.Contains(hash))
                        bootstrapTarget.BoostrapOrder.Add(hash);
                    searchTerm = "";
                    filteredSystems.Clear();
                    break;
                }
            }
        }

        EditorGUILayout.Space();

        // Reorderable list
        showBootstrapList = EditorGUILayout.Foldout(showBootstrapList, "Bootstrap Order List");
        if (showBootstrapList)
        {
            reorderableList.DoLayoutList();
        }

        serializedObject.ApplyModifiedProperties();

        if (GUILayout.Button("Generate systems enums"))
        {
            EnumGeneration.GenerateBoostrapSystemsEnum(allLogicSystems);
        }
        // if (GUILayout.Button("Generate systems groups"))
        // {
        //     GroupGeneration.GenerateGroups(BoostrapMain.SystemLocationNamespace);
        // }
    }
}
