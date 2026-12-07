using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практическая_работа_7_ПМ
{
    public class Robot
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int Battery { get; set; }
        public string Status { get; set; }
        public Robot()
        {
            Name = "Тедди";
            Type = "Охранник";
            Battery = 100;
            Status = "Готов";
        }

        /// 1. Текущее состояние
        public string GetState()
        {
            return $"Имя: {Name}\nТип: {Type}\nЗаряд: {Battery}%\nСтатус: {Status}";
        }

        /// 2. Зарядка. Не позволяет зарядить больше 100%.
        public string Charge(int p)
        {
            // Проверка на некорректный ввод
            if (p <= 0)
                return "Ошибка: процент зарядки должен быть больше нуля.";

            // Проверка, если батарея уже полная
            if (Battery >= 100)
                return "Ошибка: батарея уже заряжена на 100%.";

            Battery += p;  // Добавляем заряд

            // Проверка на перезаряд (например, если заряжаем на 1000%)
            if (Battery > 100)
            {
                Battery = 100;
                return "Внимание: зарядка остановлена. Достигнут максимум (100%).";
            }
            return $"Успешно заряжено. Текущий заряд: {Battery}%.";
        }

        /// 3. Работа. Тратит заряд в зависимости от типа.
        public string Work()
        {
            // Проверка, если робот сломан
            if (Status == "Неисправен")
                return "Ошибка: робот неисправен! Сначала выполните ремонт.";

            // Определяем расход заряда
            int drain = 15;
            if (Type == "Уборщик") drain = 30;
            else if (Type == "Охранник") drain = 20;

            // Проверка, хватит ли заряда на работу
            if (Battery < drain)
                return $"Ошибка: недостаточно заряда! Для работы нужно {drain}%.";

            Battery -= drain;

            // Проверка на критический уровень
            if (Battery < 15)
            {
                Status = "Неисправен";
                return $"Работа выполнена (потрачено {drain}%). Внимание: критический заряд! Робот сломался.";
            }
            return $"Работа выполнена (потрачено {drain}%). Остаток заряда: {Battery}%.";
        }

        /// 4. Ремонт. Восстанавливает статус.
        public string Repair()
        {
            // Проверка, если ремонт не нужен
            if (Status == "Готов")
                return "Ремонт не требуется: робот исправен.";

            // Проверка, хватит ли заряда для ремонта
            if (Battery < 5)
                return "Ошибка: недостаточно заряда для ремонта (нужно минимум 5%).";

            Battery -= 5;
            Status = "Готов";
            return "Ремонт успешно завершен. Статус: Готов.";
        }

        /// 5. Перезагрузка. Сброс к заводским настройкам.
        public string Reset()
        {
            Name = "Робби";
            Type = "Помощник";
            Battery = 50;
            Status = "Готов";
            return "Выполнена перезагрузка. Установлены заводские параметры.";
        }

        /// 6. Диагностика. Вывод рекомендаций.
        public string Diagnose()
        {
            string res = "~~~ Диагностика ~~~\n";

            if (Status != "Готов")
                res += "• Ошибка: обнаружена неисправность. Требуется ремонт.\n";
            else
                res += "• Системы в норме.\n";

            if (Battery <= 20)
                res += "• Внимание: низкий заряд! Рекомендуется зарядка.\n";
            else
                res += $"• Заряд в норме ({Battery}%).\n";

            return res;
        }
    }
}