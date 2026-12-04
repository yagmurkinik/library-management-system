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

![Frontend](https://skillicons.dev/icons?i=angular,ts,html,css)

### Backend

![Backend](https://skillicons.dev/icons?i=cs,dotnet)
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/entityframeworkcore/entityframeworkcore-original.svg" width="48" height="48" title="Entity Framework Core"/>
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/swagger/swagger-original.svg" width="48" height="48" title="Swagger"/>
<img src="https://cdn.simpleicons.org/jsonwebtokens/FFFFFF" width="48" height="48" title="JWT"/>

- ASP.NET Core Web API
- ASP.NET Core Identity
- Entity Framework Core
- JWT Authentication
- Swagger

### Veritabanı

<img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/microsoftsqlserver/microsoftsqlserver-original.svg" width="48" height="48" title="Microsoft SQL Server"/>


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
