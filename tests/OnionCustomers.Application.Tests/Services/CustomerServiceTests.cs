using NSubstitute;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Services;
using OnionCustomers.Application.Validators;
using OnionCustomers.Domain.Common;
using OnionCustomers.Domain.Entities;
using OnionCustomers.Domain.Repositories;

namespace OnionCustomers.Application.Tests.Services;

public class CustomerServiceTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IClock _clock = Substitute.For<IClock>();

    public CustomerServiceTests()
    {
        _clock.UtcNow.Returns(Now);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(Result.Success());
    }

    private CustomerService CreateService() =>
        new(_customerRepository, _unitOfWork, _clock, new CreateCustomerRequestValidator());

    [Fact]
    public async Task CreateAsync_WhenEmailIsNew_AddsCustomerAndSaves()
    {
        var result = await CreateService().CreateAsync(
            new CreateCustomerRequest("Ada Lovelace", "ada@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        _customerRepository.Received(1).Add(Arg.Is<Customer>(c =>
            c.Name == "Ada Lovelace" && c.Email == "ada@example.com" && c.CreatedAtUtc == Now));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WhenEmailAlreadyExists_ReturnsConflict()
    {
        _customerRepository.EmailExistsAsync("ada@example.com", Arg.Any<CancellationToken>()).Returns(true);

        var result = await CreateService().CreateAsync(
            new CreateCustomerRequest("Another Ada", "ada@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        _customerRepository.DidNotReceive().Add(Arg.Any<Customer>());
    }

    [Fact]
    public async Task CreateAsync_WhenSaveHitsDuplicateKey_ReturnsConflict()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(Result.Failure(DatabaseErrors.DuplicateKey));

        var result = await CreateService().CreateAsync(
            new CreateCustomerRequest("Ada Lovelace", "ada@example.com"), TestContext.Current.CancellationToken);

        Assert.Equal("Customers.CustomerEmailAlreadyExists", result.Error.Code);
    }

    [Fact]
    public async Task CreateAsync_WhenRequestIsInvalid_ReturnsValidationErrorAndDoesNotSave()
    {
        var result = await CreateService().CreateAsync(
            new CreateCustomerRequest("", "not-an-email"), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
