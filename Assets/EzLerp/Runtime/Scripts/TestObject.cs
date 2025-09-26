using System.Collections;
using EzLerp;
using UnityEngine;

public class TestObject : MonoBehaviour
{
    [SerializeField] private LerpBetweenSettings<Vector3> _settings;
    
    private void Start()
    {
        StartCoroutine(Test());
    }

    private IEnumerator Test()
    {
        yield return new WaitForSeconds(1);
        Debug.LogWarning("Start test");
        yield return Lerp.Position(transform, new Vector3(0f, 10f, 0f), 3f, Ease.Linear).ToYieldInstruction;
        Debug.LogWarning(transform.position);
        yield return Lerp.Position(transform, _settings).ToYieldInstruction;
        Debug.LogWarning(transform.position);
    }
}
