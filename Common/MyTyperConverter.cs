
using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

using Microsoft.Extensions.Caching.Memory;
namespace HttpCollection.Common
{
    public static class MyTypeConverter
    {
        // 使用 MemoryCache 替代 ConcurrentDictionary，支持缓存过期和大小限制
        private static readonly MemoryCache _typeConverterCache = new MemoryCache(new MemoryCacheOptions
        {
            SizeLimit = 100, // 限制缓存大小
            ExpirationScanFrequency = TimeSpan.FromMinutes(5)
        });

        // 枚举转换缓存
        private static readonly ConcurrentDictionary<string, object> _enumCache = new ConcurrentDictionary<string, object>();

        public static T ConvertTo<T>(object value)
        {
            if (value == null)
            {
                return default;
            }

            if (value is T tValue)
            {
                return tValue;
            }

            Type targetType = typeof(T);

            // 处理可空类型
            Type underlyingType = Nullable.GetUnderlyingType(targetType);
            if (underlyingType != null)
            {
                targetType = underlyingType;
            }

            // 专用类型转换（常见类型优先）
            if (targetType == typeof(int))
            {
                return (T)(object)ParseInt(value);
            }
            else if (targetType == typeof(DateTime))
            {
                return (T)(object)ParseDateTime(value);
            }
            else if (targetType == typeof(bool))
            {
                return (T)(object)ParseBool(value);
            }
            else if (targetType == typeof(string))
            {
                return (T)(object)ParseString(value);
            }
            else if (targetType == typeof(decimal))
            {
                return (T)(object)ParseDecimal(value);
            }
            else if (targetType == typeof(double))
            {
                return (T)(object)ParseDouble(value);
            }
            else if (targetType == typeof(float))
            {
                return (T)(object)ParseFloat(value);
            }
            else if (targetType == typeof(short))
            {
                return (T)(object)ParseShort(value);
            }
            else if (targetType == typeof(long))
            {
                return (T)(object)ParseLong(value);
            }
            else if (targetType.IsEnum)
            {
                return (T)ParseEnum(targetType, value);
            }

            // 使用 TypeConverter 缓存进行转换
            TypeConverter converter = _typeConverterCache.GetOrCreate(targetType, key =>
            {
                return TypeDescriptor.GetConverter(key);
            });

            if (converter != null && converter.CanConvertFrom(value.GetType()))
            {
                try
                {
                    return (T)converter.ConvertFrom(value);
                }
                catch
                {
                    return default;
                }
            }

            // 最后尝试直接转换
            try
            {
                return (T)Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
            }
            catch
            {
                return default;
            }
        }

        private static int ParseInt(object value)
        {
            if (value is int i)
                return i;
            if (value is string s && int.TryParse(s, out int result))
                return result;
            return default;
        }

        private static DateTime ParseDateTime(object value)
        {
            if (value is DateTime dt)
                return dt;
            if (value is string s && DateTime.TryParse(s, out DateTime result))
                return result;
            return default;
        }

        private static bool ParseBool(object value)
        {
            if (value is bool b)
                return b;
            if (value is string s && bool.TryParse(s, out bool result))
                return result;
            return default;
        }

        private static string ParseString(object value)
        {
            if (value is string s)
                return s;
            return value.ToString();
        }

        private static decimal ParseDecimal(object value)
        {
            if (value is decimal d)
                return d;
            if (value is string s && decimal.TryParse(s, out decimal result))
                return result;
            return default;
        }

        private static double ParseDouble(object value)
        {
            if (value is double d)
                return d;
            if (value is string s && double.TryParse(s, out double result))
                return result;
            return default;
        }

        private static float ParseFloat(object value)
        {
            if (value is float f)
                return f;
            if (value is string s && float.TryParse(s, out float result))
                return result;
            return default;
        }

        private static short ParseShort(object value)
        {
            if (value is short s)
                return s;
            if (value is string str && short.TryParse(str, out short result))
                return result;
            return default;
        }

        private static long ParseLong(object value)
        {
            if (value is long l)
                return l;
            if (value is string s && long.TryParse(s, out long result))
                return result;
            return default;
        }

        private static object ParseEnum(Type enumType, object value)
        {
            string key = $"{enumType.FullName}_{value}";
            if (_enumCache.TryGetValue(key, out object result))
            {
                return result;
            }

            if (value is string s && Enum.TryParse(enumType, s, true, out result))
            {
                _enumCache[key] = result;
                return result;
            }

            if (value is int i)
            {
                result = Enum.ToObject(enumType, i);
                _enumCache[key] = result;
                return result;
            }

            return default;
        }
    }
}
