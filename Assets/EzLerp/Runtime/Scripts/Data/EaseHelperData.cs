using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[DefaultExecutionOrder(-10000)]
[CreateAssetMenu(fileName = "EaseHelperData", menuName = "Data/EaseHelperData")]
public class EaseHelperData : ScriptableObject
{
    [SerializeField] private List<EaseSetting> _easeSettings;

    public Dictionary<Ease, AnimationCurve> EaseCurves { get; private set; } = new Dictionary<Ease, AnimationCurve>();

    private void OnEnable()
    {
        Debug.Log("Awake");
        InitializeEaseCurves();
    }
    
    public void InitializeEaseCurves()
    {
        // Verify data
        List<string> easeNames = Enum.GetNames(typeof(Ease)).ToList();
        foreach (string easeName in easeNames)
        {
            bool isEnumValueIncluded = false;
            
            foreach (EaseSetting easeSetting in _easeSettings)
            {
                if (easeName == easeSetting.EaseValue.ToString()) isEnumValueIncluded = true;
            }

            if (!isEnumValueIncluded)
            {
                Debug.LogError($"Ease value missing: {easeName}, can't initialize");
                return;
            }
        }
            
        // Populate dictionary
        EaseCurves.Clear();
        foreach (EaseSetting setting in _easeSettings)
        {
            EaseCurves.Add(setting.EaseValue, setting.Curve);
        }
        
        Debug.Log($"Initialized ease dictionary with: {EaseCurves.Count} elements");
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(EaseHelperData))]
public class EaseHelperDataEditor : Editor
{
    private EaseHelperData _easeHelperData;

    private void Awake()
    {
        _easeHelperData = (EaseHelperData)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Initialize EaseCurves"))
        {
            _easeHelperData.InitializeEaseCurves();
        }
    }
}
#endif

[Serializable]
public class EaseSetting
{
    [field: SerializeField] public Ease EaseValue { get; private set; }
    [field: SerializeField] public AnimationCurve Curve { get; private set; }
}