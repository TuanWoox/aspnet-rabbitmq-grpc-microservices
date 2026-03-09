using PlatformService.Models;

namespace PlatformService.Data
{
    public interface IPLatFormRepo
    {
        IEnumerable<Platform> GetAllPlatForms();
        Platform GetPlatformById(int id);
        void CreatePlatform(Platform plat);
        bool SaveChanges();
    }
}