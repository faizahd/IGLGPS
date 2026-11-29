using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{

    public interface IPdfOcrService
    {
        IReadOnlyDictionary<int, string> ExtractPages(
            byte[] pdfBytes,
            IReadOnlyCollection<int> pageIndexes);
    }

}
