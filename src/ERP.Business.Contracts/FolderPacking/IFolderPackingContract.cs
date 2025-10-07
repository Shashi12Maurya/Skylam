
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IFolderPackingContract
    {
        Task<string> GetNextCartonNoAsync();
        Task<string> PostFolderPackingAsync(FolderCartonMaster master);
        Task<int> CheckDuplicateQR(string QRCode);
        Task<string> GetCartonNoList();
        Task<JsonForFolderPackingList> LoadData(FolderPackingSearch _osearch);
        Task<string> GetUserList();
        Task<string> GetProductList(long subcategoryid);
    }
}