using System;
using DriverApp;
using LibraryDrivers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestDriver
{
    [TestClass]
    public class DriverManagerTests
    {
        // добавление правильных данных
        [TestMethod]
        public void AddDriver_ValidData_DriverAdded()
        {
            DriverManager manager = new DriverManager(); // создание объекта DriverManager, отвечающий за управление списком водителей
            manager.AddDriver("Иванов Иван Иванович", "+7 (900) 123-45-67"); // добавление водителя с правильными данными

            Assert.AreEqual(1, manager.GetAllDrivers().Count); // проверяем количество водителей в списке, то есть получаем список водителей, возвращаем количество элементов
        }
        // добавление данных без ФИО, ArgumentException проверяет, что программа выдаст ошибку
        [TestMethod]
        public void AddDriver_EmptyFio_ThrowsException()
        {
            DriverManager manager = new DriverManager();
            Assert.ThrowsException<ArgumentException>(() => manager.AddDriver("", "+7 (900) 123-45-67"));
        }
        // добавление данных без номера телефона
        [TestMethod]
        public void AddDriver_EmptyPhone_ThrowsException()
        {
            DriverManager manager = new DriverManager();
            Assert.ThrowsException<ArgumentException>(() => manager.AddDriver("Иванов Иван Иванович", ""));
        }
        // удаление существующего водителя
        [TestMethod]
        public void RemoveDriver_ExistingDriver_ReturnsTrue()
        {
            DriverManager manager = new DriverManager();

            Driver driver = manager.AddDriver("Иванов Иван Иванович", "+7 (900) 123-45-67");
            bool result = manager.RemoveDriver(driver.Id);

            Assert.IsTrue(result); // проверяем что метод удаления вернул true
            Assert.AreEqual(0, manager.GetAllDrivers().Count); // проверяем что список стал пустым
        }
        // удаление отсутствующего водителя
        [TestMethod]
        public void RemoveDriver_NonExistingDriver_ReturnsFalse()
        {
            DriverManager manager = new DriverManager();
            bool result = manager.RemoveDriver(100);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UpdateDriver_ValidData_ChangesDriver()
        {
            DriverManager manager = new DriverManager();
            Driver driver = manager.AddDriver("Иванов Иван Иванович", "+7 (900) 123-45-67");
            bool result = manager.UpdateDriver(driver.Id, "Петров Пётр Петрович", "+7 (910) 111-22-33");

            Assert.IsTrue(result);
            Assert.AreEqual("Петров Пётр Петрович", driver.Fio);
            Assert.AreEqual("+7 (910) 111-22-33", driver.Phone);
        }
    }
}
