
using System.Text;
using CommandsService.EventProcessing;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CommandsService.AsyncDataServices
{
    public class MessageBusSubcribers : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly IEventProcessor _eventProcessor;
        private IConnection? _connection;
        private IChannel? _channel;
        private string? _queueName;
        public MessageBusSubcribers(IConfiguration configuration, IEventProcessor eventProcessor)
        {
            _configuration = configuration;
            _eventProcessor = eventProcessor;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();
            await InitializeRabbitMQAsync();
            await InitializeRabbitMQAsyncConsumer();
            await Task.CompletedTask;
        }
        private async Task InitializeRabbitMQAsync()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _configuration["RabbitMQHost"],
                Port = int.Parse(_configuration["RabbitMQPort"] ?? "5672")
            };

            try
            {
                _connection = await factory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();
                await _channel.ExchangeDeclareAsync(exchange: "trigger", type: ExchangeType.Fanout);

                // declare a server-named queue
                QueueDeclareOk queueDeclareResult = await _channel.QueueDeclareAsync();
                _queueName = queueDeclareResult.QueueName;
                //Binding queue to exchange
                await _channel.QueueBindAsync(queue: _queueName, exchange: "trigger", routingKey: string.Empty);
                Console.WriteLine("--> Listening to message bus....");


                _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdown;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not connect to the Message bus: {ex.Message}");
            }
        }
        private async Task InitializeRabbitMQAsyncConsumer()
        {
            if (_channel != null)
            {
                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.ReceivedAsync += async (sender, ea) =>
                {
                    Console.WriteLine("--> Event Received!");
                    var body = ea.Body.ToArray();
                    var notificationMessage = Encoding.UTF8.GetString(body);
                    _eventProcessor.ProcessEvent(notificationMessage);
                };
                await _channel.BasicConsumeAsync(_queueName, autoAck: true, consumer: consumer);
            }
        }
        private Task RabbitMQ_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            Console.WriteLine("--> RabbitMQ Connection Shutdown");
            return Task.CompletedTask;
        }
        public override void Dispose()
        {
            if (_channel != null)
            {
                _channel.Dispose();
            }

            if (_connection != null)
            {
                _connection.Dispose();
            }

            base.Dispose();
        }
    }
}