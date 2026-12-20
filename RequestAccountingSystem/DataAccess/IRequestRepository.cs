

using System.Collections.Generic;
using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.DataAccess
{
    public interface IRequestRepository
    {
        void Add(Request request);
        void Update(Request request);
        void Delete(int id);
        Request GetById(int id);
        List<Request> GetAll();
    }
}