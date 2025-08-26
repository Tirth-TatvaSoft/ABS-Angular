using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using Riok.Mapperly.Abstractions;

namespace AppointmentBookingSystemService.Mappers;

[Mapper]
public partial class FeedbackMapper
{
    [MapProperty(nameof(FeedbackRequest.Comment), nameof(Feedback.Reviews))]
    [MapValue(nameof(Feedback.IsDeleted), false)]
    [MapperIgnoreSource(nameof(FeedbackRequest.AppointmentId))]
    [MapperIgnoreTarget(nameof(Feedback.Appointments))]
    [MapperIgnoreTarget(nameof(Feedback.CreatedAt))]
    [MapperIgnoreTarget(nameof(Feedback.FeedbackId))]
    [MapperIgnoreTarget(nameof(Feedback.ModifiedAt))]
    [MapperIgnoreTarget(nameof(Feedback.ModifiedAt))]
    private partial Feedback FeedbackREquestToFeedback(FeedbackRequest request);

    public Feedback MapFeedbackREquestToFeedback(FeedbackRequest request)
    {
        Feedback feedback = FeedbackREquestToFeedback(request);
        feedback.CreatedAt = DateTime.UtcNow;
        feedback.ModifiedAt = DateTime.UtcNow;
        return feedback;
    }
}
