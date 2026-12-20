using Microsoft.VisualStudio.TestTools.UnitTesting;
using RequestAccountingSystem.Core;
using RequestAccountingSystem.RequestManagement;
using RequestAccountingSystem.Search;
using System.Collections.Generic;

namespace RequestAccountingSystem.Tests
{
    [TestClass]
    public class IntegrationTests
    {
        [TestMethod]
        public void CreateUpdateAndSearchRequest_IntegrationTest()
        {
            // Подготовка общего хранилища
            var requests = new List<Request>();

            var requestService = new RequestService(requests);
            var searchService = new SearchService(requests);

            // Создание заявки
            requestService.CreateRequest(new Request
            {
                Id = 1,
                Title = "Ремонт компьютера",
                Description = "Не включается компьютер",
                Status = RequestStatus.New
            });

            // Проверка создания заявки
            Assert.IsNotNull(requestService.GetRequest(1));

            // Изменение статуса заявки
            requestService.UpdateRequest(new Request
            {
                Id = 1,
                Title = "Ремонт компьютера",
                Description = "Не включается компьютер",
                Status = RequestStatus.InProgress
            });

            // Поиск заявки
            var result = searchService.SearchRequests("Ремонт");

            // Проверка результатов
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1, result[0].Id);
            Assert.AreEqual(RequestStatus.InProgress, result[0].Status);

            // Проверка фильтрации по статусу
            var filtered = searchService.FilterByStatus(
                RequestStatus.InProgress);

            Assert.AreEqual(1, filtered.Count);
            Assert.AreEqual(1, filtered[0].Id);
        }
    }
}