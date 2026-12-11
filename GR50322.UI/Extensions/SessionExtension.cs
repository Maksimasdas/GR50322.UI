using System.Text.Json;

namespace GR50322.UI.Extensions
{
    public static class SessionExtension
    {
        // Сохранить объект в сессию
        public static void Set<T>(this ISession session, string key, T item)
        {
            var serializedItem = JsonSerializer.Serialize(item);
            session.SetString(key, serializedItem);
        }

        // Получить объект из сессии
        public static T? Get<T>(this ISession session, string key)
        {
            var item = session.GetString(key);
            return item == null
                ? default(T) // Возвращаем null, если ничего нет
                : JsonSerializer.Deserialize<T>(item);
        }
    }
}
