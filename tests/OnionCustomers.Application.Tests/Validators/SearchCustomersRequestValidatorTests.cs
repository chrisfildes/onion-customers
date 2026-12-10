using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Validators;

namespace OnionCustomers.Application.Tests.Validators;

public class SearchCustomersRequestValidatorTests
{
    private readonly SearchCustomersRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenQueryHasDefaults_Passes()
    {
        Assert.True(_validator.Validate(new SearchCustomersRequest()).IsValid);
    }

    [Fact]
    public void Validate_WhenTermIsAtMaxLength_Passes()
    {
        Assert.True(_validator.Validate(new SearchCustomersRequest(new string('a', SearchCustomersRequestValidator.TermMaxLength))).IsValid);
    }

    [Fact]
    public void Validate_WhenTermIsTooLong_Fails()
    {
        Assert.False(_validator.Validate(new SearchCustomersRequest(new string('a', SearchCustomersRequestValidator.TermMaxLength + 1))).IsValid);
    }

    [Fact]
    public void Validate_WhenPageIndexIsNegative_Fails()
    {
        Assert.False(_validator.Validate(new SearchCustomersRequest(PageIndex: -1)).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(SearchCustomersRequestValidator.MaxPageSize + 1)]
    public void Validate_WhenPageSizeIsOutOfRange_Fails(int pageSize)
    {
        Assert.False(_validator.Validate(new SearchCustomersRequest(PageSize: pageSize)).IsValid);
    }
}
