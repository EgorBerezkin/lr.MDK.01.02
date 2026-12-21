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
            DriverManager manager = new DriverManager();
            manager.AddDriver("Иванов Иван Иванович", "+7 (900) 123-45-67");

            Assert.AreEqual(1, manager.GetAllDrivers().Count);
        }
        // добавление данных без ФИО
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

            Assert.IsTrue(result);
            Assert.AreEqual(0, manager.GetAllDrivers().Count);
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

        [TestMethod]
        public void UpdateDriver_EmptyFio_ThrowsException()
        {
            DriverManager manager = new DriverManager();
            Driver driver = manager.AddDriver("Иванов Иван Иванович", "+7 (900) 123-45-67");

            Assert.ThrowsException<ArgumentException>(() => manager.UpdateDriver( driver.Id, "", "+7 (900) 123-45-67"));
        }
    }
}
