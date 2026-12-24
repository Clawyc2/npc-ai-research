using System;
using System.Linq;
using System.Reflection;

namespace Verse;

public static class GenAttribute
{
	public static bool HasAttribute<T>(this MemberInfo memberInfo) where T : Attribute
	{
		T customAttribute;
		return memberInfo.TryGetAttribute<T>(out customAttribute);
	}

	public static bool TryGetAttribute<T>(this MemberInfo memberInfo, out T customAttribute) where T : Attribute
	{
		object obj = memberInfo.GetCustomAttributes(typeof(T), inherit: true).FirstOrDefault();
		if (obj == null)
		{
			customAttribute = (T)null;
			return false;
		}
		customAttribute = (T)obj;
		return true;
	}
}
