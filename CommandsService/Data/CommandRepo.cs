using CommandsService.Models;

namespace CommandsService.Data
{
    public class CommandRepo : ICommandRepo
    {
        private AppDbContext _appDbContext;

        public CommandRepo(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public void CreateCommand(int platformId, Command command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }
            command.PLatformId = platformId;
            _appDbContext.Commmands.Add(command);
        }

        public void CreatePlatform(Platform plat)
        {
            if (plat == null)
            {
                throw new ArgumentNullException(nameof(plat));
            }
            _appDbContext.Platforms.Add(plat);
        }

        public IEnumerable<Platform> GetAllPlatforms()
        {
            return _appDbContext.Platforms.ToList();
        }

        public Command GetCommand(int platformId, int commandId)
        {
            return _appDbContext.Commmands.Where(c => c.PLatformId == platformId && c.Id == commandId).FirstOrDefault();
        }

        public IEnumerable<Command> GetCommandsForPlatform(int platformId)
        {
            return _appDbContext.Commmands
                                .Where(x => x.PLatformId == platformId)
                                .OrderBy(c => c.PLatform.Name);
        }

        public bool PlatformExists(int platformId)
        {
            return _appDbContext.Platforms.Any(p => p.Id == platformId);
        }

        public bool ExternalPLatformExists(int externalPlatformId)
        {
            return _appDbContext.Platforms.Any(p => p.ExternalID == externalPlatformId);
        }
        public bool SaveChanges()
        {
            return _appDbContext.SaveChanges() >= 0;
        }
    }
}