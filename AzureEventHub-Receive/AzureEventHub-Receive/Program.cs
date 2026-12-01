using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Consumer;
using System.Text;
using Microsoft.Extensions.Configuration;


IConfiguration configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

string connection_string = configuration["EventHubConnection:Key"] ?? throw new ArgumentNullException("EventHubConnection:Key", "Please set the Event Hub connection string in user secrets.");

string consumer_group = "$Default";


EventHubConsumerClient _client = new EventHubConsumerClient(consumer_group, connection_string);


try
{
  await foreach (PartitionEvent _event in _client.ReadEventsAsync())
  {
      Console.WriteLine($"Partition ID {_event.Partition.PartitionId}");
      Console.WriteLine($"Data Offset {_event.Data.Offset}");
      Console.WriteLine($"Sequence Number {_event.Data.SequenceNumber}");
      Console.WriteLine($"Partition Key {_event.Data.PartitionKey}");
      Console.WriteLine(Encoding.UTF8.GetString(_event.Data.EventBody));
  }
}
catch (UnauthorizedAccessException ex)
{
  Console.Error.WriteLine("Not authorized to read from the Event Hub. Check that the shared access policy has the 'Listen' claim.");
  Console.Error.WriteLine($"Details: {ex.Message}");
}
catch (EventHubsException ex) when (ex.Reason == EventHubsException.FailureReason.ResourceNotFound)
{

    Console.Error.WriteLine($"Event Hub or consumer group not found: {ex.Message}");
}
catch (EventHubsException ex)
{
    Console.Error.WriteLine($"Event Hubs error ({ex.Reason}, transient: {ex.IsTransient}): {ex.Message}");
}

Console.ReadKey();

