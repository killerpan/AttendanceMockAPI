# Mock Attendance API - Sistema de Asistencia Simulado

API independiente que simula un sistema real de control de asistencia para pruebas de integración.

## 🚀 Inicio Rápido

### Ejecutar la API:

```bash
dotnet run
```

### Acceder a Swagger:

```
https://localhost:7001/swagger
```

## 📚 Endpoints Disponibles

### 1. Health Check
```
GET /api/attendance/health
```

### 2. Obtener Asistencia por Empresa
```
GET /api/attendance/company/{companyId}?startDate=2025-10-01&endDate=2025-10-31
```

### 3. Consultar Asistencia (POST)
```
POST /api/attendance/query
{
  "companyId": 1,
  "startDate": "2025-10-01",
  "endDate": "2025-10-31"
}
```

### 4. Exportar en Formato de Integración (Recomendado)
```
GET /api/attendance/export/{companyId}
```

Este endpoint retorna datos en el formato exacto que espera la API de integración de liquidaciones.

## 🔗 Integración

### Ejemplo de uso con la API de Integración:

```bash
# 1. Obtener datos del mock
curl -k https://localhost:7001/api/attendance/export/1 > attendance.json

# 2. Enviar a la API de Integración
curl -X POST https://localhost:5001/api/attendance/import \
  -k \
  -H "Content-Type: application/json" \
  -d @attendance.json
```

### Con PowerShell:

```powershell
# Obtener datos del mock
$mockData = Invoke-RestMethod -Uri "https://localhost:7001/api/attendance/export/1" -SkipCertificateCheck

# Enviar a Integration API
$headers = @{ "Content-Type" = "application/json" }
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/attendance/import" `
    -Method Post `
    -Headers $headers `
    -Body ($mockData | ConvertTo-Json -Depth 10) `
    -SkipCertificateCheck

Write-Host "Importados: $($response.processedRecords) registros"
```

## 📊 Datos Generados

La API genera automáticamente:

- **8 empleados** simulados (E001 a E008)
- Asistencia de **lunes a viernes**
- **90% de probabilidad** de asistencia por día
- Horarios variables:
  - Entrada: Entre 7:45 AM y 8:30 AM
  - Trabajo: Entre 8 y 10 horas
- **Horas extras** calculadas automáticamente (> 9 horas)
- Formato **100% compatible** con la API de Integración

## 🎯 Propósito

Esta API permite:

✅ Probar la integración sin sistemas reales  
✅ Generar datos de prueba consistentes  
✅ Validar el flujo completo de importación  
✅ Desarrollar sin infraestructura de producción  
✅ Simular diferentes escenarios de asistencia  

## ⚙️ Configuración

### Puerto por defecto:
- **HTTPS:** 7001
- **HTTP:** 5000

### Cambiar puerto:

Editar `appsettings.json`:

```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://localhost:PUERTO_DESEADO"
      }
    }
  }
}
```

## 🔧 Tecnologías

- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- Generación de datos aleatorios

## 📝 Notas

- Esta es una API **stateless** (sin base de datos)
- Los datos se generan **en tiempo real** cada vez que se consulta
- Para datos consistentes, guarda la respuesta en un archivo JSON
- Puedes modificar empleados y horarios en `AttendanceController.cs`

## 🎉 ¡Listo para usar!

Esta API es completamente independiente y lista para probar tu sistema de integración.
