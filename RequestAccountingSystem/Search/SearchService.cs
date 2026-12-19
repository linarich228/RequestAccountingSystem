using System;
using System.Collections.Generic;
using System.Linq;
using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.Search
{
    public class SearchService : ISearchService
    {
        private readonly List<Request> requests;

        public SearchService(List<Request> requests)
        {
            this.requests = requests
                ?? throw new ArgumentNullException(nameof(requests));
        }

        // Поиск заявок по заголовку и описанию
        public List<Request> SearchRequests(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return requests.ToList();
            }

            query = query.Trim();

            return requests.Where(r =>
                (r.Title ?? string.Empty).IndexOf(
                    query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (r.Description ?? string.Empty).IndexOf(
                    query, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
        }

        // Фильтрация заявок по статусу
        public List<Request> FilterByStatus(RequestStatus status)
        {
            return requests
                .Where(r => r.Status == status)
                .ToList();
        }
    }
}