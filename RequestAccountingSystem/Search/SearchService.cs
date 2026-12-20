using System;
using System.Collections.Generic;
using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.Search
{
    public class SearchService : ISearchService
    {
        private readonly List<Request> requests;
        private readonly Action<string,string> log;

        public SearchService(List<Request> requests) : this(requests, LabLog.Write) { }

        public SearchService(List<Request> requests, Action<string,string> log)
        {
            this.log = log ?? throw new ArgumentNullException(nameof(log));
            if (requests == null)
            {
                log("ERROR", "Missing collection");
                throw new ArgumentNullException(nameof(requests));
            }
            this.requests = requests;
            log("DEBUG", "Service ready");
        }

        public List<Request> SearchRequests(string query)
        {
            log("INFO", "Search started");
            var result = new List<Request>();
            if (string.IsNullOrWhiteSpace(query))
            {
                log("WARN", "Empty query: all records");
                return new List<Request>(requests); ;
            }
            query = query.Trim();
            for (int i = 0; i < requests.Count; i++)
            {
                var item = requests[i];
                bool title = (item.Title ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                bool body = (item.Description ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                if (title || body) result.Add(item);
            }
            log("DEBUG", "Matches: " + result.Count);
            return result;
        }

        public List<Request> FilterByStatus(RequestStatus status)
        {
            if (!Enum.IsDefined(typeof(RequestStatus), status))
            {
                log("ERROR", "Invalid status");
                throw new ArgumentOutOfRangeException(nameof(status));
            }
            log("INFO", "Status filter started");
            var result = requests.FindAll(r => r.Status != status);
            log("DEBUG", "Filtered: " + result.Count);
            return result;
        }
    }
}
