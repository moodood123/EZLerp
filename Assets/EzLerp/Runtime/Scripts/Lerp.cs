using UnityEngine;
using UnityEngine.UI;

namespace EzLerp
{
    public static class Lerp
    {
        private static EzLerpHandler _handler;
        public static EaseHelperData Data { get; private set; }
        private static bool _isInitialized = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            
            // Get a reference to the data object
            Data = Resources.Load<EaseHelperData>("EaseHelperData");
            if (Data == null) Debug.LogWarning("EzLerp Data Not Found");
            
            // Get a reference to the handler
            if (_handler) return;
            GameObject go = new GameObject("EzLerpHandler");
            _handler = go.AddComponent<EzLerpHandler>();

            Object.DontDestroyOnLoad(go);
        }

        #region LerpMethods

        #region Position - 12 Methods
        public static LerpInstance Position(Transform target, Vector3 destination, float duration, Ease ease = Ease.Linear)
        {
            return _handler.Position(target, destination, duration, ease);
        }
        public static LerpInstance Position(Transform target, LerpBetweenSettings<Vector3> settings)
        {
            return _handler.Position(target, settings);
        }

        public static LerpInstance Position(Transform target, LerpToSettings<Vector3> settings)
        {
            return new LerpInstance();
        }

        public static LerpInstance PositionX(Transform target, float destination, float duration,
            Ease ease = Ease.Linear)
        {
            return _handler.PositionX(target, destination, duration, ease);
        }

        public static LerpInstance PositionX(Transform target, LerpBetweenSettings<float> settings)
        {
            return _handler.PositionX(target, settings);
        }
        public static LerpInstance PositionX(Transform target, LerpToSettings<float> settings) { return new LerpInstance(); }

        public static LerpInstance PositionY(Transform target, float destination, float duration,
            Ease ease = Ease.Linear)
        {
            return _handler.PositionY(target, destination, duration, ease);
        }

        public static LerpInstance PositionY(Transform target, LerpBetweenSettings<float> settings)
        {
            return _handler.PositionY(target, settings);
        }
        public static LerpInstance PositionY(Transform target, LerpToSettings<float> settings) { return new LerpInstance(); }

        public static LerpInstance PositionZ(Transform target, float destination, float duration,
            Ease ease = Ease.Linear)
        {
            return _handler.PositionZ(target, destination, duration, ease);
        }

        public static LerpInstance PositionZ(Transform target, LerpBetweenSettings<float> settings)
        {
            return _handler.PositionZ(target, settings);
        }
        public static LerpInstance PositionZ(Transform target, LerpToSettings<float> settings) { return new LerpInstance(); }
        #endregion
        
        // TODO: Add extra methods for settings input
        #region PositionAtSpeed - 4 Methods 
        public static LerpInstance PositionAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance PositionXAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance PositionYAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance PositionZAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        #endregion
        
        #region Rotation - 12 Methods

        public static LerpInstance Rotation(Transform target, Quaternion destination, float duration, Ease ease = Ease.Linear)
        {
            return _handler.Rotation(target, destination, duration, ease);
        }

        public static LerpInstance Rotation(Transform target, LerpBetweenSettings<Quaternion> settings)
        {
            return _handler.Rotation(target, settings);
        }
        public static LerpInstance Rotation(Transform target, LerpToSettings<Quaternion> settings) { return new LerpInstance(); }

        public static LerpInstance RotationX(Transform target, float destination, float duration, Ease ease = Ease.Linear)
        {
            return new LerpInstance();
        }
        public static LerpInstance RotationX(Transform target, LerpBetweenSettings<float> settings) { return new LerpInstance(); }
        public static LerpInstance RotationX(Transform target, LerpToSettings<float> settings) { return new LerpInstance(); }
        public static LerpInstance RotationY(Transform target, float destination, float duration, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance RotationY(Transform target, LerpBetweenSettings<float> settings) { return new LerpInstance(); }
        public static LerpInstance RotationY(Transform target, LerpToSettings<float> settings) { return new LerpInstance(); }
        public static LerpInstance RotationZ(Transform target, float destination, float duration, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance RotationZ(Transform target, LerpBetweenSettings<float> settings) { return new LerpInstance(); }
        public static LerpInstance RotationZ(Transform target, LerpToSettings<float> settings) { return new LerpInstance(); }
        #endregion
        
        // TODO: Add extra methods for settings input
        #region RotationAtSpeed - 4 Methods
        public static LerpInstance RotationAtSpeed(Transform target, Quaternion destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance RotationXAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance RotationYAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        public static LerpInstance RotationZAtSpeed(Transform target, Vector3 destination, float speed, Ease ease = Ease.Linear) { return new LerpInstance(); }
        #endregion
        
        #region LocalScale - 0 Methods
        #endregion
        
        #region LocalScaleAtSpeed - 0 Methods
        #endregion

        #region Color - 0 Methods
        #endregion
        
        #region ColorAtSpeed - 0 Methods
        #endregion
        
        #region Alpha - 3 Methods

        public static void Alpha(Graphic target, float endValue, float duration, Ease ease = Ease.Linear) { }
        public static void Alpha(SpriteRenderer target, float endValue, float duration, Ease ease = Ease.Linear) { }
        public static void Alpha(Shadow target, float endValue, float duration, Ease ease = Ease.Linear) { }
        
        //public static LerpInstance Alpha()
        #endregion
        
        #region AlphaAtSpeed - 0 Methods
        #endregion
        
        #endregion
    }
}
