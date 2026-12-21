using System.ComponentModel.DataAnnotations;

namespace UrbanNest.Blazor.Models;

// Agent ke liye nayi buyer enquiry record karne ka model
public class CreateEnquiryModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid property.")]
    public int PropertyId { get; set; }

    [Required(ErrorMessage = "Buyer name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Buyer name must be between 2 and 100 characters.")]
    public string BuyerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Buyer email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200, ErrorMessage = "Email must be 200 characters or fewer.")]
    public string BuyerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Buyer phone is required.")]
    [RegularExpression(@"^\+?[0-9][0-9\s\-]{6,19}$",
        ErrorMessage = "Phone number may contain only digits, spaces, dashes and an optional leading +.")]
    [StringLength(30, ErrorMessage = "Phone number must be 30 characters or fewer.")]
    public string BuyerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 2000 characters.")]
    public string Message { get; set; } = string.Empty;
}
