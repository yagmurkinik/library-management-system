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

![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)

### Backend

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=for-the-badge)
![Identity](https://img.shields.io/badge/ASP.NET_Core_Identity-555555?style=for-the-badge)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)

### Veritabanı

![SQL Server](https://img.shields.io/badge/Microsoft_SQL_Server-CC2927?style=for-the-badge&logoColor=white)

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
