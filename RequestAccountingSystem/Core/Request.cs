


namespace RequestAccountingSystem.Core
{
    public class Request
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public RequestStatus Status { get; set; }
    }
}
