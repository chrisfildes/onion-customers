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
        new(_customerRepository, _unitOfWork, _clock, new CreateCustomerRequestValidator(), new SearchCustomersRequestValidator(),
            new UpdateCustomerRequestValidator());

    // ---- CreateAsync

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

    // ---- GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_WhenCustomerExists_ReturnsCustomer()
    {
        _customerRepository.GetByIdAsync(7, Arg.Any<CancellationToken>())
            .Returns(Customer.Create("Ada Lovelace", "ada@example.com", Now));

        var result = await CreateService().GetByIdAsync(7, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("ada@example.com", result.Value.Email);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateService().GetByIdAsync(7, TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    // ---- SearchAsync

    [Fact]
    public async Task SearchAsync_WhenRequestIsValid_ReturnsPageFromRepository()
    {
        IReadOnlyList<Customer> page = [Customer.Create("Grace Hopper", "grace@example.com", Now)];
        _customerRepository.SearchAsync("example", 1, 2, Arg.Any<CancellationToken>()).Returns((page, 3));

        var result = await CreateService().SearchAsync(
            new SearchCustomersRequest("example", PageIndex: 1, PageSize: 2), TestContext.Current.CancellationToken);

        Assert.Equal(["Grace Hopper"], result.Value.Items.Select(c => c.Name));
        Assert.Equal(3, result.Value.TotalCount);
        Assert.Equal(2, result.Value.PageCount);
    }

    [Fact]
    public async Task SearchAsync_WhenRequestIsInvalid_ReturnsValidationError()
    {
        var result = await CreateService().SearchAsync(
            new SearchCustomersRequest(PageSize: 0), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    // ---- UpdateAsync

    [Fact]
    public async Task UpdateAsync_WhenCustomerExists_ChangesCustomerAndSaves()
    {
        var customer = Customer.Create("Ada Lovelace", "ada@example.com", Now.AddDays(-1));
        _customerRepository.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(customer);

        var result = await CreateService().UpdateAsync(
            7, new UpdateCustomerRequest("Ada King", "ada.king@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("Ada King", customer.Name);
        Assert.Equal("ada.king@example.com", customer.Email);
        Assert.Equal(Now, customer.UpdatedAtUtc);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WhenEmailBelongsToAnotherCustomer_ReturnsConflict()
    {
        _customerRepository.GetByIdAsync(7, Arg.Any<CancellationToken>())
            .Returns(Customer.Create("Ada Lovelace", "ada@example.com", Now));
        _customerRepository.EmailExistsForAnotherCustomerAsync("grace@example.com", 7, Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await CreateService().UpdateAsync(
            7, new UpdateCustomerRequest("Ada Lovelace", "grace@example.com"), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WhenCustomerDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateService().UpdateAsync(
            7, new UpdateCustomerRequest("Ada King", "ada.king@example.com"), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task UpdateAsync_WhenRequestIsInvalid_ReturnsValidationError()
    {
        var result = await CreateService().UpdateAsync(
            7, new UpdateCustomerRequest("", "not-an-email"), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
        await _customerRepository.DidNotReceive().GetByIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>());
    }

    // ---- DeleteAsync

    [Fact]
    public async Task DeleteAsync_WhenCustomerExists_RemovesCustomerAndSaves()
    {
        var customer = Customer.Create("Ada Lovelace", "ada@example.com", Now);
        _customerRepository.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(customer);

        var result = await CreateService().DeleteAsync(7, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        _customerRepository.Received(1).Remove(customer);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_WhenCustomerDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateService().DeleteAsync(7, TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
