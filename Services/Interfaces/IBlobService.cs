using System.Threading.Tasks;

namespace Book_System.Repositories.Interfaces { }

public interface IBlobService
{
    Task<string> UploadAsync(IFormFile file);
}