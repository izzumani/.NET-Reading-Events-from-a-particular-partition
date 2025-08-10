
using System.Text;
using Azure.Messaging.EventHubs.Consumer;

await ReadEvents();

async Task ReadEvents()
{
    string connectionString="Endpoint=sb://<your-event-hub-namespace>.servicebus.windows.net/;SharedAccessKeyName=<your-shared-access-key-name>;SharedAccessKey=<your-shared-access-key>;EntityPath=<your-event-hub-name>";
    string consumerGroup="$Default";

    EventHubConsumerClient eventHubConsumerClient=new EventHubConsumerClient(consumerGroup,connectionString);

     var cancellationSource=new CancellationTokenSource();
    cancellationSource.CancelAfter(TimeSpan.FromSeconds(300));

    string partitionID = (await eventHubConsumerClient.GetPartitionIdsAsync()).First();

    await foreach(PartitionEvent partitionEvent in 
    eventHubConsumerClient.ReadEventsFromPartitionAsync(partitionID,EventPosition.Earliest))
    {
        Console.WriteLine($"Partition ID {partitionEvent.Partition.PartitionId}");
        Console.WriteLine($"Data Offset {partitionEvent.Data.Offset}");
        Console.WriteLine($"Sequence Number {partitionEvent.Data.SequenceNumber}");
        Console.WriteLine($"Partition Key {partitionEvent.Data.PartitionKey}");
        Console.WriteLine(Encoding.UTF8.GetString(partitionEvent.Data.EventBody));
    }
}