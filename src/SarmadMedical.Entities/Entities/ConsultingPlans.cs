using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class ConsultingPlans : BaseEntity
{
    
    public bool? VoiceCalls { get; set; }
    public string? VoiceCallsPrice { get; set; }
    
    public bool? VideoCall { get; set; }
    public string? VideoCallPrice { get; set; }
    
    public bool? SmsConversation { get; set; }
    public string? SmsConversationPrice { get; set; }
}