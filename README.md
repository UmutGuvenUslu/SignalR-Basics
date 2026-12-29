# SignalR-Basics

ASP.NET Core SignalR'ın temellerini gösteren küçük bir gerçek zamanlı sohbet örneği. Bir istemcinin gönderdiği mesaj, bağlı tüm istemcilere anında iletilir.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![SignalR](https://img.shields.io/badge/ASP.NET%20Core-SignalR-512BD4)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?logo=javascript&logoColor=black)

## Neyi gösteriyor?

- Hub tanımlama ve `Clients.All` ile tüm istemcilere yayın yapma
- JavaScript istemcisinden hub metodu çağırma (`connection.invoke`)
- Sunucudan gelen mesajı dinleme (`connection.on`)
- Otomatik yeniden bağlanma ve bağlantı durumunu kullanıcıya gösterme

## Çalıştırma

[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) gerekir.

```bash
git clone https://github.com/UmutGuvenUslu/SignalR-Basics.git
cd "SignalR-Basics/Server Side/SignalRBasics-Server/SignalRBasics-Server"
dotnet run --launch-profile https
```

Sunucu `https://localhost:7101` adresinde açılır. Ardından `Client Side/index.html` dosyasını iki ayrı sekmede açıp mesaj gönderin.

Tarayıcı sertifikaya güvenmezse `dotnet dev-certs https --trust` komutunu çalıştırın. Portu değiştirirseniz `index.html` içindeki hub adresini de güncelleyin.

## Proje yapısı

```text
Client Side/
├── index.html           Sohbet arayüzü ve SignalR istemci kodu
├── hide.js              Formu gösterip gizleme
├── js/                  SignalR istemcisi ve jQuery
└── bootstrap/
Server Side/SignalRBasics-Server/SignalRBasics-Server/
├── Hubs/ChatHub.cs      Mesajı tüm istemcilere yayınlar
└── Program.cs           CORS ve hub yapılandırması
```
