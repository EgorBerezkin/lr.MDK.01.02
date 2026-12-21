using System;
using System.Collections.Generic;
using DriverApp;

namespace LibraryDrivers
{
    public class DriverManager
    {
        private List<Driver> drivers = new List<Driver>();  // создание списка водителец
        private int nextId = 1;

        public Driver AddDriver(string fio, string phone)  // добавление водителя, метод принимает фио и телефон
        {
            // проверка, что поля заполнены
            if (string.IsNullOrWhiteSpace(fio))
            {
                throw new ArgumentException("Введите ФИО!");
            }
            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Введите телефон!");
            }

            Driver driver = new Driver(nextId, fio, phone);
            // создаётся водитель и добавляется в список
            drivers.Add(driver);
            nextId++;
            return driver;
        }
        public bool UpdateDriver(int id, string fio, string phone)
        {
            // проверка что фио и телефон не пустой
            if (string.IsNullOrWhiteSpace(fio))
            {
                throw new ArgumentException("Введите ФИО!");
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Введите телефон!");
            }
            // поиск водителя по его id
            Driver driver = drivers.Find(d => d.Id == id);
            // если водитель не найден, возвращает false
            if (driver == null)
            {
                return false;
            }
            // если найден изменяем данные
            driver.Fio = fio;
            driver.Phone = phone;

            return true;
        }

        public bool RemoveDriver(int id) // метод ищет водителя по идентификатору
        {
            // если водитель найден, удаляет его, возвращает true
            Driver driver = drivers.Find(d => d.Id == id);
            // если не найден - возвращает false
            if (driver == null)
            {
                return false;
            }
            drivers.Remove(driver);
            return true;
        }
        
        public List<Driver> GetAllDrivers() // возвращение списка всех водителей
        {
            return drivers;
        }
    }
}
