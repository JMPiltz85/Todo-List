using System.Text.Json;

namespace Todo_List.Helper
{
    /*NOTE: Needed to serialize objects*/

    public static class SessionExtension
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            Console.WriteLine(json);

            session.SetString(key, json);
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

    }
}
