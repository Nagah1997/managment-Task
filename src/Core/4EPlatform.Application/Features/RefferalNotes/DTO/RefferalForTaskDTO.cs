namespace _4EPlatform.Application.Features.RefferalNotes.DTO
{
    public class RefferalForTaskDTO
    {
        // Refferal
        public Guid ReferralId { get; set; }
        public Guid AssignmentId { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }

        // From User Info 
        public Guid FromUserId { get; set; }
        public string FromUserName { get; set; }
        public string? FromUserJobTitle { get; set; }
        public string? FromUserImage { get; set; }

        // To User Info
        public Guid ToUserId { get; set; }
        public string ToUserName { get; set; }
        public string? ToUserJobTitle { get; set; }
        public string? ToUserImage { get; set; }

    }
}
