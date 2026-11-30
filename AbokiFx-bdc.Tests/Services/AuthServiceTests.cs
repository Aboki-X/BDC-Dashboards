using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Application.Services;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Moq;

namespace AbokiFx_bdc.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IAuthRepository> _authRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IOtpService> _otpServiceMock;
        private readonly IMemoryCache _memoryCache;
        private readonly IConfiguration _configuration;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _authRepoMock = new Mock<IAuthRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _emailServiceMock = new Mock<IEmailService>();
            _otpServiceMock = new Mock<IOtpService>();
            _memoryCache = new MemoryCache(new MemoryCacheOptions());

            var inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Key", "SuperSecretTestKeyForJwtTokenGeneration123456!" },
                { "Jwt:Issuer", "AbokiFxTest" },
                { "Jwt:Audience", "AbokiFxTestUsers" },
                { "Jwt:DurationInMinutes", "60" }
            };
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _authService = new AuthService(
                _authRepoMock.Object,
                _unitOfWorkMock.Object,
                _emailServiceMock.Object,
                _otpServiceMock.Object,
                _memoryCache,
                _configuration);
        }

        [Fact]
        public async Task SendVerificationCodeAsync_ValidNewEmail_SendsOtpAndReturnsSuccess()
        {
            // Arrange
            var dto = new SendVerificationCodeDto { Email = "admin@testbdc.com" };
            _authRepoMock.Setup(r => r.UserExistsByEmailAsync("admin@testbdc.com")).ReturnsAsync(false);
            _unitOfWorkMock.Setup(u => u.BdcCompanies.ExistsByEmailAsync("admin@testbdc.com")).ReturnsAsync(false);
            _otpServiceMock.Setup(o => o.GenerateOtpAsync("admin@testbdc.com")).ReturnsAsync("123456");
            _emailServiceMock.Setup(e => e.SendVerificationCodeEmailAsync("admin@testbdc.com", "123456")).ReturnsAsync(true);

            // Act
            var result = await _authService.SendVerificationCodeAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(200, result.Code);
            _emailServiceMock.Verify(e => e.SendVerificationCodeEmailAsync("admin@testbdc.com", "123456"), Times.Once);
        }

        [Fact]
        public async Task VerifyVerificationCodeAsync_ValidCode_ReturnsSuccess()
        {
            // Arrange
            var dto = new VerifyVerificationCodeDto { Email = "admin@testbdc.com", Code = "123456" };
            _otpServiceMock.Setup(o => o.ValidateOtpAsync("admin@testbdc.com", "123456")).ReturnsAsync(true);

            // Act
            var result = await _authService.VerifyVerificationCodeAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(200, result.Code);
        }

        [Fact]
        public async Task RegisterAsync_ValidOnboarding_CreatesCompanyAdminUserAndCompanyWallet()
        {
            // Arrange
            var model = new RegisterDto
            {
                CompanyName = "Test BDC Ltd",
                State = "Lagos",
                City = "Ikeja",
                Email = "admin@testbdc.com",
                Password = "Password123!",
                VerificationCode = "123456",
                FirstName = "John",
                LastName = "Doe"
            };

            _otpServiceMock.Setup(o => o.ValidateOtpAsync("admin@testbdc.com", "123456")).ReturnsAsync(true);
            _authRepoMock.Setup(r => r.UserExistsByEmailAsync("admin@testbdc.com")).ReturnsAsync(false);
            _unitOfWorkMock.Setup(u => u.BdcCompanies.ExistsByEmailAsync("admin@testbdc.com")).ReturnsAsync(false);
            _unitOfWorkMock.Setup(u => u.BdcCompanies.ExistsByNameAsync("Test BDC Ltd")).ReturnsAsync(false);
            _unitOfWorkMock.Setup(u => u.NigeriaLocations.GetStateByNameAsync("Lagos"))
                .ReturnsAsync(new NigeriaState { Id = 25, Name = "Lagos" });

            BdcCompany? capturedCompany = null;
            _unitOfWorkMock.Setup(u => u.BdcCompanies.AddAsync(It.IsAny<BdcCompany>()))
                .Callback<BdcCompany>(c => capturedCompany = c)
                .Returns(Task.CompletedTask);

            Wallet? capturedWallet = null;
            _unitOfWorkMock.Setup(u => u.Wallets.AddWallet(It.IsAny<Wallet>()))
                .Callback<Wallet>(w => capturedWallet = w)
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

            var createdUser = new AbokiFxUser
            {
                Id = "user-1",
                Email = model.Email,
                UserName = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };
            _authRepoMock.Setup(r => r.RegisterAdminUserAsync(model, It.IsAny<string>()))
                .ReturnsAsync(ResponseDto<AbokiFxUser>.Success(createdUser, "Admin user created."));
            _authRepoMock.Setup(r => r.GetRolesAsync(createdUser))
                .ReturnsAsync(new List<string> { "BdcAdmin" });

            // Act
            var result = await _authService.RegisterAsync(model);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(201, result.Code);
            Assert.NotNull(capturedCompany);
            Assert.Equal("Test BDC Ltd", capturedCompany!.CompanyName);
            Assert.NotNull(capturedWallet);
            Assert.Null(capturedWallet!.UserId);
            Assert.Equal(capturedCompany.Id, capturedWallet.BdcCompanyId);
            Assert.Equal("NGN", capturedWallet.Currency);
            _authRepoMock.Verify(r => r.RegisterAdminUserAsync(model, capturedCompany.Id), Times.Once);
        }
    }
}
