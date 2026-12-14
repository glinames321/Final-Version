using System.Collections.Generic;
using Module1_Catalog;

namespace ОбъединениеМодулей
{
    // Простой класс для записи (бронь/сделка)
    public class Appointment
    {
        public string CarName;
        public string ClientName;
        public string Date;
        public string Status; // Активна / Проведена / Отменена
        public string Note;
    }

    // Простой общий класс для данных, чтобы модули могли работать вместе
    public static class SharedData
    {
        // Общее хранилище автомобилей (модуль 1)
        public static CarStorage Storage = new CarStorage();

        // Простой список клиентов
        public static List<string> Clients = new List<string>();

        // Список записей/сделок
        public static List<Appointment> Appointments = new List<Appointment>();

        // Список пользователей (для модуля 3)
        public static List<string[]> Users = new List<string[]>();
    }
}
