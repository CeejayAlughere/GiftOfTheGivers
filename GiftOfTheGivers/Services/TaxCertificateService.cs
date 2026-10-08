using GiftOfTheGivers.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GiftOfTheGivers.Services
{
public class TaxCertificateService
{
public byte[] GenerateCertificate(Donation donation)
{
QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(50);

                page.Header()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("GIFT OF THE GIVERS FOUNDATION")
                            .FontSize(22)
                            .Bold();

                        column.Item()
                            .Text("DONATION TAX CERTIFICATE")
                            .FontSize(16)
                            .Bold();
                    });

                page.Content()
                    .PaddingVertical(30)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        column.Item()
                            .Text("Thank you for supporting humanitarian our relief efforts.")
                            .FontSize(12);

                        column.Item()
                            .LineHorizontal(1);

                        column.Item()
                            .Text($"Donation Reference: #{donation.Id}")
                            .Bold();

                        column.Item()
                            .Text($"Donor Name: {donation.DonorName ?? "Anonymous"}");

                        column.Item()
                            .Text($"Donor Email: {donation.DonorEmail ?? "Not provided"}");

                        column.Item()
                            .Text(
                                $"Donation Amount: {donation.Currency} {donation.Amount:N2}"
                            );

                        column.Item()
                            .Text($"Donation Type: {donation.DonationType}");

                        column.Item()
                            .Text(
                                $"Donation Date: {donation.DonationDate.ToLocalTime():dd MMMM yyyy}"
                            );

                        column.Item()
                            .PaddingTop(20)
                            .Text(
                                "This document is a prototype tax certificate generated " +
                                "for demonstration purposes."
                            )
                            .FontSize(10);
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(
                        $"Gift of the Givers Foundation • {DateTime.Now.Year}"
                    )
                    .FontSize(9);
            });
        });

        return document.GeneratePdf();
    }
}


}
