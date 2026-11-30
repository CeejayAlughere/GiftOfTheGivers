using GiftOfTheGivers.Models;
using GiftOfTheGivers.Services;

namespace GiftOfTheGivers.Tests;

public class TaxCertificateServiceTests
{
    [Fact]
    public void GenerateCertificate_ReturnsValidPdfBytes()
    {
        // Arrange
        var donation = new Donation
        {
            Id = 123,
            DonorName = "Test Donor",
            DonorEmail = "test@example.com",
            Amount = 250.00m,
            Currency = "ZAR",
            DonationType = "Once-off",
            DonationDate = DateTime.UtcNow
        };

        var service = new TaxCertificateService();

        // Act
        var pdfBytes = service.GenerateCertificate(donation);

        // Assert
        Assert.NotNull(pdfBytes);
        Assert.NotEmpty(pdfBytes);
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(pdfBytes, 0, 5));
    }
}
