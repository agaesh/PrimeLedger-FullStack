using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public static class DocumentConversionRules
    {
        public static bool IsAllowed(DocumentType targetDocumentType, DocumentType? sourceDocumentType)
        {
            if (!Enum.IsDefined(targetDocumentType)) return false;
            if (!sourceDocumentType.HasValue) return true;
            if (!Enum.IsDefined(sourceDocumentType.Value)) return false;

            return targetDocumentType switch
            {
                DocumentType.INV => sourceDocumentType is DocumentType.PO or DocumentType.SO,
                DocumentType.PO or DocumentType.SO => false,
                _ => false
            };
        }
    }
}
