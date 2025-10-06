using System;
using System.Threading;
using Renci.SshNet;
namespace CTL4XTENDER
{
    using System;
    using System.Threading;
    using Renci.SshNet;
    using Renci.SshNet.Common;

    public class SimpleSshClient
    {
        private string host = "10.12.50.8";      // hard-coded
        private int port = 22;                      // hard-coded
        private string user = "admin";           // hard-coded
        private string pass = "password";           // hard-coded

        private SshClient client;
        private ShellStream stream;
        private bool running;

        public event Action<string> LineReceived;
        public event Action Connected;
        public event Action Disconnected;
        public event Action<Exception> Error;

        public void Start()
        {
            if (running) return;
            running = true;
            new Thread(ConnectionLoop) { IsBackground = true }.Start();
        }

        public void Stop()
        {
            running = false;
            Disconnect();
        }

        /// <summary>
        /// Sends a line (automatically appends newline)
        /// </summary>
        public void Send(string text)
        {
            if (stream != null && client != null && client.IsConnected) {
                stream.WriteLine(text);
                stream.Flush();
            }
            else {
                Error?.Invoke(new Exception("Cannot send — not connected."));
            }
        }

        private void ConnectionLoop()
        {
            while (running) {
                try {
                    Connect();
                    ReadLoop();
                }
                catch (Exception ex) {
                    Error?.Invoke(ex);
                }

                Disconnect();

                if (running) {
                    Thread.Sleep(5000); // wait before reconnect
                }
            }
        }

        private void Connect()
        {
            // Keyboard-interactive authentication
            var keyboardAuth = new KeyboardInteractiveAuthenticationMethod(user);
            keyboardAuth.AuthenticationPrompt += (sender, args) =>
            {
                foreach (var prompt in args.Prompts) {
                    prompt.Response = pass; // respond automatically
                }
            };

            var connectionInfo = new ConnectionInfo(host, port, user, keyboardAuth);

            client = new SshClient(connectionInfo);
            client.KeepAliveInterval = TimeSpan.FromSeconds(30);
            client.ConnectionInfo.Timeout = TimeSpan.FromSeconds(10);
            client.Connect();

            stream = client.CreateShellStream("raw", 0, 0, 0, 0, 1024);
            Connected?.Invoke();
        }

        private void ReadLoop()
        {
            while (client != null && client.IsConnected && running) {
                try {
                    string line = stream.ReadLine(TimeSpan.FromMilliseconds(500));
                    if (!string.IsNullOrEmpty(line))
                        LineReceived?.Invoke(line);
                }
                catch (Exception ex) {
                    Error?.Invoke(ex);
                    break;
                }
            }
        }

        private void Disconnect()
        {
            try { stream?.Dispose(); } catch { }
            try { client?.Disconnect(); } catch { }
            try { client?.Dispose(); } catch { }
            stream = null;
            client = null;
            Disconnected?.Invoke();
        }
    }



}
