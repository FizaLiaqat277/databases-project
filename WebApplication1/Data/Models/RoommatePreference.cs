namespace WebApplication1.Data.Models
{
    public class RoommatePreference
    {
        public int PreferenceId { get; set; }
        public int ApplicationId { get; set; }
        public int PreferredRoommateId { get; set; }
        public int? PreferenceOrder { get; set; }

        // Navigation Properties
        public virtual AccommodationApplication? Application { get; set; }
        public virtual Student? PreferredRoommate { get; set; }
    }
}