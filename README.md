# API për Menaxhimin e Studentëve

Projekti i lëndës "Programim Dot-Net" - Zbatim i operacioneve CRUD

## Përshkrimi i Projektit

Este API i thjeshtë që mundëson menaxhimin e të dhënave të studentëve me operacione bazë:
- **Create (Krijoni)** - Shtoni studentë të rinj
- **Read (Lexoni)** - Shfaqni informacionin e studentëve
- **Update (Përditësoni)** - Ndryshoni të dhënat e studentëve
- **Delete (Fshini)** - Hiqni studentët

## Teknologjitë e Përdorura

- **.NET 6+** - Framework
- **C#** - Gjuha e programimit
- **ASP.NET Core** - Web API
- **In-Memory Storage** - Ruajtja e të dhënave në memorie (Klasë Statike)

## Struktura e Projektit

```
StudentManagementAPI/
├── Models/
│   └── Studenti.cs
├── Services/
│   └── DepozitaStudentesh.cs
├── Controllers/
│   └── StudentetController.cs
├── Program.cs
├── appsettings.json
└── README.md
```

## Instalimi dhe Ekzekutimi

### Kërkesë paraprake:
- .NET 6 SDK ose më i ri
- Visual Studio ose VS Code

### Hapat:

1. **Klononi repository-n:**
   ```bash
   git clone https://github.com/Vango484/StudentManagementAPI.git
   cd StudentManagementAPI
   ```

2. **Restauroni paketat:**
   ```bash
   dotnet restore
   ```

3. **Ekzekutoni projektin:**
   ```bash
   dotnet run
   ```

4. **API do të jetë i disponueshëm në:**
   ```
   https://localhost:5001
   ```

## Endpoint-et e API-t

### 1. Merrni të gjithë studentët
```http
GET /api/studentet
```

**Përgjigje:**
```json
[
  {
    "id": 1,
    "emri": "Ali Kelmendi",
    "email": "ali@example.com",
    "mosha": 20,
    "specialiteti": "Programim"
  }
]
```

### 2. Merrni studentë me ID
```http
GET /api/studentet/{id}
```

**Përgjigje:**
```json
{
  "id": 1,
  "emri": "Ali Kelmendi",
  "email": "ali@example.com",
  "mosha": 20,
  "specialiteti": "Programim"
}
```

### 3. Shtoni studentë të ri
```http
POST /api/studentet
Content-Type: application/json
```

**Trupat e kërkesës:**
```json
{
  "emri": "Vera Berisha",
  "email": "vera@example.com",
  "mosha": 21,
  "specialiteti": "Rrjetet e Kompjuterit"
}
```

### 4. Përditësoni të dhënat e studentit
```http
PUT /api/studentet/{id}
Content-Type: application/json
```

**Trupat e kërkesës:**
```json
{
  "emri": "Ali Kelmendi",
  "email": "ali.i.ri@example.com",
  "mosha": 21,
  "specialiteti": "Programim Web"
}
```

### 5. Fshini studentë
```http
DELETE /api/studentet/{id}
```

## Testimi i API-t

Mund të përdorni **Postman** ose **Swagger UI** (i integruar në /swagger):
```
https://localhost:5001/swagger
```

## Shembull i Përdorimit

### Shtim i studentit të ri:
```bash
curl -X POST https://localhost:5001/api/studentet \
  -H "Content-Type: application/json" \
  -d '{
    "emri": "Arben Muça",
    "email": "arben@example.com",
    "mosha": 22,
    "specialiteti": "Siguria e Informacionit"
  }'
```

### Merrni të gjithë studentët:
```bash
curl https://localhost:5001/api/studentet
```

### Përditësimi i studentit:
```bash
curl -X PUT https://localhost:5001/api/studentet/1 \
  -H "Content-Type: application/json" \
  -d '{
    "emri": "Arben Muça",
    "email": "arben.i.ri@example.com",
    "mosha": 23,
    "specialiteti": "Siguria e Informacionit"
  }'
```

### Fshim i studentit:
```bash
curl -X DELETE https://localhost:5001/api/studentet/1
```

## Detajet e Zbatimit

- **Modelat**: Klasa `Studenti` që përfaqëson të dhënat e studentit
- **Ruajtja e të dhënave**: Klasë statike `DepozitaStudentesh` që përdor një `List<T>` në memorie
- **Kontrollluesit**: `StudentetController` me të gjitha operacionet CRUD
- **Validimi**: Kontroller i thjeshtë për të dhënat e hyrjes

## Autorë

Projekti për lëndën "Programim Dot-Net"

## Licenca

MIT
