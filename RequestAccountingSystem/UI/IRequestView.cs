using System.Collections.Generic;
using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.UI
{
    public interface IRequestView
    {
        void ShowRequests(List<Request> requests);
        void OpenRequestForm();
        void ShowMessage(string message);
    }
}