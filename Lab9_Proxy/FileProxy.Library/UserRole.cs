namespace FileProxy.Library
{
    // Ролі користувачів, права яких перевіряє проксі
    public enum UserRole
    {
        Guest,      // лише перегляд і читання
        User,       // + створення та редагування файлів
        Admin       // + видалення файлів
    }
}
