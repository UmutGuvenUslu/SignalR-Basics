<p align="center">
  <h1>SignalR-Basics</h1>
  <p><strong>Gerçek zamanlı web uygulamaları oluşturmayı basitleştiren SignalR temel prensiplerini keşfedin.</strong></p>
  <p align="center">
    <img src="https://img.shields.io/badge/build-passing-brightgreen?style=for-the-badge" alt="Build Status">
    <img src="https://img.shields.io/github/license/username/SignalR-Basics?style=for-the-badge" alt="License">
    <img src="https://img.shields.io/badge/PRs-Welcome-brightgreen?style=for-the-badge" alt="PRs Welcome">
    <img src="https://img.shields.io/github/stars/username/SignalR-Basics?style=for-the-badge" alt="GitHub Stars">
  </p>
</p>

---

## 🚀 Projeye Genel Bakış: Neden SignalR-Basics?

> Geleneksel HTTP istekleri, gerçek zamanlı veri akışı gerektiren modern web uygulamaları için yetersiz kalır. Sürekli sorgulama (polling) kaynak israfına yol açarken, WebSocket'leri manuel olarak yönetmek karmaşık ve hataya açık olabilir. Kullanıcılar anında güncellemeler beklerken, geliştiriciler bu beklentiyi karşılamak için güvenilir ve kolay bir çözüme ihtiyaç duyar.

`SignalR-Basics`, bu zorlukları aşarak, ASP.NET Core SignalR'ın gücünü ve sadeliğini temel bir uygulama üzerinden sunar. Bu proje, gerçek zamanlı iletişim yeteneklerini kolayca entegre etmeniz için sağlam bir başlangıç noktası sağlar. SignalR'ın sunucu ve istemci arasındaki bağlantıyı nasıl yönettiğini, anlık mesajlaşma ve grup iletişimini nasıl mümkün kıldığını pratik örneklerle gösterir. Amacımız, karmaşıklığı soyutlayarak, geliştiricilerin gerçek zamanlı özelliklere odaklanmasına olanak tanımaktır.

## ✨ Temel Özellikler

*   💬 **Anında Mesajlaşma**: Kullanıcılar arasında sorunsuz, anlık veri alışverişi imkanı sunar.
*   👥 **Grup İletişimi**: Belirli kullanıcı gruplarına (örneğin, sohbet odaları) mesaj gönderme yeteneği.
*   🔗 **Bağlantı Yönetimi**: Sunucu ve istemci arasındaki bağlantıları etkin bir şekilde izleme ve yönetme.
*   🛠️ **Basit Entegrasyon**: .NET Core sunucusu ve JavaScript istemcileriyle kolay kurulum ve kullanım.
*   🧩 **Genişletilebilir Mimari**: Kendi gerçek zamanlı özelliklerinizi kolayca eklemek için esnek bir yapı sunar.
*   🌐 **Çapraz Platform Desteği**: HTML/JavaScript istemcilerle tarayıcılar arası uyumluluk.

## 🏗️ Teknik Mimari

Bu proje, bir ASP.NET Core SignalR sunucusu ve standart HTML/CSS/JavaScript kullanan bir istemci uygulaması olmak üzere iki ana bölümden oluşmaktadır.

| Teknoloji                | Amaç                                       | Temel Fayda                                                                     |
| :----------------------- | :----------------------------------------- | :------------------------------------------------------------------------------ |
| **ASP.NET Core SignalR** | Sunucu Tarafı Gerçek Zamanlı İletişim      | WebSockets, Long Polling ve SSE'yi otomatik yöneterek geliştirme kolaylığı sağlar. |
| **HTML/CSS/JavaScript**  | İstemci Tarafı Kullanıcı Arayüzü           | Tarayıcı tabanlı uygulamalar için standart ve erişilebilir bir arayüz sunar.     |
| **.NET 6+ SDK**          | Geliştirme Ortamı ve Çalışma Zamanı        | Modern, yüksek performanslı ve çapraz platform uyumlu sunucu uygulamaları geliştirme. |

### Dizin Yapısı

```
SignalR-Basics/
├── ClientSide/
│   ├── index.html         # İstemci tarafı kullanıcı arayüzü
│   ├── style.css          # İstemci tarafı stil dosyası
│   └── app.js             # SignalR istemci bağlantısı ve mantığı
├── ServerSide/
│   ├── SignalR_Basics.csproj # Sunucu tarafı proje dosyası
│   ├── Program.cs         # ASP.NET Core uygulamasının başlangıç noktası ve SignalR yapılandırması
│   ├── Hubs/
│   │   └── ChatHub.cs     # SignalR Hub'ı, istemci-sunucu iletişim mantığı
│   └── appsettings.json   # Sunucu tarafı yapılandırma dosyası
├── .gitignore             # Git tarafından izlenmeyecek dosyalar
├── LICENSE                # Proje lisans bilgileri
└── README.md              # Bu proje açıklaması
```

## 🛠️ Kurulum ve Çalıştırma

Bu projeyi yerel ortamınızda çalıştırmak için aşağıdaki adımları izleyin.

### Önkoşullar

Başlamadan önce sisteminizde aşağıdaki yazılımların kurulu olduğundan emin olun:

*   **[.NET 6.0 SDK veya üzeri](https://dotnet.microsoft.com/download)**
*   Modern bir web tarayıcısı (Chrome, Firefox, Edge vb.)
*   Tercihen bir kod düzenleyici (Visual Studio Code veya Visual Studio)

### Adım Adım Kurulum

1.  **Depoyu Klonlayın**:
    Komut satırınızı açın ve projeyi yerel makinenize klonlamak için aşağıdaki komutu çalıştırın:

    ```bash
    git clone https://github.com/username/SignalR-Basics.git
    cd SignalR-Basics
    ```

2.  **Sunucu Tarafını Başlatın**:
    Sunucu projesi `ServerSide` dizininde bulunmaktadır. Bu dizine gidin ve uygulamayı başlatın:

    ```bash
    cd ServerSide
    dotnet run
    ```
    Sunucu varsayılan olarak `https://localhost:5001` (veya benzer bir portta) çalışmaya başlayacaktır.

3.  **İstemci Tarafını Açın**:
    Ayrı bir tarayıcı penceresi veya sekmesi açın ve `ClientSide` dizinindeki `index.html` dosyasını doğrudan açın. Tarayıcınızda dosya yolunu kullanarak veya bir Live Server eklentisi (VS Code için) ile açabilirsiniz:

    ```
    file:///path/to/SignalR-Basics/ClientSide/index.html
    ```
    Veya Live Server kullanıyorsanız:
    ```
    http://127.0.0.1:5500/ClientSide/index.html
    ```

Artık hem sunucu hem de istemci çalışır durumda olmalı ve gerçek zamanlı iletişimi test edebilirsiniz!

## 🤝 Katkıda Bulunmak İster Misiniz?

Bu projeyi daha iyi hale getirmek için katkılarınızı memnuniyetle karşılarız! Her türlü hata düzeltmesi, yeni özellik veya belge iyileştirmesi değerlidir.

Katkıda bulunmak için lütfen aşağıdaki adımları izleyin:

1.  **Depoyu Fork'layın**: Kendi GitHub hesabınıza bu deponun bir kopyasını oluşturun.
2.  **Yeni bir dal oluşturun**: Özellik veya hata düzeltmeniz için anlamlı bir isimle yeni bir dal oluşturun (örneğin, `feature/add-group-chat` veya `fix/connection-bug`).
    ```bash
    git checkout -b feature/your-feature-name
    ```
3.  **Değişikliklerinizi yapın ve commit'leyin**: Kodunuzu yazın, test edin ve anlamlı commit mesajları ile değişikliklerinizi kaydedin.
    ```bash
    git commit -m "feat: Yeni özellik eklendi: [özellik adı]"
    ```
4.  **Değişikliklerinizi orijinal depoya push'layın**: Kendi fork'unuza değişikliklerinizi yükleyin.
    ```bash
    git push origin feature/your-feature-name
    ```
5.  **Bir Pull Request (PR) açın**: Orijinal depoya bir Pull Request açın. Lütfen değişikliklerinizi açıklayan net bir başlık ve detaylı bir açıklama ekleyin.

Desteğiniz için teşekkür ederiz!

**Lisans Özeti**:
*   **İzinler**: Ticari kullanım, dağıtım, değişiklik ve özel kullanım serbesttir.
*   **Kısıtlamalar**: Lisans ve telif hakkı bildirimi tüm kopyalara veya önemli bölümlere dahil edilmelidir.
*   **Sorumluluk Reddi**: Proje "olduğu gibi" sağlanır, herhangi bir garanti veya sorumluluk olmaksızın.

---
