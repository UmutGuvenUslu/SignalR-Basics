# SignalR Basics

A small real-time chat example that shows the basics of ASP.NET Core SignalR. A message sent by one client reaches every connected client instantly.

## What it shows

- Defining a hub and broadcasting to every client with `Clients.All`
- Calling a hub method from the JavaScript client (`connection.invoke`)
- Listening for messages from the server (`connection.on`)
- Reconnecting automatically and showing the connection status to the user

## Running it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/UmutGuvenUslu/SignalR-Basics.git
cd "SignalR-Basics/Server Side/SignalRBasics-Server/SignalRBasics-Server"
dotnet run --launch-profile https
```

The server runs at `https://localhost:7101`. Then open `Client Side/index.html` in two separate tabs and send a message.

If the browser does not trust the certificate, run `dotnet dev-certs https --trust`. If you change the port, update the hub address in `index.html` too.

## Project structure

```text
Client Side/
├── index.html           Chat interface and SignalR client code
├── hide.js              Shows and hides the form
├── js/                  SignalR client and jQuery
└── bootstrap/
Server Side/SignalRBasics-Server/SignalRBasics-Server/
├── Hubs/ChatHub.cs      Broadcasts the message to all clients
└── Program.cs           CORS and hub configuration
```

## License

The source code is available under the [MIT License](LICENSE). The bundled Bootstrap, jQuery and SignalR client files keep their own licenses.
