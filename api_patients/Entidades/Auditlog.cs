namespace PatientsApi.Entidades
{
    public class Auditlog
    {
        public long AuditlogId { get; set; }
        public string Entity { get; set; } = null!;
        public int EntityId { get; set; }
        public string Action { get; set; } = null!;
        public string Username { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
