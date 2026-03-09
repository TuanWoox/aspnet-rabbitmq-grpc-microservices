using System.Text.Json;
using AutoMapper;
using CommandsService.Data;
using CommandsService.Dtos;
using CommandsService.Models;

namespace CommandsService.EventProcessing
{
    public class EventProcessor : IEventProcessor
    {
        //So event processor gonna be singleton => we cannot inject scoped or transient into it, but 
        // we can do other way round is use scopefactory
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMapper _mapper;

        public EventProcessor(IServiceScopeFactory scopeFactory, IMapper mapper)
        {
            _scopeFactory = scopeFactory;
            _mapper = mapper;
        }
        public void ProcessEvent(string message)
        {
            var eventType = DetermineEvent(message);
            switch (eventType)
            {
                case EventType.PlatformPublished:
                    //TO DO
                    AddPlatform(message);
                    break;
                default:
                    break;
            }

        }
        private EventType DetermineEvent(string notificationMessage)
        {
            Console.WriteLine("--> Determining Event");
            var eventType = JsonSerializer.Deserialize<GenerticEventDto>(notificationMessage);
            switch (eventType?.Event)
            {
                case "Platform_Published":
                    Console.WriteLine("--> PLatform Published Event Detected");
                    return EventType.PlatformPublished;
                default:
                    Console.WriteLine("--> Couldn't determine the event type");
                    return EventType.Undertemined;
            }
        }

        private void AddPlatform(string message)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var repo = scope.ServiceProvider.GetRequiredService<ICommandRepo>();
                var platformPublishedDto = JsonSerializer.Deserialize<PlatformPublishedDto>(message);
                try
                {
                    var plat = _mapper.Map<Platform>(platformPublishedDto);
                    if (!repo.ExternalPLatformExists(plat.ExternalID))
                    {
                        repo.CreatePlatform(plat);
                        repo.SaveChanges();
                    }
                    else
                    {
                        Console.WriteLine("--> PLatform already exist");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Could not add Platform To Db {ex.Message}");
                }
            }
        }
    }
    enum EventType
    {
        PlatformPublished,
        Undertemined
    }
}