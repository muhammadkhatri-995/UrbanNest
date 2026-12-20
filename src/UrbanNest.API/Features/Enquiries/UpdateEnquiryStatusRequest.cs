using System.ComponentModel.DataAnnotations;
namespace UrbanNest.API.Features.Enquiries;


public class UpdateEnquiryStatusRequest
{
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(EnquiryStatus), ErrorMessage = "Status must be Pending, Contacted or Closed.")]
    public EnquiryStatus? Status { get; set; }

}
