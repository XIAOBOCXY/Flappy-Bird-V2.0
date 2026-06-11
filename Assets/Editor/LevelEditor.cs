using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Level))]
public class LevelEditor : Editor
{
    Level level;
    Vector2 scrollPos;
    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        level = (Level)target;
        OnRulesGUI(level);
    }
    void OnRulesGUI(Level level)
    {
        GUILayout.Label("Rules:");
        GUILayout.BeginVertical();
        for (int i=0; i<level.Rules.Count; i++)
        {
            //EditorGUILayout.ObjectField(level.Rules[i].Monster, typeof(Unit));
            level.Rules[i].Monster = (Unit)EditorGUILayout.ObjectField(
            $"Rule {i} - Monster",  // 或直接写 "Monster"
            level.Rules[i].Monster,
            typeof(Unit),
            true                    // 允许选择场景对象
        );
        }
        GUILayout.EndVertical();
        
        if(GUILayout.Button("Add Rule"))
        {
            level.Rules.Add(new SpawnRule());
        }
    }
}
