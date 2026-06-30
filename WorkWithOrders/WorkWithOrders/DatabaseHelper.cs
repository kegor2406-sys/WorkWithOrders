using System;
using System.Data;

namespace WorkWithOrders
{
    /// <summary>
    /// Класс для работы с данными заказов.
    /// Содержит тестовые данные — замените на подключение к своей БД.
    /// </summary>
    public static class DatabaseHelper
    {
        /// <summary>
        /// Возвращает DataTable со всеми заказами.
        /// Замените тело метода на чтение из вашей СУБД (SQL Server, Access, SQLite и т.д.).
        /// </summary>
        public static DataTable GetOrders()
        {
            DataTable table = new DataTable("Заказы");

            // Определение столбцов
            table.Columns.Add("Заказчик",    typeof(string));
            table.Columns.Add("Город",       typeof(string));
            table.Columns.Add("Телефон",     typeof(string));
            table.Columns.Add("Дата заказа", typeof(DateTime));
            table.Columns.Add("Сумма заказа",typeof(decimal));

            // ── Тестовые данные ────────────────────────────────────────────────
            // Замените эти строки на запрос к вашей базе данных
            object[][] rows = new object[][]
            {
                new object[] { "ООО \"Ассоль\"",          "Калуга",        "+79184673398", new DateTime(2026, 6,  6),   2488.00m  },
                new object[] { "ООО \"Кинотеатр Квит\"",  "Железноводск",  "+79884560866", new DateTime(2026, 6, 18),  18800.00m  },
                new object[] { "ООО \"Поляна\"",           "Пятигорск",     "+79198634692", new DateTime(2026, 7, 21), 125000.00m  },
                new object[] { "ИП Петров",                "Москва",        "+79031234567", new DateTime(2026, 5, 10),  45000.00m  },
                new object[] { "ООО \"Ассоль\"",          "Калуга",        "+79184673398", new DateTime(2026, 8,  3),  15000.00m  },
                new object[] { "ЗАО \"Стройком\"",        "Ростов-на-Дону","+79639876543", new DateTime(2026, 4, 15),  87500.00m  },
                new object[] { "ИП Петров",                "Москва",        "+79031234567", new DateTime(2026, 9,  1),  32000.00m  },
            };

            foreach (var row in rows)
                table.Rows.Add(row);

            return table;
        }
    }
}
