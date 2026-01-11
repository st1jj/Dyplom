using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SDOPL.Core.Domain.Entities
{
    public class InvoicePdfDocument:IDocument
    {
        private readonly Invoice _invoice;

        public InvoicePdfDocument(Invoice invoice)
        {
            _invoice = invoice;
        }

        public DocumentMetadata GetMetadata()
        {
            return new DocumentMetadata
            {
                Title = $"Faktura {_invoice.Id}"
            };
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header().Row(row =>
                {
                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("FAKTURA").FontSize(22).Bold();
                        col.Item().Text($"Nr: {_invoice.Id}");
                        col.Item().Text($"Data: {_invoice.Date:yyyy-MM-dd}");
                    });

                    row.ConstantColumn(120).Height(50).Background(Colors.Grey.Lighten3);
                });

                page.Content().Column(col =>
                {
                    col.Item().Text("Dane pacjenta").FontSize(16).SemiBold();
                    col.Item().Text($"{_invoice.PatientName}");
                    col.Item().Text($"{_invoice.PatientAddress}");
                    col.Item().PaddingVertical(10);

                    col.Item().Text("Opis").FontSize(16).SemiBold();
                    col.Item().Text(_invoice.Description ?? "Brak opisu");

                    col.Item().PaddingVertical(15);

                    col.Item().Text("Kwota").FontSize(16).SemiBold();
                    col.Item().Text($"{_invoice.Amount} zł").FontSize(14).Bold();
                });

                page.Footer().AlignCenter().Text(txt =>
                {
                    txt.Span("System Do Obsługi Przychodni Lekarskiej – SDOPL");
                });
            });
        }
    }
}
