using System.Collections.Generic;
using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.Search
{
    public interface ISearchService
    {
        List<Request> SearchRequests(string query);
        List<Request> FilterByStatus(RequestStatus status);
    }
}