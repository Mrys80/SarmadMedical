using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.ConsultingPlans;

public class ConsultingPlansDto : IDto
{
    public int Id { get; set; }
    
    public bool? VoiceCalls { get; set; }
    
    public bool? VideoCall { get; set; }
    
    public bool? SMSConversation { get; set; }
}