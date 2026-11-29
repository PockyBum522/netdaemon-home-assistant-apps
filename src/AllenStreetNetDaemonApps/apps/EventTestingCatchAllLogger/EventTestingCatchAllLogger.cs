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
        
        // Zigbee motion sensor event - Filtering for motion is in the method
        // ha.Events.Where(e => e.EventType == "state_changed").Subscribe(async e => await HandleZigbeeMotionSensorEvent(e));
        
        
        // Scheduler example, if needed:
        // scheduler.RunEvery(TimeSpan.FromSeconds(29), UpdateCatLastPilledAtTextbox);
    }
    
    private async Task HandleZigbeeMotionSensorEvent(Event e)
    {
        if (e.DataElement is null) return;
     
        var stringedEventValue = e.DataElement.ToString();
        
        if (stringedEventValue is null) return;

        var jsonEventString = e.DataElement.Value.ToString();
        
        if (jsonEventString.Contains("device_class") &&
            jsonEventString.Contains("motion"))
        {
            _logger.Error("");
            _logger.Error("MOTION EVENT SEEN - FROM EVENT TESTING CATCH-ALL LOGGER:{NewLine}", Environment.NewLine); 
            _logger.Error("e.DataElement.Value.ToString(): {ValueRaw}", e.DataElement.Value.ToString());
            _logger.Error("");    
        }
        
        // Filtering for actual device: (Find way to do this that's not hard-coding the id, so if it changes, we're notified)
        // if (jsonEventString.Contains("binary_sensor.den_nightlight_motion_in_office_by_office_door_motion")
    }
}