using System;
using System.Collections.Generic;
using System.Linq;
using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.RequestManagement
{
    public class RequestService : IRequestService
    {
        private readonly List<Request> requests;

        public RequestService(List<Request> requests)
        {
            this.requests = requests
                ?? throw new ArgumentNullException(nameof(requests));
        }

        // Создание заявки
        public void CreateRequest(Request request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (requests.Any(r => r.Id == request.Id))
                throw new InvalidOperationException(
                    "Заявка с таким ID уже существует.");

            requests.Add(request);
        }

        // Обновление заявки
        public void UpdateRequest(Request request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var existing = GetRequest(request.Id);

            if (existing == null)
                throw new InvalidOperationException(
                    "Заявка не найдена.");

            existing.Title = request.Title;
            existing.Description = request.Description;
            existing.Status = request.Status;
        }

        // Удаление заявки
        public void DeleteRequest(int id)
        {
            var request = GetRequest(id);

            if (request != null)
                requests.Remove(request);
        }

        // Получение заявки по идентификатору
        public Request GetRequest(int id)
        {
            return requests.FirstOrDefault(r => r.Id == id);
        }
    }
}