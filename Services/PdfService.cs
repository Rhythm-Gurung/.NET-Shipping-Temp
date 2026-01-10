using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ShippingMail.Models;
using System.Diagnostics;

using QColors = QuestPDF.Helpers.Colors;

namespace ShippingMail.Services;

public class PdfService
{
    static PdfService()
    {
        // QuestPDF Community license (free for companies with less than $1M revenue)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateShippingLabelPdf(ShippingEntry entry)
    {
        // Get the logo image path
        var logoPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", "logo.png");

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                // A4 Portrait - will contain two A5 labels (top and bottom)
                page.Size(PageSizes.A4);
                page.Margin(15);
                page.DefaultTextStyle(x => x.FontSize(9).FontColor(QColors.Black));

                page.Content().Column(mainCol =>
                {
                    // First Label (Top Half - Company Copy)
                    mainCol.Item().Element(c => GenerateLabelContent(c, entry, logoPath, "COMPANY COPY"));

                    // Dashed line separator for cutting
                    mainCol.Item().PaddingVertical(8).Row(row =>
                    {
                        row.RelativeItem().BorderBottom(1).BorderColor(QColors.Grey.Medium);
                    });
                    mainCol.Item().AlignCenter().Text("----✂ CUT HERE ✂----").FontSize(8).FontColor(QColors.Grey.Medium);
                    mainCol.Item().PaddingVertical(8).Row(row =>
                    {
                        row.RelativeItem().BorderBottom(1).BorderColor(QColors.Grey.Medium);
                    });

                    // Second Label (Bottom Half - Client Copy)
                    mainCol.Item().Element(c => GenerateLabelContent(c, entry, logoPath, "CLIENT COPY"));
                });
            });
        });

        return document.GeneratePdf();
    }

    private void GenerateLabelContent(QuestPDF.Infrastructure.IContainer container, ShippingEntry entry, string logoPath, string copyType)
    {
        container.Border(2).BorderColor(QColors.Black).Column(column =>
        {
            // Header with logo, title, shipping method, and tracking
            column.Item().Background(QColors.Black).Padding(8).Row(row =>
            {
                // Logo with white background
                if (File.Exists(logoPath))
                {
                    row.ConstantItem(50).AlignMiddle().Background(QColors.White).Padding(2).Image(logoPath).FitArea();
                    row.ConstantItem(8);
                }

                row.RelativeItem().AlignMiddle().Column(titleCol =>
                {
                    titleCol.Item().Text("First Flight Couriers Ltd.").FontSize(12).Bold().FontColor(QColors.White);
                    titleCol.Item().Text("Open House Complex,").FontSize(7).FontColor(QColors.Grey.Lighten2);
                    titleCol.Item().Text("Chipledhunga, Pokhara-9").FontSize(7).FontColor(QColors.Grey.Lighten2);
                    titleCol.Item().Text("Tel-580022").FontSize(7).FontColor(QColors.Grey.Lighten2);
                });

                // Shipping Method badge
                row.ConstantItem(60).AlignMiddle().Background(QColors.White).Padding(3)
                    .AlignCenter().Text(entry.ShippingMethod).FontSize(8).Bold().FontColor(QColors.Black);

                row.ConstantItem(10);

                row.ConstantItem(120).AlignRight().AlignMiddle().Column(c =>
                {
                    c.Item().AlignRight().Text(entry.TrackingNumber).FontSize(9).FontColor(QColors.White).FontFamily(Fonts.Courier);
                    c.Item().AlignRight().Text(copyType).FontSize(7).FontColor(QColors.Grey.Lighten2);
                });
            });

            // Main Content - FROM and TO side by side
            column.Item().Padding(8).Row(row =>
            {
                // FROM Section
                row.RelativeItem().Border(1).BorderColor(QColors.Black).Padding(8).Column(fromCol =>
                {
                    fromCol.Item().Background(QColors.Black).PaddingVertical(2).PaddingHorizontal(6).Text("FROM")
                        .FontSize(8).Bold().FontColor(QColors.White);
                    fromCol.Item().PaddingTop(6);
                    fromCol.Item().Text(entry.SenderName).Bold().FontSize(13);
                    if (!string.IsNullOrEmpty(entry.SenderCompany))
                        fromCol.Item().Text(entry.SenderCompany).FontSize(9);
                    fromCol.Item().Text(entry.SenderAddress).FontSize(11);
                    fromCol.Item().Text($"{entry.SenderCity}, {entry.SenderState} {entry.SenderZipCode}").SemiBold().FontSize(9);
                    fromCol.Item().Text($"Tel: {entry.SenderPhone}").FontSize(9);
                });

                row.ConstantItem(10);

                // TO Section
                row.RelativeItem().Border(1).BorderColor(QColors.Black).Background(QColors.Grey.Lighten4).Padding(8).Column(toCol =>
                {
                    toCol.Item().Background(QColors.Black).PaddingVertical(2).PaddingHorizontal(6).Text("TO")
                        .FontSize(8).Bold().FontColor(QColors.White);
                    toCol.Item().PaddingTop(6);
                    toCol.Item().Text(entry.ReceiverName).Bold().FontSize(13);
                    if (!string.IsNullOrEmpty(entry.ReceiverCompany))
                        toCol.Item().Text(entry.ReceiverCompany).FontSize(9);
                    toCol.Item().Text(entry.ReceiverAddress).FontSize(11);
                    toCol.Item().Text($"{entry.ReceiverCity}, {entry.ReceiverState} {entry.ReceiverZipCode}").SemiBold().FontSize(9);
                    toCol.Item().Text($"Tel: {entry.ReceiverPhone}").FontSize(9);
                });
            });

            // Details and Charges Row
            column.Item().PaddingHorizontal(8).PaddingBottom(4).Row(row =>
            {
                // Package Details Column (Left Side)
                row.RelativeItem().AlignTop().Height(140).Border(1).BorderColor(QColors.Grey.Medium).Padding(6).Column(detailsCol =>
                {
                    detailsCol.Item().Text("PACKAGE DETAILS").FontSize(8).Bold();
                    detailsCol.Item().PaddingTop(4);

                    detailsCol.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Date:").FontSize(8).FontColor(QColors.Grey.Darken1);
                        r.RelativeItem().AlignRight().Text(entry.CreatedDate.ToString("MMM dd, yyyy")).FontSize(8).SemiBold();
                    });

                    if (entry.Weight > 0)
                    {
                        detailsCol.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Weight:").FontSize(8).FontColor(QColors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text($"{entry.Weight} {entry.WeightUnit}").FontSize(8).SemiBold();
                        });
                    }

                    if (!string.IsNullOrEmpty(entry.PackageDescription))
                    {
                        detailsCol.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Contents:").FontSize(8).FontColor(QColors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(entry.PackageDescription).FontSize(8).SemiBold();
                        });
                    }

                    if (entry.ShippingDate.HasValue)
                    {
                        detailsCol.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Ship Date:").FontSize(8).FontColor(QColors.Grey.Darken1);
                            r.RelativeItem().AlignRight().Text(entry.ShippingDate.Value.ToString("MMM dd, yyyy")).FontSize(8).SemiBold();
                        });
                    }
                });

                row.ConstantItem(8);

                // Right Side Column (Cash/Credit + Receiver Acknowledgment)
                row.ConstantItem(248).Column(rightCol =>
                {
                    // Cash and Credit Row
                    rightCol.Item().Row(chargesRow =>
                    {
                        // Cash Charges
                        chargesRow.ConstantItem(120).AlignTop().Height(60).Border(1).BorderColor(QColors.Grey.Medium).Padding(6).Column(cashCol =>
                        {
                            cashCol.Item().AlignCenter().Text("CASH").FontSize(8).Bold();
                            cashCol.Item().PaddingTop(4);
                            cashCol.Item().Row(r =>
                            {
                                r.RelativeItem().Text("Courier:").FontSize(8);
                                r.RelativeItem().AlignRight().Text(entry.CashCourierCharge > 0 ? $"Rs {entry.CashCourierCharge:N2}" : "").FontSize(8);
                            });
                            cashCol.Item().PaddingTop(3).Row(r =>
                            {
                                r.RelativeItem().Text("Other:").FontSize(8);
                                r.RelativeItem().AlignRight().Text(entry.CashOtherCharges > 0 ? $"Rs {entry.CashOtherCharges:N2}" : "").FontSize(8);
                            });
                            cashCol.Item().BorderTop(1).BorderColor(QColors.Grey.Medium).PaddingTop(2).Row(r =>
                            {
                                r.RelativeItem().Text("Total:").FontSize(8).Bold();
                                r.RelativeItem().AlignRight().Text(entry.CashTotal > 0 ? $"Rs {entry.CashTotal:N2}" : "").FontSize(8).Bold();
                            });
                        });

                        chargesRow.ConstantItem(8);

                        // Credit Charges
                        chargesRow.ConstantItem(120).AlignTop().Height(60).Border(1).BorderColor(QColors.Grey.Medium).Padding(6).Column(creditCol =>
                        {
                            creditCol.Item().AlignCenter().Text("CREDIT").FontSize(8).Bold();
                            creditCol.Item().PaddingTop(4);
                            creditCol.Item().Row(r =>
                            {
                                r.RelativeItem().Text("Courier:").FontSize(8);
                                r.RelativeItem().AlignRight().Text(entry.CreditCourierCharge > 0 ? $"Rs {entry.CreditCourierCharge:N2}" : "").FontSize(8);
                            });
                            creditCol.Item().PaddingTop(3).Row(r =>
                            {
                                r.RelativeItem().Text("Other:").FontSize(8);
                                r.RelativeItem().AlignRight().Text(entry.CreditOtherCharges > 0 ? $"Rs {entry.CreditOtherCharges:N2}" : "").FontSize(8);
                            });
                            creditCol.Item().BorderTop(1).BorderColor(QColors.Grey.Medium).PaddingTop(2).Row(r =>
                            {
                                r.RelativeItem().Text("Total:").FontSize(8).Bold();
                                r.RelativeItem().AlignRight().Text(entry.CreditTotal > 0 ? $"Rs {entry.CreditTotal:N2}" : "").FontSize(8).Bold();
                            });
                        });
                    });

                    // Receiver Acknowledgment Row
                    rightCol.Item().PaddingTop(8).Row(ackRow =>
                    {
                        // Receiver Name
                        ackRow.RelativeItem().Border(1).BorderColor(QColors.Grey.Medium).Padding(6).Column(nameCol =>
                        {
                            nameCol.Item().Text("RECEIVER NAME:").FontSize(8).Bold();
                            nameCol.Item().PaddingTop(15); // Space for handwritten name
                            nameCol.Item().Text("SIGNATURE:").FontSize(8).Bold();
                            nameCol.Item().PaddingTop(15); // Space for signature
                        });
                    });
                });
            });

            // Tags Section
            if (entry.Tags.Count > 0 || entry.CustomTags.Count > 0)
            {
                column.Item().PaddingHorizontal(8).PaddingBottom(3).Column(tagsCol =>
                {
                    tagsCol.Item().Row(tagsRow =>
                    {
                        foreach (var tag in entry.Tags)
                        {
                            tagsRow.AutoItem().PaddingRight(4).Border(1).BorderColor(QColors.Black)
                                .Background(QColors.Grey.Lighten3).PaddingVertical(2).PaddingHorizontal(6)
                                .Text(tag).FontSize(7).Bold();
                        }

                        foreach (var customTag in entry.CustomTags)
                        {
                            tagsRow.AutoItem().PaddingRight(4).Border(1).BorderColor(QColors.Black)
                                .Background(QColors.Grey.Lighten3).PaddingVertical(2).PaddingHorizontal(6)
                                .Text(customTag).FontSize(7).Bold();
                        }
                    });
                });
            }

            // Notes Section
            if (!string.IsNullOrEmpty(entry.Notes))
            {
                column.Item().PaddingHorizontal(8).PaddingBottom(3).Row(r =>
                {
                    r.AutoItem().Text("Notes: ").FontSize(8).Bold();
                    r.RelativeItem().Text(entry.Notes).FontSize(8).Italic();
                });
            }



            // Footer
            column.Item().Background(QColors.Grey.Lighten3).BorderTop(1).BorderColor(QColors.Grey.Medium)
                .Padding(3).Row(row =>
                {
                    row.RelativeItem().Text($"{DateTime.Now:MMM dd, yyyy HH:mm}")
                        .FontSize(7).FontColor(QColors.Grey.Darken1);
                    row.RelativeItem().AlignRight().Text("Powered by CodeX")
                        .FontSize(7).FontColor(QColors.Grey.Darken1);
                });
        });
    }

    public void SaveShippingLabelPdf(ShippingEntry entry, string filePath)
    {
        var pdfBytes = GenerateShippingLabelPdf(entry);
        File.WriteAllBytes(filePath, pdfBytes);
    }

    /// 
    /// <summary>
    /// Prints the shipping label PDF directly to the default printer or specified printer
    /// </summary>
    public async Task<(bool Success, string Message)> PrintShippingLabelAsync(ShippingEntry entry, string? printerName = null)
    {
        string? tempFilePath = null;
        try
        {
            // Generate PDF to a temp file
            var pdfBytes = GenerateShippingLabelPdf(entry);
            tempFilePath = Path.Combine(Path.GetTempPath(), $"ShippingLabel_{entry.TrackingNumber}_{Guid.NewGuid():N}.pdf");
            await File.WriteAllBytesAsync(tempFilePath, pdfBytes);

            // Use Windows shell to print
            var psi = new ProcessStartInfo
            {
                FileName = tempFilePath,
                UseShellExecute = true
            };

            if (!string.IsNullOrEmpty(printerName))
            {
                // Print to specific printer
                psi.Verb = "printto";
                psi.Arguments = $"\"{printerName}\"";
            }
            else
            {
                // Use default print dialog
                psi.Verb = "print";
            }

            psi.CreateNoWindow = true;
            psi.WindowStyle = ProcessWindowStyle.Hidden;

            var process = Process.Start(psi);
            if (process != null)
            {
                // Wait a bit for the print spooler to pick up the job
                await Task.Delay(3000);

                // Try to close the PDF viewer if it opened
                if (!process.HasExited)
                {
                    try { process.CloseMainWindow(); } catch { }
                }
            }

            return (true, "Print job sent successfully!");
        }
        catch (Exception ex)
        {
            return (false, $"Print failed: {ex.Message}");
        }
        finally
        {
            // Clean up temp file after a delay (give time for print spooler)
            if (tempFilePath != null && File.Exists(tempFilePath))
            {
                _ = Task.Run(async () =>
                {
                    await Task.Delay(10000); // Wait 10 seconds before cleanup
                    try { File.Delete(tempFilePath); } catch { }
                });
            }
        }
    }

    /// <summary>
    /// Gets the list of available printers on the system
    /// </summary>
    public static List<string> GetAvailablePrinters()
    {
        var printers = new List<string>();
        try
        {
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                printers.Add(printer);
            }
        }
        catch
        {
            // If we can't get printers, return empty list
        }
        return printers;
    }
}
