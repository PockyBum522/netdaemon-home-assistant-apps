using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AllenStreetNetDaemonApps.EntityWrappers.Lights.Interfaces;
using HomeAssistantGenerated;
using NetDaemon.Extensions.Scheduler;
using Newtonsoft.Json;
using Serilog;

namespace AllenStreetNetDaemonApps.EventTestingCatchAllLogger;

[NetDaemonApp]
public class EventTestingCatchAllLogger
{
    private readonly ILogger _logger;
    private readonly Entities _entities;
    
    public EventTestingCatchAllLogger(IHaContext ha, INetDaemonScheduler scheduler)
    {
        _entities = new Entities(ha);

        var namespaceLastPart = GetType().Namespace?.Split('.').Last();

        _logger = new LoggerConfiguration()
            .Enrich.WithProperty("netDaemonLogging", $"Serilog{GetType().Name}Context")
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File($"logs/{namespaceLastPart}/{GetType().Name}_.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        _logger.Information("Initialized {NamespaceLastPart} v0.01", namespaceLastPart);
        
        ha.Events.Where(e => e.EventType == "zha_event").Subscribe(async e => await HandleZigbeeEvent(e));
        
        // Zigbee events = zha_event
        ha.Events.Where(e => e.EventType == "zha_event").Subscribe(async e => await HandleZigbeeEvent(e));
        
        
        // Scheduler example, if needed:
        // scheduler.RunEvery(TimeSpan.FromSeconds(29), UpdateCatLastPilledAtTextbox);
    }
    
    private async Task HandleZigbeeEvent(Event e)
    {
        if (e.DataElement is null) return;
     
        var stringedEventValue = e.DataElement.ToString();
        
        if (stringedEventValue is null) return;
        
        _logger.Warning("");
        _logger.Warning("FROM EVENT TESTING CATCH-ALL LOGGER:{NewLine}", Environment.NewLine); 
        _logger.Warning("e.DataElement.Value.ToString(): {ValueRaw}", e.DataElement.Value.ToString());
        _logger.Warning("");
    }
}