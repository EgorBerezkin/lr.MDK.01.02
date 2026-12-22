# lr.MDK.01.02

2. Библиотека классов
В ней оставляем два класса.

Dish.cs — модель блюда:
namespace LibraryRestaurant
{
    public class Dish
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }

        public Dish(string name, string category, decimal price)
        {
            Name = name;
            Category = category;
            Price = price;
        }
    }
}


DishSearchService.cs — логика поиска:
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryRestaurant
{
    public class DishSearchService
    {
        private List<Dish> dishes = new List<Dish>()
        {
            new Dish("Кока-кола", "Напитки", 150),
            new Dish("Апельсиновый сок", "Напитки", 180),
            new Dish("Чай", "Напитки", 100),

            new Dish("Цезарь", "Салаты", 350),
            new Dish("Оливье", "Салаты", 280),
            new Dish("Греческий салат", "Салаты", 320),

            new Dish("Стейк", "Горячее", 650),
            new Dish("Куриная грудка", "Горячее", 420),
            new Dish("Картофель с мясом", "Горячее", 380)
        };

        public List<Dish> SearchByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return dishes;
            }

            return dishes.Where(d =>
                d.Category.IndexOf(
                    category,
                    StringComparison.OrdinalIgnoreCase
                ) >= 0
            ).ToList();
        }
    }
}


3. Проект модульного тестирования
Создаём проект MSTest и добавляем ссылку на LibraryRestaurant.

В нём создаём DishSearchServiceTests.cs:
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LibraryRestaurant;

namespace TestRestaurantSearch
{
    [TestClass]
    public class DishSearchServiceTests
    {
        private DishSearchService service = new DishSearchService();

        [TestMethod]
        public void SearchByCategory_Drinks_ReturnsThreeDishes()
        {
            var result = service.SearchByCategory("Напитки");

            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void SearchByCategory_Salads_ReturnsThreeDishes()
        {
            var result = service.SearchByCategory("Салаты");

            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void SearchByCategory_PartialText_ReturnsThreeDishes()
        {
            var result = service.SearchByCategory("гор");

            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void SearchByCategory_Empty_ReturnsAllDishes()
        {
            var result = service.SearchByCategory("");

            Assert.AreEqual(9, result.Count);
        }

        [TestMethod]
        public void SearchByCategory_NotFound_ReturnsEmpty()
        {
            var result = service.SearchByCategory("Десерты");

            Assert.AreEqual(0, result.Count);
        }
    }
}
