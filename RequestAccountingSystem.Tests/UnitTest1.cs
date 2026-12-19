using Microsoft.VisualStudio.TestTools.UnitTesting;
using RequestAccountingSystem.Core;
using RequestAccountingSystem.Search;
using System.Collections.Generic;

namespace RequestAccountingSystem.Tests
{
    [TestClass]
    public class SearchServiceTests
    {
        private SearchService searchService;

        [TestInitialize]
        public void Setup()
        {
            var requests = new List<Request>
            {
                new Request
                {
                    Id = 1,
                    Title = "Ремонт компьютера",
                    Description = "Не включается компьютер",
                    Status = RequestStatus.New
                },
                new Request
                {
                    Id = 2,
                    Title = "Настройка принтера",
                    Description = "Не печатает документы",
                    Status = RequestStatus.InProgress
                },
                new Request
                {
                    Id = 3,
                    Title = "Установка программы",
                    Description = "Установить приложение",
                    Status = RequestStatus.Completed
                }
            };

            searchService = new SearchService(requests);
        }

        // Тест 1. Поиск по заголовку
        [TestMethod]
        public void SearchRequests_ByTitle_ReturnsCorrectRequest()
        {
            var result = searchService.SearchRequests("принтер");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2, result[0].Id);
        }

        // Тест 2. Поиск без учёта регистра
        [TestMethod]
        public void SearchRequests_IgnoreCase_ReturnsCorrectRequest()
        {
            var result = searchService.SearchRequests("РЕМОНТ");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1, result[0].Id);
        }

        // Тест 3. Фильтрация по статусу
        [TestMethod]
        public void FilterByStatus_ReturnsCorrectRequests()
        {
            var result = searchService.FilterByStatus(
                RequestStatus.Completed);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(3, result[0].Id);
        }
        // Тест 4. Поиск по описанию заявки
        [TestMethod]
        public void SearchRequests_ByDescription_ReturnsCorrectRequest()
        {
            var result = searchService.SearchRequests("документы");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2, result[0].Id);
        }

        // Тест 5. Обработка пустого запроса
        [TestMethod]
        public void SearchRequests_EmptyQuery_ReturnsAllRequests()
        {
            var result = searchService.SearchRequests("");

            Assert.AreEqual(3, result.Count);
        }

        // Тест 6. Отсутствие совпадений
        [TestMethod]
        public void SearchRequests_NoMatches_ReturnsEmptyList()
        {
            var result = searchService.SearchRequests("телевизор");

            Assert.AreEqual(0, result.Count);
        }
    }
}
