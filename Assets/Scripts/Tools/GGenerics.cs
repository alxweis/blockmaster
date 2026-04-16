using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class GGenerics
{
    public static Texture2D ColorTex2D(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }

    public static int TryParseInt(this string s, int defaultResult = 0)
    {
        int result;
        return int.TryParse(s, out result) ? result : defaultResult;
    }

    public static void Shuffle<T>(this List<T> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    public static Texture2D Tex2D(this Sprite sprite)
    {
        if (sprite == null)
        {
            return null;
        }

        if (sprite.rect.width != sprite.texture.width)
        {
            Texture2D newText = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
            newText.SetPixels(sprite.texture.GetPixels());
            newText.Apply();
            return newText;
        }
        else
            return sprite.texture;
    }

    public static Texture2D OverlapTex2D(this List<Sprite> sprites)
    {
        if (sprites == null || sprites.Count == 0)
        {
            return null;
        }

        Texture2D tex = sprites[0].Tex2D();
        var texPixels = sprites[0].texture.GetPixels();
        for (int i = 1; i < sprites.Count; i++)
        {
            var iconPixels = sprites[i].texture.GetPixels();
            int pixelCount = Mathf.Min(texPixels.Length, iconPixels.Length);
            List<Color> pixels = new List<Color>();
            for (int j = 0; j < pixelCount; j++)
            {
                pixels.Add(texPixels[i] + iconPixels[i]);
            }
            tex.SetPixels(pixels.ToArray());
            tex.Apply();
        }
        return tex;
    }

    public static bool CompareTo<TKey, TValue>(this SerializableDictionary<TKey, TValue> dict1, SerializableDictionary<TKey, TValue> dict2)
    {
        return dict1 != null && dict2 != null && dict1.Count == dict2.Count && !dict1.Except(dict2).Any();
    }

    public static bool ContainsChars(this string s, string value)
    {
        foreach (char c in value)
        {
            if (!s.Contains(c))
            {
                return false;
            }
        }
        return true;
    }

    public static Vector3 BezierCurve(Vector3 a, Vector3 b, float offset, float t)
    {
        Vector3 mid = 0.5f * (a + b) + Vector3.Cross(a + b, Vector3.forward).normalized * offset;
        return (1f - t) * (1f - t) * a + 2f * (1f - t) * t * mid + t * t * b;
    }

    public static float SmootherStep(float t)
    {
        return t * t * t * (t * (6f * t - 15f) + 10f);
    }

    public static string ToNString(this int n)
    {
        NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat;
        nfi.NumberGroupSeparator = " ";
        return n.ToString("N0", nfi);
    }
    public static string ToShortNString(this int n)
    {
        Dictionary<decimal, string> d = new Dictionary<decimal, string>()
        {
            {1, "" },
            {decimal.Parse("1E3", NumberStyles.Any), "k" },
            {decimal.Parse("1E6", NumberStyles.Any), "M" }
        };
        var i = d.Reverse().ToList().Find(o => Mathf.Abs(n) >= o.Key);
        return Math.Round(n / i.Key, 1).ToString() + i.Value;
    }

    public static string UppercaseFirst(this string s)
    {
        // Check for empty string.
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }
        // Return char and concat substring.
        return char.ToUpper(s[0]) + s.Substring(1);
    }

    public static List<T> RandomSublist<T>(this IEnumerable<T> list, int sublistCount)
    {
        return list.OrderBy(x => UnityEngine.Random.value).Take(sublistCount).ToList();
    }

    public static Rect SafeArea()
    {
        Rect safeArea;
        Vector2 minAnchor, maxAnchor;
        safeArea = Screen.safeArea;
        minAnchor = safeArea.position;
        maxAnchor = minAnchor + safeArea.size;
        minAnchor.x /= Screen.width;
        minAnchor.y /= Screen.height;
        maxAnchor.x /= Screen.width;
        maxAnchor.y /= Screen.height;
        return safeArea;
    }

    public static bool IsWideScreen()
    {
        int digits = 3;
        double reference = Math.Round(1920f / 1080f, digits);
        double ratio = Math.Round((float)Screen.height / Screen.width, digits);
        return ratio < reference;
    }

    public static string WithAOrAn(this string s)
    {
        return (s != null && s != "" && "aeiou".Contains(s.ToLower()[0]) ? "an " : "a ") + s;
    }
    public static string ToPlural(this string singular)
    {
        if(singular.LastOrDefault() == 'y')
        {
            return singular.Substring(0, singular.Length - 1) + "ies";
        }
        else if (singular.LastOrDefault() == 'x')
        {
            return singular + "es";
        }
        return singular + "s";
    }

    public static T ParseEnum<T>(this string value)
    {
        return (T)Enum.Parse(typeof(T), value, true);
    }

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
        File.Delete(Application.persistentDataPath + "/livestorage.txt");
        File.Delete(Application.persistentDataPath + "/cheststorage.txt");
    }
}