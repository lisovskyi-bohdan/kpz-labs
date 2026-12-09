using System.Runtime.CompilerServices;
using QueueSystem.Library;

namespace QueueSystem.App
{
    // Допоміжний клас: показує ідентифікатори об'єктів-одинаків.
    // У всіх формах числа однакові, отже це ті самі екземпляри.
    public static class SingletonInfo
    {
        public static string Describe()
        {
            int db = RuntimeHelpers.GetHashCode(DbManager.GetInstance());
            int logger = RuntimeHelpers.GetHashCode(Logger.GetInstance());
            int saver = RuntimeHelpers.GetHashCode(DocumentSaver.GetInstance());
            return $"Екземпляри: DbManager #{db}   Logger #{logger}   DocumentSaver #{saver}";
        }
    }
}
