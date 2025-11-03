using System.Net;
using System.Net.Sockets;
using System.Text;
using HL7.Dotnetcore;

namespace HL7Simulator;

public class HL7Server
{
    private TcpListener? _listener;
    private CancellationTokenSource? _cancellationTokenSource;
    private readonly List<TcpClient> _connectedClients = new();
    private bool _isRunning;

    // Caractères de contrôle MLLP
    private const char START_OF_BLOCK = '\x0B';
    private const char END_OF_BLOCK = '\x1C';
    private const char CARRIAGE_RETURN = '\r';

    public event Action<string>? MessageReceived;
    public event Action<string>? LogMessage;
    public event Action<string>? ErrorOccurred;

    public bool IsRunning => _isRunning;

    public async Task StartAsync(string ipAddress, int port)
    {
        if (_isRunning)
        {
            throw new InvalidOperationException("Le serveur est déjà en cours d'exécution.");
        }

        try
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var ip = IPAddress.Parse(ipAddress);
            _listener = new TcpListener(ip, port);
            _listener.Start();
            _isRunning = true;

            LogMessage?.Invoke($"Serveur HL7 démarré sur {ipAddress}:{port}");

            _ = Task.Run(() => AcceptClientsAsync(_cancellationTokenSource.Token));
        }
        catch (Exception ex)
        {
            _isRunning = false;
            ErrorOccurred?.Invoke($"Erreur lors du démarrage du serveur: {ex.Message}");
            throw;
        }
    }

    public void Stop()
    {
        if (!_isRunning)
        {
            return;
        }

        _isRunning = false;
        _cancellationTokenSource?.Cancel();

        foreach (var client in _connectedClients.ToList())
        {
            client?.Close();
        }
        _connectedClients.Clear();

        _listener?.Stop();
        LogMessage?.Invoke("Serveur HL7 arrêté");
    }

    private async Task AcceptClientsAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _listener != null)
            {
                var client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _connectedClients.Add(client);

                var clientEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
                LogMessage?.Invoke($"Client connecté: {clientEndpoint}");

                _ = Task.Run(() => HandleClientAsync(client, cancellationToken), cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal lors de l'arrêt
        }
        catch (Exception ex)
        {
            if (_isRunning)
            {
                ErrorOccurred?.Invoke($"Erreur lors de l'acceptation de client: {ex.Message}");
            }
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
    {
        var clientEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

        try
        {
            using var stream = client.GetStream();
            var buffer = new byte[8192];

            while (!cancellationToken.IsCancellationRequested && client.Connected)
            {
                var bytesRead = await stream.ReadAsync(buffer, cancellationToken);

                if (bytesRead == 0)
                {
                    break;
                }

                var receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                // Extraire le message HL7 (entre START_OF_BLOCK et END_OF_BLOCK)
                var hl7Message = ExtractHL7Message(receivedData);

                if (!string.IsNullOrEmpty(hl7Message))
                {
                    MessageReceived?.Invoke($"[REÇU de {clientEndpoint}]\n{hl7Message}\n");

                    // Générer et envoyer un ACK
                    var ack = GenerateAck(hl7Message);
                    await SendMessageAsync(client, ack);
                }
            }
        }
        catch (Exception ex)
        {
            if (_isRunning)
            {
                ErrorOccurred?.Invoke($"Erreur avec le client {clientEndpoint}: {ex.Message}");
            }
        }
        finally
        {
            _connectedClients.Remove(client);
            client?.Close();
            LogMessage?.Invoke($"Client déconnecté: {clientEndpoint}");
        }
    }

    private string ExtractHL7Message(string data)
    {
        var startIndex = data.IndexOf(START_OF_BLOCK);
        var endIndex = data.IndexOf(END_OF_BLOCK);

        if (startIndex >= 0 && endIndex > startIndex)
        {
            return data.Substring(startIndex + 1, endIndex - startIndex - 1).Trim();
        }

        return data.Replace(START_OF_BLOCK.ToString(), "")
                   .Replace(END_OF_BLOCK.ToString(), "")
                   .Replace(CARRIAGE_RETURN.ToString(), "\n")
                   .Trim();
    }

    private string GenerateAck(string hl7Message)
    {
        try
        {
            var message = new HL7.Dotnetcore.Message(hl7Message);
            message.ParseMessage();

            var messageControlId = message.GetValue("MSH.10");
            var sendingApp = message.GetValue("MSH.3");
            var sendingFacility = message.GetValue("MSH.4");
            var receivingApp = message.GetValue("MSH.5");
            var receivingFacility = message.GetValue("MSH.6");

            var ack = $"MSH|^~\\&|{receivingApp}|{receivingFacility}|{sendingApp}|{sendingFacility}|{DateTime.Now:yyyyMMddHHmmss}||ACK|{messageControlId}|P|2.5\r" +
                      $"MSA|AA|{messageControlId}";

            return ack;
        }
        catch
        {
            // Si le parsing échoue, générer un ACK basique
            return $"MSH|^~\\&|HL7Simulator|||{DateTime.Now:yyyyMMddHHmmss}||ACK|{Guid.NewGuid()}|P|2.5\r" +
                   $"MSA|AA|UNKNOWN";
        }
    }

    public async Task SendMessageAsync(TcpClient client, string message)
    {
        try
        {
            var stream = client.GetStream();
            var wrappedMessage = $"{START_OF_BLOCK}{message}{END_OF_BLOCK}{CARRIAGE_RETURN}";
            var data = Encoding.UTF8.GetBytes(wrappedMessage);

            await stream.WriteAsync(data);
            await stream.FlushAsync();

            LogMessage?.Invoke($"[ENVOYÉ à {client.Client.RemoteEndPoint}]\n{message}\n");
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"Erreur lors de l'envoi du message: {ex.Message}");
        }
    }

    public async Task BroadcastMessageAsync(string message)
    {
        var clients = _connectedClients.ToList();

        if (clients.Count == 0)
        {
            ErrorOccurred?.Invoke("Aucun client connecté pour envoyer le message.");
            return;
        }

        foreach (var client in clients)
        {
            if (client.Connected)
            {
                await SendMessageAsync(client, message);
            }
        }
    }
}
