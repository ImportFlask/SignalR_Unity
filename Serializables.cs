using System;
using Newtonsoft.Json;
using System.Globalization;

using static Vector2D;

namespace NetworkSerialization
{
    [System.Serializable]
    public struct SerializableColor
    {
        public float r;
        public float g;
        public float b;
        public float a;

        public static implicit operator Color(SerializableColor color)
        {
            return new Color(color.r, color.g, color.b, color.a);
        }

        public static implicit operator SerializableColor(Color color)
        {
            return new SerializableColor
            {
                r = color.r,
                g = color.g,
                b = color.b,
                a = color.a
            };
        }

        public static string ToJson(SerializableColor obj)
        {
            return JsonConvert.SerializeObject(obj, new JsonSerializerSettings
            {
                Culture = CultureInfo.InvariantCulture
            });
        }

        public static SerializableColor FromJson(string json)
        {
            return JsonConvert.DeserializeObject<SerializableColor>(json, new JsonSerializerSettings
            {
                Culture = CultureInfo.InvariantCulture
            });
        }
    }

    [System.Serializable]
    public struct SerializableVector2
    {
        public float x;
        public float y;

        public SerializableVector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public void SetPosition(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static implicit operator Vector2D(SerializableVector2 vec)
        {
            return new Vector2D(vec.x, vec.y);
        }

        public static implicit operator SerializableVector2(Vector2D vec)
        {
            return new SerializableVector2
            {
                x = vec.x,
                y = vec.y
            };
        }
    }
}