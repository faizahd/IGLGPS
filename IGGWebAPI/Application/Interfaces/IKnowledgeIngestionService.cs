using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IKnowledgeIngestionService
    {
       public Task<long> UploadAsync(
           string fileName,
           Stream fileStream,
           string category,
           CancellationToken cancellationToken = default);

       
    }
}
