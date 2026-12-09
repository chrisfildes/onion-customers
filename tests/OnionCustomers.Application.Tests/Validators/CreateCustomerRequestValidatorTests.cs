using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Validators;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Application.Tests.Validators;

public class CreateCustomerRequestValidatorTests
{
    private readonly CreateCustomerRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenCommandIsValid_Passes()
    {
        Assert.True(_validator.Validate(new CreateCustomerRequest("Ada Lovelace", "ada@example.com")).IsValid);
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_Fails()
    {
        Assert.False(_validator.Validate(new CreateCustomerRequest("", "ada@example.com")).IsValid);
    }

    [Fact]
    public void Validate_WhenNameIsAtMaxLength_Passes()
    {
        var name = new string('a', Customer.NameMaxLength);

        Assert.True(_validator.Validate(new CreateCustomerRequest(name, "ada@example.com")).IsValid);
    }

    [Fact]
    public void Validate_WhenNameIsTooLong_Fails()
    {
        var name = new string('a', Customer.NameMaxLength + 1);

        Assert.False(_validator.Validate(new CreateCustomerRequest(name, "ada@example.com")).IsValid);
    }

    [Fact]
    public void Validate_WhenEmailIsEmpty_Fails()
    {
        Assert.False(_validator.Validate(new CreateCustomerRequest("Ada Lovelace", "")).IsValid);
    }

    [Fact]
    public void Validate_WhenEmailIsNotAnEmail_Fails()
    {
        Assert.False(_validator.Validate(new CreateCustomerRequest("Ada Lovelace", "not-an-email")).IsValid);
    }

    [Fact]
    public void Validate_WhenEmailIsAtMaxLength_Passes()
    {
        var email = new string('a', Customer.EmailMaxLength - "@example.com".Length) + "@example.com";

        Assert.True(_validator.Validate(new CreateCustomerRequest("Ada Lovelace", email)).IsValid);
    }

    [Fact]
    public void Validate_WhenEmailIsTooLong_Fails()
    {
        var email = new string('a', Customer.EmailMaxLength + 1 - "@example.com".Length) + "@example.com";

        Assert.False(_validator.Validate(new CreateCustomerRequest("Ada Lovelace", email)).IsValid);
    }
}
