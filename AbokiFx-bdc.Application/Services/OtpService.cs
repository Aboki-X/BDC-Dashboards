using AbokiFx_bdc.Application.Contracts;
using Microsoft.Extensions.Caching.Memory;
using Serilog;

namespace AbokiFx_bdc.Application.Services
{
    public class OtpService : IOtpService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger _logger;
        private readonly TimeSpan _otpExpiration = TimeSpan.FromMinutes(5);

        public OtpService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _logger = Log.ForContext<OtpService>();
        }

        public Task<string> GenerateOtpAsync(string userId)
        {
            try
            {
                var normalizedId = userId.Trim().ToLower();
                _logger.Information("Generating 6-digit OTP for identity: {UserId}", normalizedId);

                var otp = new Random().Next(100000, 999999).ToString();
                var cacheKey = $"otp_{normalizedId}";

                _memoryCache.Set(cacheKey, otp, _otpExpiration);
                _logger.Information("OTP generated and cached successfully for: {UserId} with expiration {ExpirationMinutes}m",
                    normalizedId, _otpExpiration.TotalMinutes);

                return Task.FromResult(otp);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error generating OTP for identity: {UserId}", userId);
                throw;
            }
        }

        public Task<bool> ValidateOtpAsync(string userId, string otp)
        {
            try
            {
                var normalizedId = userId.Trim().ToLower();
                _logger.Information("Validating OTP for identity: {UserId}", normalizedId);

                var cacheKey = $"otp_{normalizedId}";

                if (_memoryCache.TryGetValue(cacheKey, out string? storedOtp))
                {
                    var isMatch = storedOtp == otp;
                    if (isMatch)
                    {
                        _logger.Information("OTP successfully validated for identity: {UserId}", normalizedId);
                    }
                    else
                    {
                        _logger.Warning("OTP mismatch for identity: {UserId}", normalizedId);
                    }
                    return Task.FromResult(isMatch);
                }

                _logger.Warning("No active or unexpired OTP found in cache for identity: {UserId}", normalizedId);
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error validating OTP for identity: {UserId}", userId);
                throw;
            }
        }

        public Task ClearOtpAsync(string userId)
        {
            try
            {
                var normalizedId = userId.Trim().ToLower();
                _logger.Information("Clearing cached OTP for identity: {UserId}", normalizedId);

                var cacheKey = $"otp_{normalizedId}";
                _memoryCache.Remove(cacheKey);

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error clearing OTP for identity: {UserId}", userId);
                throw;
            }
        }
    }
}
