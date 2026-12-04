# Kütüphane Yönetim Sistemi

Angular ve ASP.NET Core Web API kullanılarak geliştirilen,
kütüphane süreçlerinin dijital ortamda yönetilmesini sağlayan
full-stack web uygulamasıdır.

## Proje Özellikleri

- Kullanıcı kayıt ve giriş işlemleri
- JWT tabanlı kimlik doğrulama
- Rol tabanlı yetkilendirme
- Kitap ekleme, silme, güncelleme ve listeleme
- Kitap ödünç alma ve iade işlemleri
- Stok takibi
- Yönetici ve kullanıcı işlemleri
- REST API entegrasyonu

## Kullanılan Teknolojiler

### Frontend
- Angular
- TypeScript
- HTML
- CSS

### Backend
- ASP.NET Core Web API
- C#
- Entity Framework Core
- ASP.NET Core Identity
- JWT Authentication
- Swagger

### Veritabanı
- Microsoft SQL Server

## Proje Yapısı

- frontend/ : Kullanıcı arayüzü
- backend/ : API, iş mantığı ve veritabanı işlemleri

## Güvenlik ve Yapılandırma

JWT gizli anahtarı kaynak kodunda saklanmamaktadır.
Yerel geliştirme ortamında .NET User Secrets üzerinden
Jwt:Key değeri tanımlanmalıdır.

## Proje Hakkında

Bu proje, staj sürecinde full-stack yazılım geliştirme,
veritabanı yönetimi, REST API, kimlik doğrulama ve
yetkilendirme konularında uygulamalı deneyim kazanmak
amacıyla geliştirilmiştir.