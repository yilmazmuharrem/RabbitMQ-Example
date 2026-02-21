# ?? RabbitMQ E?itim Projesi

Bu proje, RabbitMQ'nun temel kavramlar?n? pratik örneklerle ö?retmek için tasarlanm??t?r.

## ?? Ön Gereksinimler

- .NET 9.0+
- Docker Desktop
- RabbitMQ Docker Container

```bash
# RabbitMQ'yu Docker ile çal??t?r
docker run -d --hostname my-rabbit --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:management
```

- **Management UI:** http://localhost:15672
- **Kullan?c?:** guest / **?ifre:** guest

---

## ??? Proje Yap?s?

```
QueExample/
??? RabbitMQ.Shared/              # Ortak modeller ve sabitler
?   ??? RabbitMQConstants.cs      # Queue, Exchange isimleri, ba?lant? bilgileri
?   ??? Models/
?       ??? OrderCreatedEvent.cs  # Sipari? event modeli
?       ??? LogMessage.cs         # Log mesaj modeli
?
??? RabbitMQ.Publisher/           # Mesaj gönderen (Producer)
?   ??? Program.cs               # Ana menü
?   ??? Examples/
?       ??? 01_SimpleQueuePublisher.cs     # Basit kuyruk
?       ??? 02_WorkerQueuePublisher.cs     # ?? da??t?m?
?       ??? 03_FanoutExchangePublisher.cs  # Broadcast
?       ??? 04_DirectExchangePublisher.cs  # Yönlendirme
?
??? RabbitMQ.Consumer/            # Mesaj alan (Consumer)
    ??? Program.cs                # Ana menü
    ??? Examples/
        ??? 01_SimpleQueueConsumer.cs      # Basit kuyruk dinleyici
        ??? 02_WorkerQueueConsumer.cs      # Worker dinleyici
        ??? 03_FanoutExchangeConsumer.cs   # Broadcast dinleyici
        ??? 04_DirectExchangeConsumer.cs   # Yönlendirmeli dinleyici
```

---

## ?? Senaryolar

### ?? Senaryo 1: Simple Queue (Basit Kuyruk)
En temel kullan?m. Bir mesaj gönder, bir consumer als?n.

```
Publisher ??? Queue ??? Consumer
```

```bash
# Terminal 1: Consumer ba?lat
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 1

# Terminal 2: Publisher çal??t?r
cd RabbitMQ.Publisher && dotnet run   # Seçenek: 1
```

---

### ?? Senaryo 2: Worker Queue (?? Da??t?m?)
Birden fazla consumer ayn? kuyru?u dinler. Mesajlar s?rayla da??t?l?r.

```
                 ???? Consumer 1 (Worker-1)
Publisher ??? Queue ??? Consumer 2 (Worker-2)
                 ???? Consumer 3 (Worker-3)
```

```bash
# Terminal 1: Worker-1
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 2, ?sim: Worker-1

# Terminal 2: Worker-2
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 2, ?sim: Worker-2

# Terminal 3: Publisher (20 i? gönder)
cd RabbitMQ.Publisher && dotnet run   # Seçenek: 2
```

---

### ?? Senaryo 3: Fanout Exchange (Broadcast)
Mesaj tüm ba?l? kuyruklara kopyalan?r.

```
                       ???? Email Servisi
Publisher ??? Exchange ??? SMS Servisi
                       ???? Push Servisi
```

```bash
# Terminal 1: Email servisi
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 3, Servis: email

# Terminal 2: SMS servisi
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 3, Servis: sms

# Terminal 3: Publisher
cd RabbitMQ.Publisher && dotnet run   # Seçenek: 3
```

---

### ?? Senaryo 4: Direct Exchange (Yönlendirme)
Mesajlar routing key'e göre farkl? kuyruklara yönlendirilir.

```
                         routing_key="log.error"
Publisher ??? Exchange ??????????????????????? error-queue ??? Error Consumer
                  ?      routing_key="log.info"
                  ???????????????????????????? info-queue  ??? Info Consumer
```

```bash
# Terminal 1: Sadece error loglar? dinle
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 4, Level: error

# Terminal 2: Sadece info loglar? dinle
cd RabbitMQ.Consumer && dotnet run    # Seçenek: 4, Level: info

# Terminal 3: Publisher
cd RabbitMQ.Publisher && dotnet run   # Seçenek: 4
```

---

## ?? Temel Kavramlar Özeti

| Kavram | Aç?klama |
|--------|----------|
| **Connection** | RabbitMQ'ya TCP ba?lant?s? (a??r, bir tane yeter) |
| **Channel** | Ba?lant? içindeki hafif sanal kanal (her i?lem için ayr?) |
| **Queue** | Mesajlar?n FIFO s?ras?yla bekletildi?i kuyruk |
| **Exchange** | Mesajlar? kuyruklara yönlendiren da??t?c? |
| **Binding** | Exchange ile Queue aras?ndaki ba?lant? |
| **Routing Key** | Mesaj?n hangi kuyru?a gidece?ini belirleyen anahtar |
| **ACK** | Mesaj?n ba?ar?yla i?lendi?ini onaylama (Acknowledgment) |
| **Prefetch** | Consumer'?n ayn? anda alabilece?i max mesaj say?s? |
| **Durable** | RabbitMQ restart olursa queue/exchange kaybolmas?n |
| **Persistent** | Mesaj diske yaz?ls?n (restart'ta kaybolmas?n) |

---

## ?? Management UI'da Ne Kontrol Edilir?

1. **Queues** sekmesi ? Kuyruklardaki mesaj say?s?n? gösterir
2. **Exchanges** sekmesi ? Tan?ml? exchange'leri gösterir
3. **Connections** sekmesi ? Aktif ba?lant?lar? gösterir
4. **Channels** sekmesi ? Aç?k kanallar? gösterir

