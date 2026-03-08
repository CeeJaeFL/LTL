using System.ComponentModel.DataAnnotations;

namespace LTL.Common.Contracts.Requests
{
    // <summary>
    // Request DTOs for User operations. These are the objects that must be passed in as an object to retrieve data.
    // </summary>

    public record GetUserRequest
    {
        [Required]
        public required int Id { get; init; }
    }

    public record CreateUserRequest
    {
        [Required]
        [StringLength(20, MinimumLength = 2)]
        public required string FirstName { get; init; }

        [Required]
        [StringLength(20, MinimumLength = 2)]
        public required string LastName { get; init; }

        [Required]
        [StringLength(20, MinimumLength = 4)]
        public required string Username { get; init; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public required string Email { get; init; }

        [Required]
        [StringLength(256, MinimumLength = 9)]
        public required string Password { get; init; }

        [StringLength(20)]
        public string PhoneNumber { get; init; } = null!;

    }

    public record UpdateUserRequest
    {
        [Required]
        public int Id { get; init; }

        [Required]
        [StringLength(20)]
        public required string FirstName { get; init; }

        [Required]
        [StringLength(20)]
        public required string LastName { get; init; }

        [Required]
        [EmailAddress]
        [StringLength(20)]
        public required string Email { get; init; }
    }

    public record DeleteUserRequest
    {
        [Required]
        public required int Id { get; init; }
    }
}
