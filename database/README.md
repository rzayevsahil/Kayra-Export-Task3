# 📊 Database Schema ve Örnek Veriler

Bu klasör, projedeki tüm entity'lerin PostgreSQL database schema'larını ve örnek verileri içerir.

## 📁 Dosyalar

- **`01_create_tables.sql`** - Tüm tabloları oluşturan CREATE TABLE scriptleri
- **`02_insert_sample_data.sql`** - Örnek veriler için INSERT scriptleri
- **`README.md`** - Bu dosya

## 🗄️ Database Yapısı

### 1. kayra_auth (Auth Service Database)

#### Tablolar:
- **AspNetUsers** - Kullanıcılar (ApplicationUser entity)
- **AspNetRoles** - Roller (Admin, User, vb.)
- **AspNetUserRoles** - Kullanıcı-Rol ilişkisi
- **AspNetUserClaims** - Kullanıcı claim'leri
- **AspNetUserLogins** - External login bilgileri
- **AspNetUserTokens** - Kullanıcı token'ları
- **AspNetRoleClaims** - Rol claim'leri
- **RefreshTokens** - Refresh token'lar

#### Örnek Veriler:
- 3 kullanıcı (1 Admin, 2 User)
- 2 rol (Admin, User)
- 2 refresh token

### 2. kayra_product (Product Service Database)

#### Tablolar:
- **Products** - Ürünler

#### Örnek Veriler:
- 8 ürün (Laptop, Mouse, Keyboard, Monitor, Headphones, Webcam, USB Drive, External Hard Drive)

### 3. kayra_logs (Log Service Database)

#### Tablolar:
- **LogEntries** - Log kayıtları

#### Örnek Veriler:
- 8 log kaydı (Information, Warning, Error seviyelerinde)

## 🚀 Kullanım

### 1. Database'leri Oluşturma

Eğer database'ler yoksa, önce oluşturun:

```sql
-- PostgreSQL'e bağlanın
psql -U postgres -h localhost

-- Database'leri oluşturun
CREATE DATABASE kayra_auth;
CREATE DATABASE kayra_product;
CREATE DATABASE kayra_logs;
```

### 2. Tabloları Oluşturma

```bash
# Docker container içinde çalışıyorsanız
docker exec -i kayra-postgres psql -U postgres < database/01_create_tables.sql

# Veya lokal PostgreSQL kullanıyorsanız
psql -U postgres -h localhost -f database/01_create_tables.sql
```

### 3. Örnek Verileri Ekleme

```bash
# Docker container içinde çalışıyorsanız
docker exec -i kayra-postgres psql -U postgres < database/02_insert_sample_data.sql

# Veya lokal PostgreSQL kullanıyorsanız
psql -U postgres -h localhost -f database/02_insert_sample_data.sql
```

## ⚠️ Notlar

1. **Identity Framework**: Auth Service, ASP.NET Core Identity kullanır. Bu framework otomatik olarak tabloları oluşturur (migration ile). Bu SQL scriptleri manuel oluşturma için referans amaçlıdır.

2. **Password Hash**: INSERT scriptindeki password hash'ler örnek amaçlıdır. Gerçek kullanımda Identity framework otomatik olarak hash oluşturur.

3. **UUID Generation**: PostgreSQL'de `gen_random_uuid()` fonksiyonu UUID oluşturmak için kullanılır.

4. **ON CONFLICT**: INSERT scriptlerinde `ON CONFLICT DO NOTHING` kullanılmıştır. Bu sayede script'i birden fazla çalıştırabilirsiniz.

## 🔍 Veritabanı Bağlantı Bilgileri

Docker Compose kullanıyorsanız:

```
Host: localhost
Port: 5432
User: postgres
Password: postgres123
Databases: kayra_auth, kayra_product, kayra_logs
```

## 📝 Entity - Tablo Eşleşmesi

| Entity | Database | Table | Primary Key |
|--------|----------|-------|-------------|
| ApplicationUser | kayra_auth | AspNetUsers | Id (VARCHAR) |
| RefreshToken | kayra_auth | RefreshTokens | Id (UUID) |
| Product | kayra_product | Products | Id (UUID) |
| LogEntry | kayra_logs | LogEntries | Id (UUID) |
