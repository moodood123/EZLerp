using System.Collections;
using EzLerp;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EzLerpHandler : MonoBehaviour
{
    #region Access Methods
    public LerpInstance Position(Transform target, Vector3 destination, float duration, Ease ease = Ease.Linear)
    {
        return Position(target, target.position, destination, duration, ease);
    }
    public LerpInstance Position(Transform target, LerpBetweenSettings<Vector3> settings)
    {
        return Position(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance PositionX(Transform target, float destination, float duration, Ease ease = Ease.Linear)
    {
        return PositionX(target, target.position.x, destination, duration, ease);
    }
    public LerpInstance PositionX(Transform target, LerpBetweenSettings<float> settings)
    {
        return PositionX(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance PositionY(Transform target, float destination, float duration, Ease ease = Ease.Linear)
    {
        return PositionY(target, target.position.y, destination, duration, ease);
    }
    public LerpInstance PositionY(Transform target, LerpBetweenSettings<float> settings)
    {
        return PositionY(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance PositionZ(Transform target, float destination, float duration, Ease ease = Ease.Linear)
    {
        return PositionZ(target, target.position.z, destination, duration, ease);
    }
    public LerpInstance PositionZ(Transform target, LerpBetweenSettings<float> settings)
    {
        return PositionZ(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance Rotation(Transform target, Quaternion destination, float duration, Ease ease = Ease.Linear)
    {
        return Rotation(target, target.rotation, destination, duration, ease);
    }
    public LerpInstance Rotation(Transform target, LerpBetweenSettings<Quaternion> settings)
    {
        return Rotation(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance RotationX(Transform target, float destination, float duration, Ease ease = Ease.Linear)
    {
        return RotationX(target, target.rotation.eulerAngles.x, destination, duration, ease);
    }
    public LerpInstance RotationX(Transform target, LerpBetweenSettings<float> settings)
    {
        return RotationX(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance RotationY(Transform target, float destination, float duration, Ease ease = Ease.Linear)
    {
        return RotationY(target, target.rotation.eulerAngles.y, destination, duration, ease);
    }
    public LerpInstance RotationY(Transform target, LerpBetweenSettings<float> settings)
    {
        return RotationY(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    public LerpInstance RotationZ(Transform target, float destination, float duration, Ease ease = Ease.Linear)
    {
        return RotationZ(target, target.rotation.eulerAngles.z, destination, duration, ease);
    }
    public LerpInstance RotationZ(Transform target, LerpBetweenSettings<float> settings)
    {
        return RotationZ(target, settings.InitialValue, settings.FinalValue, settings.Duration, settings.Ease);
    }
    #endregion
    
    #region Initializer Methods
    private LerpInstance Position(Transform target, Vector3 origin, Vector3 destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Position(lerpInstance, target, origin, destination, duration, ease,onStart,onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance PositionX(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_PositionX(lerpInstance, target, origin, destination, duration, ease,onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance PositionY(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_PositionY(lerpInstance, target, origin, destination, duration, ease,onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance PositionZ(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_PositionZ(lerpInstance, target, origin, destination, duration, ease,onStart, onEnd)), this);
        return lerpInstance;
    }

    private LerpInstance LocalPosition(Transform target, Vector3 origin, Vector3 destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalPosition(lerpInstance, target, origin, destination, duration, ease,onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalPositionX(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalPositionX(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalPositionY(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalPositionY(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalPositionZ(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalPositionZ(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    
    private LerpInstance Rotation(Transform target, Quaternion origin, Quaternion destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Rotation(lerpInstance, target, origin, destination, duration, ease,onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance RotationX(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_RotationX(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance RotationY(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_RotationY(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance RotationZ(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_RotationZ(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }

    private LerpInstance LocalRotation(Transform target, Quaternion origin, Quaternion destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalRotation(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalRotationX(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalRotationX(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalRotationY(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalRotationY(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalRotationZ(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalRotationZ(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }

    private LerpInstance LocalScale(Transform target, Vector3 origin, Vector3 destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalScale(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalScaleX(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalScaleX(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalScaleY(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalScaleY(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance LocalScaleZ(Transform target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_LocalScaleZ(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }

    private LerpInstance Color(Graphic target, Color origin, Color destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Color(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance Color(SpriteRenderer target, Color origin, Color destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Color(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance Color(Shadow target, Color origin, Color destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Color(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }

    private LerpInstance Alpha(Graphic target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Alpha(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance Alpha(SpriteRenderer target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Alpha(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    private LerpInstance Alpha(Shadow target, float origin, float destination, float duration, Ease ease = Ease.Linear, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        LerpInstance lerpInstance = new LerpInstance();
        lerpInstance.Initialize(StartCoroutine(_Alpha(lerpInstance, target, origin, destination, duration, ease, onStart, onEnd)), this);
        return lerpInstance;
    }
    
    #endregion
    
    #region Lerp Coroutines
    private IEnumerator _Position(LerpInstance lerpInstance, Transform target, Vector3 origin, Vector3 destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetTransformPosition(target, origin + (destination - origin) * easedRatio);

            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _PositionX(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetTransformPositionX(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _PositionY(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetTransformPositionY(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _PositionZ(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetTransformPositionZ(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    
    private IEnumerator _LocalPosition(LerpInstance lerpInstance, Transform target, Vector3 origin, Vector3 destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformPosition(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalPositionX(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformPositionX(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalPositionY(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformPositionY(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalPositionZ(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformPositionZ(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    
    private IEnumerator _Rotation(LerpInstance lerpInstance, Transform target, Quaternion origin, Quaternion destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            Vector3 eulerOrigin = origin.eulerAngles;
            Vector3 eulerDestination = destination.eulerAngles;
            SetTransformRotation(target, Quaternion.Euler(eulerOrigin + (eulerDestination - eulerOrigin) * easedRatio));
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _RotationX(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));
            
            SetTransformRotationX(target, origin+(destination-origin) * easedRatio);
            
            time+=Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _RotationY(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetTransformRotationY(target, origin + (destination - origin) * easedRatio);
            
            time+=Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _RotationZ(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetTransformRotationZ(target, origin + (destination - origin) * easedRatio);

            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }

    private IEnumerator _LocalRotation(LerpInstance lerpInstance, Transform target, Quaternion origin, Quaternion destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            Vector3 eulerOrigin = origin.eulerAngles;
            Vector3 eulerDestination = destination.eulerAngles;
            SetLocalTransformRotation(target, Quaternion.Euler(eulerOrigin + (eulerDestination - eulerOrigin) * easedRatio));
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalRotationX(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();

        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformRotationX(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }
        
        onEnd?.Invoke();
    }
    private IEnumerator _LocalRotationY(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();

        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformRotationY(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }
        
        onEnd?.Invoke();
    }
    private IEnumerator _LocalRotationZ(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart = null, UnityEvent onEnd = null)
    {
        onStart?.Invoke();

        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetLocalTransformRotationZ(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }
        
        onEnd?.Invoke();
    }
    
    private IEnumerator _LocalScale(LerpInstance lerpInstance, Transform target, Vector3 origin, Vector3 destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));
            
            SetLocalTransformScale(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalScaleX(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));
            
            SetLocalTransformScaleX(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalScaleY(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));
            
            SetLocalTransformScaleY(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _LocalScaleZ(LerpInstance lerpInstance, Transform target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));
            
            SetLocalTransformScaleZ(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }

    private IEnumerator _Color(LerpInstance lerpInstance, Graphic target, Color origin, Color destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetColor(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _Color(LerpInstance lerpInstance, SpriteRenderer target, Color origin, Color destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetColor(target, origin + (destination - origin) * easedRatio);

            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _Color(LerpInstance lerpInstance, Shadow target, Color origin, Color destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetColor(target, origin + (destination - origin) * easedRatio);

            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }

    private IEnumerator _Alpha(LerpInstance lerpInstance, Graphic target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetAlpha(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _Alpha(LerpInstance lerpInstance, SpriteRenderer target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetAlpha(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    private IEnumerator _Alpha(LerpInstance lerpInstance, Shadow target, float origin, float destination, float duration, Ease ease, UnityEvent onStart=null, UnityEvent onEnd=null)
    {
        onStart?.Invoke();
        
        float time = 0f;
        AnimationCurve curve = Lerp.Data.EaseCurves[ease];

        while (time < duration)
        {
            float easedRatio = curve.Evaluate(Mathf.Clamp01(time / duration));

            SetAlpha(target, origin + (destination - origin) * easedRatio);
            
            time += Time.deltaTime;
            yield return null;
        }

        onEnd?.Invoke();
    }
    #endregion
    
    #region Value Setters
    private void SetTransformPosition(Transform target, Vector3 position) => target.position = position;
    private void SetTransformPositionX(Transform target, float x) => target.position = new Vector3(x, target.position.y, target.position.z);
    private void SetTransformPositionY(Transform target, float y) => target.position = new Vector3(target.position.x, y, target.position.z);
    private void SetTransformPositionZ(Transform target, float z) => target.position = new Vector3(target.position.x, target.position.y, z);
    private void SetLocalTransformPosition(Transform target, Vector3 localPosition) => target.localPosition = localPosition;
    private void SetLocalTransformPositionX(Transform target, float x) => target.localPosition = new Vector3(x, target.localPosition.y, target.localPosition.z);
    private void SetLocalTransformPositionY(Transform target, float y) => target.localPosition = new Vector3(target.localPosition.x, y, target.localPosition.z);
    private void SetLocalTransformPositionZ(Transform target, float z) => target.localPosition = new Vector3(target.localPosition.x, target.localPosition.y, z);
    
    
    private void SetTransformRotation(Transform target, Quaternion rotation) => target.rotation = rotation;
    private void SetTransformRotationX(Transform target, float x) => target.rotation = Quaternion.Euler(new Vector3(x, target.rotation.y, target.rotation.z));
    private void SetTransformRotationY(Transform target, float y) => target.rotation = Quaternion.Euler(new Vector3(target.rotation.x, y, target.rotation.z));
    private void SetTransformRotationZ(Transform target, float z) => target.rotation = Quaternion.Euler(new Vector3(target.rotation.x, target.rotation.y, z));

    private void SetLocalTransformRotation(Transform target, Quaternion rotation) => target.localRotation = rotation;
    private void SetLocalTransformRotationX(Transform target, float x) => target.localRotation = Quaternion.Euler(new Vector3(x, target.localRotation.y, target.localRotation.z));
    private void SetLocalTransformRotationY(Transform target, float y) => target.localRotation = Quaternion.Euler(new Vector3(target.localRotation.x, y, target.localRotation.z));
    private void SetLocalTransformRotationZ(Transform target, float z) => target.localRotation = Quaternion.Euler(new Vector3(target.localRotation.x, target.localRotation.y, z));
    
    private void SetLocalTransformScale(Transform target, Vector3 scale) => target.localScale = scale;
    private void SetLocalTransformScaleX(Transform target, float x) => target.localScale = new Vector3(x, target.localScale.y, target.localScale.z);
    private void SetLocalTransformScaleY(Transform target, float y) => target.localScale = new Vector3(target.localScale.x, y, target.localScale.z);
    private void SetLocalTransformScaleZ(Transform target, float z) => target.localScale = new Vector3(target.localScale.x, target.localScale.y, z);

    private void SetRectTransformPosition(RectTransform target, Vector2 position) => target.anchoredPosition = position;
    private void SetRectTransformRotation(RectTransform target, Quaternion rotation) => target.rotation = rotation;
    private void SetRectTransformScale(RectTransform target, Vector2 scale) => target.localScale = scale;

    private void SetRigidbodyPosition(Rigidbody target, Vector3 position) => target.MovePosition(position);
    private void SetRigidbodyRotation(Rigidbody target, Quaternion rotation) => target.MoveRotation(rotation);
    
    private void SetColor(Graphic target, Color color) => target.color = color;
    private void SetColor(SpriteRenderer target, Color color) => target.color = color;
    private void SetColor(Shadow target, Color color) => target.effectColor = color;

    private void SetAlpha(Graphic target, float alpha) => target.color = new Color(target.color.r, target.color.g, target.color.b, alpha);
    private void SetAlpha(SpriteRenderer target, float alpha) => target.color = new Color(target.color.r, target.color.g, target.color.b, alpha);
    private void SetAlpha(Shadow target, float alpha) => target.effectColor = new Color(target.effectColor.r, target.effectColor.g, target.effectColor.b, alpha);
    #endregion
}

public class LerpInstance
{
    public Coroutine ToYieldInstruction { get; private set; }

    private EzLerpHandler _handler;
    
    private bool _isInitialized = false;

    public void Initialize(Coroutine coroutine, EzLerpHandler handler)
    {
        if (_isInitialized) return;
        _isInitialized = true;

        ToYieldInstruction = coroutine;
        _handler = handler;
    }

    public void StopLerp()
    {
        if (ToYieldInstruction == null) return;
        _handler.StopCoroutine(ToYieldInstruction);
    }
}

public enum Ease
{
    Linear,
    InCubic,
    OutCubic,
    InOutCubic,
}