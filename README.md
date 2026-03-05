MusicCollectionApp

Приложение для управления музыкальной коллекцией на Windows Forms.

Функциональность
- Просмотр всей музыкальной коллекции
- Топ-10 треков по прослушиваниям с эмодзи
- Фильтрация треков по альбомам
- Подсчет общего времени коллекции

Технологии
- Windows Forms (.NET Framework)
- SQL Server
- System.Data.SqlClient

Структура базы данных
Таблица Tracks:
- Id (INT, PRIMARY KEY)
- Artist (NVARCHAR(50))
- Album (NVARCHAR(50))
- TrackName (NVARCHAR(100))
- Duration (TIME)
- PlayCount (INT)

Установка и запуск
1. Клонировать репозиторий
2. Открыть решение в Visual Studio
3. Восстановить NuGet пакеты
4. Создать базу данных MusicDB в SQL Server
5. Запустить SQL скрипт из документации
6. Изменить строку подключения в DatabaseHelper.cs
7. Запустить приложение
