using System.Numerics;
using System.Reflection;
using Foster.Framework;


namespace Nez.Tweens
{
	/// <summary>
	/// generic ITweenTarget used for all property tweens
	/// </summary>
	public class PropertyTarget<T> : ITweenTarget<T> where T : struct
	{
		protected object _target;
		FieldInfo _fieldInfo;
		protected Action<T> _setter;
		protected Func<T> _getter;


		public PropertyTarget(object target, string propertyName)
		{
			_target = target;

			// try to fetch the field. if we dont find it this is a property
			if ((_fieldInfo = GetFieldInfo(target, propertyName)) == null)
			{
				_setter = SetterForProperty<Action<T>>(target, propertyName);
				_getter = GetterForProperty<Func<T>>(target, propertyName);
			}

			// Insist.IsTrue(_setter != null || _fieldInfo != null,
			// 	"either the property (" + propertyName + ") setter or getter could not be found on the object " +
			// 	target);
		}


		public object GetTargetObject()
		{
			return _target;
		}


		public void SetTweenedValue(T value)
		{
			if (_fieldInfo != null)
				_fieldInfo.SetValue(_target, value);
			else
				_setter(value);
		}


		public T GetTweenedValue()
		{
			if (_fieldInfo != null)
				return (T) _fieldInfo.GetValue(_target);

			return _getter();
		}
		
		private static FieldInfo GetFieldInfo(object targetObject, string fieldName) => GetFieldInfo(targetObject.GetType(), fieldName);
		
		private static FieldInfo GetFieldInfo(Type type, string fieldName)
		{
			FieldInfo fieldInfo = null;
			do
			{
				fieldInfo = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				type = type.BaseType;
			} while (fieldInfo == null && type != null);

			return fieldInfo;
		}
		
		private static PropertyInfo GetPropertyInfo(object targetObject, string propertyName) => GetPropertyInfo(targetObject.GetType(), propertyName);

		private static PropertyInfo GetPropertyInfo(Type type, string propertyName)
		{
			return type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
		}
		
		private static T CreateDelegate<T>(object targetObject, MethodInfo methodInfo) =>
			(T)(object)Delegate.CreateDelegate(typeof(T), targetObject, methodInfo);

		
		/// <summary>
		/// either returns a super fast Delegate to set the given property or null if it couldn't be found
		/// via reflection
		/// </summary>
		private static T SetterForProperty<T>(object targetObject, string propertyName)
		{
			// first get the property
			var propInfo = GetPropertyInfo(targetObject, propertyName);
			if (propInfo == null)
				return default(T);

			return CreateDelegate<T>(targetObject, propInfo.SetMethod);
		}

		/// <summary>
		/// either returns a super fast Delegate to get the given property or null if it couldn't be found
		/// via reflection
		/// </summary>
		private static T GetterForProperty<T>(object targetObject, string propertyName)
		{
			// first get the property
			var propInfo = GetPropertyInfo(targetObject, propertyName);
			if (propInfo == null)
				return default(T);

			return CreateDelegate<T>(targetObject, propInfo.GetMethod);
		}
	}


	public static class PropertyTweens
	{
		public static ITween<int> IntPropertyTo(object self, string memberName, int to, float duration)
		{
			var tweenTarget = new PropertyTarget<int>(self, memberName);
			var tween = TweenManager.CacheIntTweens ? Pool<IntTween>.Get() : new IntTween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}


		public static ITween<float> FloatPropertyTo(object self, string memberName, float to, float duration)
		{
			var tweenTarget = new PropertyTarget<float>(self, memberName);
			var tween = TweenManager.CacheFloatTweens ? Pool<FloatTween>.Get() : new FloatTween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}


		public static ITween<Vector2> Vector2PropertyTo(object self, string memberName, Vector2 to, float duration)
		{
			var tweenTarget = new PropertyTarget<Vector2>(self, memberName);
			var tween = TweenManager.CacheVector2Tweens ? Pool<Vector2Tween>.Get() : new Vector2Tween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}


		public static ITween<Vector3> Vector3PropertyTo(object self, string memberName, Vector3 to, float duration)
		{
			var tweenTarget = new PropertyTarget<Vector3>(self, memberName);
			var tween = TweenManager.CacheVector3Tweens ? Pool<Vector3Tween>.Get() : new Vector3Tween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}


		public static ITween<Vector4> Vector4PropertyTo(object self, string memberName, Vector4 to, float duration)
		{
			var tweenTarget = new PropertyTarget<Vector4>(self, memberName);
			var tween = TweenManager.CacheVector4Tweens ? Pool<Vector4Tween>.Get() : new Vector4Tween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}


		public static ITween<Quaternion> QuaternionPropertyTo(object self, string memberName, Quaternion to,
		                                                      float duration)
		{
			var tweenTarget = new PropertyTarget<Quaternion>(self, memberName);
			var tween = TweenManager.CacheQuaternionTweens ? Pool<QuaternionTween>.Get() : new QuaternionTween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}


		public static ITween<Color> ColorPropertyTo(object self, string memberName, Color to, float duration)
		{
			var tweenTarget = new PropertyTarget<Color>(self, memberName);
			var tween = TweenManager.CacheColorTweens ? Pool<ColorTween>.Get() : new ColorTween();
			tween.Initialize(tweenTarget, to, duration);

			return tween;
		}
	}
}