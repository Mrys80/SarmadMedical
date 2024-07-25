using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class ConsultingPlans : BaseEntity
{
    public int Id { get; set; }
    
    public bool? VoiceCalls { get; set; }
    
    public bool? VideoCall { get; set; }
    
    public bool? SMSConversation { get; set; }
}