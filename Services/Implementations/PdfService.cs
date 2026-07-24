using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SellerProductAPI.Models.Entities;
using SellerProductAPI.Services.Interfaces;

namespace SellerProductAPI.Services.Implementations;

public class PdfService : IPdfService
{
    public byte[] GenerateProductPdf(Product product, string webRootPath)
    {
        var totalPrice = product.Brands.Sum(b => b.Price);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().Text(product.Name).FontSize(20).Bold();
                    col.Item().PaddingTop(5).Text($"Generated on {DateTime.UtcNow:dd MMM yyyy, HH:mm} UTC")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text("Description").Bold().FontSize(13);
                    col.Item().Text(product.Description);

                    col.Item().PaddingTop(10).Text("Brand Details").Bold().FontSize(13);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);  // image
                            columns.RelativeColumn(2);   // brand name
                            columns.RelativeColumn(3);   // detail
                            columns.ConstantColumn(80);  // price
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCellStyle).Text("Image");
                            header.Cell().Element(HeaderCellStyle).Text("Brand Name");
                            header.Cell().Element(HeaderCellStyle).Text("Detail");
                            header.Cell().Element(HeaderCellStyle).Text("Price");

                            static IContainer HeaderCellStyle(IContainer c) =>
                                c.DefaultTextStyle(x => x.Bold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Darken1);
                        });

                        foreach (var brand in product.Brands)
                        {
                            table.Cell().Element(BodyCellStyle).Height(60).AlignMiddle().AlignCenter().Element(imgContainer =>
                            {
                                var absoluteImagePath = Path.Combine(webRootPath, brand.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                                if (File.Exists(absoluteImagePath))
                                {
                                    imgContainer.Image(absoluteImagePath).FitArea();
                                }
                                else
                                {
                                    imgContainer.Text("N/A").FontColor(Colors.Grey.Medium);
                                }
                            });
                            table.Cell().Element(BodyCellStyle).AlignMiddle().Text(brand.BrandName);
                            table.Cell().Element(BodyCellStyle).AlignMiddle().Text(brand.Detail);
                            table.Cell().Element(BodyCellStyle).AlignMiddle().Text($"{brand.Price:0.00}");

                            static IContainer BodyCellStyle(IContainer c) =>
                                c.PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                        }
                    });

                    col.Item().PaddingTop(15).AlignRight().Text($"Total Price: {totalPrice:0.00}")
                        .Bold().FontSize(14);
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }
}
