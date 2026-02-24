namespace TicketManagment.Models
{
    public class TicketStatusLog
    {
        public int Id { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }

        public string OldStatus { get; set; }
        public string NewStatus { get; set; }

        public int ChangedBy { get; set; }
        public User ChangedByUser { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}
