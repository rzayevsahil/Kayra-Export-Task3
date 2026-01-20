# Kayra Export Task 3 - Full Stack Microservices & Micro-Frontend Project

Bu proje, dağıtık sistemler, mikroservis mimarisi ve mikro-frontend yaklaşımlarını içeren kapsamlı bir e-ticaret simülasyonudur. .NET 8, Next.js, Docker, RabbitMQ ve YARP gibi modern teknolojiler kullanılarak geliştirilmiştir.

## 🏗 Mimari Genel Bakış

Proje, **Backend** tarafında parçalanmış mikroservisler ve **Frontend** tarafında birleştirilmiş mikro-frontend'lerden oluşur.

### 🔌 Backend Mimarisi
- **API Gateway (YARP):** Tüm dış istekleri karşılar ve ilgili mikroservislere yönlendirir (Reverse Proxy).
- **Auth Service:** Kullanıcı kimlik doğrulama (JWT) ve yönetimi.
- **Product Service:** Ürün yönetimi (CQRS, Onion Architecture).
- **Log Service:** Merkezi loglama (Event-Driven).
- **Event Bus (RabbitMQ):** Servisler arası asenkron iletişim.
- **Veritabanı (PostgreSQL):** Her servisin kendi izole veritabanı şeması bulunur.

### 🎨 Frontend Mimarisi (Micro-Frontends)
Frontend, **Module Federation** kullanılarak parçalara ayrılmıştır:
- **Home App (Host):** Ana uygulama. Ürün listesini gösterir ve diğer mikro-frontend'leri (Cart) içinde barındırır.
- **Cart App (Remote):** Sepet yönetimi. Bağımsız bir Next.js uygulamasıdır ve `CartList` bileşenini dışarıya (expose) açar.

---

## 🚀 Kurulum ve Çalıştırma

Projeyi çalıştırmanın en kolay ve önerilen yolu **Docker Compose** kullanmaktır.

### Gereksinimler
- Docker & Docker Compose
- Git

### Adım Adım Çalıştırma

1. **Repoyu Klonlayın:**
   ```bash
   git clone <repo-url>
   cd kayra_export_task3
   ```

2. **Uygulamayı Başlatın:**
   Terminalde `docker` klasörüne gidin ve compose komutunu çalıştırın:
   ```bash
   cd docker
   docker-compose up -d
   ```
   *(Not: İlk çalıştırmada image'ların oluşması 5-10 dakika sürebilir. Lütfen bekleyin.)*

3. **Kontrol Edin:**
   ```bash
   docker-compose ps
   ```

### Uygulama Adresleri
- **🏠 Home App:** [http://localhost:3000](http://localhost:3000)
- **🛒 Cart App:** [http://localhost:3001](http://localhost:3001)
- **🌐 API Gateway:** [http://localhost:5000](http://localhost:5000)
- **📊 RabbitMQ:** [http://localhost:15672](http://localhost:15672) (admin/admin123)
- **📝 SEQ Logs:** [http://localhost:5341](http://localhost:5341)

---

## 🛠 Tasarım Kararları

### 1. Neden Module Federation?
Büyük frontend uygulamalarını yönetilebilir parçalara bölmek için kullanıldı. **Home App**, **Cart App**'in bileşenlerini çalışma zamanında (runtime) dinamik olarak yükler. Bu sayede sepet ekibi ve ürün ekibi birbirini bloklamadan bağımsız geliştirme yapabilir.

### 2. Frontend İletişimi (Custom Events)
Host (Home) ve Remote (Cart) uygulamaları aynı tarayıcı penceresinde çalıştığı için, aralarındaki iletişim **Browser Custom Events** ile sağlandı.
- **Senaryo:** Kullanıcı sepete ürün eklediğinde veya sildiğinde.
- **`addToCart` Event:** Home App -> Cart App'e veri gönderir.
- **`cartUpdated` Event:** Cart App -> Home App'e stok güncellemesi için haber verir.

### 3. Backend İletişimi (Event-Driven)
Servisler arası doğrudan bağımlılığı (coupling) azaltmak için **RabbitMQ** kullanıldı.
- Örn: Ürün oluşturulduğunda `ProductCreatedEvent` fırlatılır, Log Service bunu dinler ve kaydeder.

---

## 💻 Geliştirme (Local Development)

Projeyi Docker olmadan, geliştirme modunda çalıştırmak isterseniz:

**Backend için:**
1. İlgili servis klasörüne gidin (örn: `src/backend/services/product-service/...`).
2. `dotnet run` komutunu çalıştırın.
3. *Not: PostgreSQL ve RabbitMQ'nun Docker üzerinde çalıştığından emin olun.*

**Frontend için:**
1. `src/frontend/home-app` ve `src/frontend/cart-app` klasörlerinde sırasıyla:
   ```bash
   npm install
   npm run dev
   ```
2. Home App 3000, Cart App 3001 portunda çalışacaktır.

---

## 🧪 Test Senaryoları
Sistemin çalıştığını doğrulamak için:

1. **Home App'i açın (localhost:3000).** Ürünlerin listelendiğini görün.
2. **Sepete Ekle:** Bir ürüne "Add to Cart" deyin. Ürün stok sayısının azaldığını ve sepetin güncellendiğini görün.
3. **Sepetten Çıkar:** Sepet (Cart) kısmından ürünü silin. Ürün listesindeki stoğun **anlık olarak geri arttığını** doğrulayın.
