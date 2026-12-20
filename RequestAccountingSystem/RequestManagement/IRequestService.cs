using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.RequestManagement
{
    public interface IRequestService
    {
        void CreateRequest(Request request);
        void UpdateRequest(Request request);
        void DeleteRequest(int id);
        Request GetRequest(int id);
    }
}