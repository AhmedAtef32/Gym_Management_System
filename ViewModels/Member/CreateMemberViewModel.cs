using GYM_Project.Enums;
using System.ComponentModel.DataAnnotations;

namespace GYM_Project.ViewModels.Member;

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Phone number is required")]
    [DataType(DataType.PhoneNumber, ErrorMessage = "Please enter a valid phone number")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "Phone number must be 11 characters")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Date of birth is required")]
    [DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }

    [Required(ErrorMessage = "Building number is required")]
    [Range(1, 1000, ErrorMessage = "Building number must be between 1 to 1000")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Street must be between 3 and 150 characters")]
    public string Street { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
    public string City { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender")]
    public Gender Gender { get; set; }

}
