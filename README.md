<div align="center">

<img src="https://capsule-render.vercel.app/api?type=venom&color=0:0F172A,50:1D4ED8,100:38BDF8&height=220&section=header&text=Universidad&fontSize=60&fontColor=FFFFFF&animation=fadeIn&fontAlignY=40&desc=Pr%C3%A1cticas%20y%20aplicaciones%20desarrolladas%20durante%20la%20carrera&descAlignY=62&descSize=16" width="100%"/>

<img src="https://img.shields.io/badge/Python-3776AB?style=for-the-badge&logo=python&logoColor=white"/>
<img src="https://img.shields.io/badge/Flask-000000?style=for-the-badge&logo=flask&logoColor=white"/>
<img src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white"/>
<img src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"/>
<img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white"/>

</div>

<br/>

## 📚 Contenido

Este repositorio contiene **dos proyectos independientes**:

<table>
<tr>
<td width="50%" valign="top">

### 🏦 [Sistema Bancario](#-sistema-bancario-banco-23)
API REST + aplicación de escritorio para gestionar clientes, depósitos, retiros y balances.

![Python](https://img.shields.io/badge/Python-3776AB?style=flat-square&logo=python&logoColor=white)
![Flask](https://img.shields.io/badge/Flask-000000?style=flat-square&logo=flask&logoColor=white)
![Tkinter](https://img.shields.io/badge/Tkinter-1D4ED8?style=flat-square&logo=python&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat-square&logo=sqlite&logoColor=white)

</td>
<td width="50%" valign="top">

### 🎄 [Proyecto Navidad](#-proyecto-navidad)
Aplicación de escritorio para consultar y calcular compras de artículos navideños.

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework%204.7.2-0F172A?style=flat-square&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=flat-square&logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)

</td>
</tr>
</table>

<br/>

---

## 🏦 Sistema Bancario (`banco 23`)

Aplicación bancaria compuesta por un **backend REST** desarrollado con Flask y SQLite, y una **interfaz gráfica de escritorio** desarrollada con Tkinter.

```mermaid
flowchart LR
    A[🖥️ Frontend<br/>Tkinter] -- HTTP / JSON --> B[⚙️ Backend<br/>Flask API]
    B -- SQL --> C[(🗄️ SQLite<br/>banco.db)]
```

### ✨ Funcionalidades

| | Funcionalidad |
| :---: | --- |
| 👤 | Registrar y modificar clientes |
| 💰 | Registrar depósitos y retiros |
| 📊 | Consultar el saldo de un cliente |
| ✅ | Validar que los montos sean positivos |
| 🚫 | Impedir retiros superiores al saldo disponible |
| 🔍 | Detectar números de cédula duplicados |

### 📁 Estructura

```text
banco 23/
├── backend/
│   ├── app.py            # API Flask
│   ├── database.py       # Acceso y esquema SQLite
│   └── banco.db          # Base de datos
└── frontend/
    ├── main.py           # Punto de entrada
    ├── frmPrincipal.py
    ├── cliente.py
    ├── deposito.py
    ├── retiro.py
    ├── balance.py
    └── conexion.py
```

### 📋 Requisitos

- **Python 3**
- **Tkinter** (normalmente incluido con la instalación estándar de Python en Windows)
- **Flask** y **Flask-CORS**

Instala las dependencias desde la raíz del repositorio:

```powershell
py -m pip install flask flask-cors
```

### ▶️ Ejecución

**1. Inicia el backend**

```powershell
cd "banco 23\backend"
py app.py
```

> [!NOTE]
> La API quedará disponible en `http://127.0.0.1:5000`. La base de datos `banco.db` y sus tablas se crean automáticamente al arrancar.

**2. En otra terminal, inicia la interfaz gráfica**

```powershell
cd "banco 23\frontend"
py main.py
```

### 🔌 Endpoints

| Método | Ruta | Descripción |
| :---: | --- | --- |
| ![GET](https://img.shields.io/badge/GET-22C55E?style=flat-square) | `/` | Verifica que la API esté funcionando |
| ![POST](https://img.shields.io/badge/POST-3B82F6?style=flat-square) | `/api/iniciodb` | Inicializa las tablas |
| ![POST](https://img.shields.io/badge/POST-3B82F6?style=flat-square) | `/api/clientes` | Registra un cliente |
| ![GET](https://img.shields.io/badge/GET-22C55E?style=flat-square) | `/api/clientes` | Lista los clientes |
| ![GET](https://img.shields.io/badge/GET-22C55E?style=flat-square) | `/api/clientes/<id>` | Consulta un cliente |
| ![PUT](https://img.shields.io/badge/PUT-F59E0B?style=flat-square) | `/api/clientes/<id>` | Modifica un cliente |
| ![POST](https://img.shields.io/badge/POST-3B82F6?style=flat-square) | `/api/depositos` | Registra un depósito |
| ![POST](https://img.shields.io/badge/POST-3B82F6?style=flat-square) | `/api/retiros` | Registra un retiro |
| ![GET](https://img.shields.io/badge/GET-22C55E?style=flat-square) | `/api/balance/<id>` | Consulta el balance |

<details>
<summary><b>📨 Ejemplos de peticiones</b></summary>

<br/>

**Registro de cliente** — `POST /api/clientes`

```json
{
  "Nombre": "Ana Pérez",
  "Cedula": "001-0000000-0"
}
```

**Depósito o retiro** — `POST /api/depositos` · `POST /api/retiros`

```json
{
  "ClienteId": 1,
  "Monto": 1500.00
}
```

</details>

<br/>

---

## 🎄 Proyecto Navidad

Aplicación de escritorio desarrollada con **C# y Windows Forms** para la consulta y el cálculo de compras de artículos navideños.

### ✨ Funcionalidades

- 📥 Carga los datos de la tabla `compra` desde SQL Server.
- ✏️ Permite introducir costo y cantidad.
- 🧮 Calcula automáticamente el total mediante `Costo * Cantidad`.
- 🗃️ Incluye un `DataSet` tipado y un `TableAdapter` para operaciones CRUD sobre SQL Server.

### 📁 Estructura

```text
navidad/
└── proyecto_navidad/
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Program.cs
    ├── NavidadDBDataSet.xsd
    ├── App.config
    └── proyecto_navidad.csproj
```

### 📋 Requisitos

- **Windows**
- **Visual Studio** con la carga de trabajo *Desarrollo de escritorio .NET*
- **.NET Framework 4.7.2**
- **SQL Server** o **SQL Server Express**

### 🗄️ Configuración de la base de datos

La conexión configurada en `App.config` y `Properties/Settings.settings` utiliza:

| Parámetro | Valor |
| --- | --- |
| Servidor | `DEUX\SQLEXPRESS` |
| Base de datos | `NavidadDB` |
| Autenticación | Integrada de Windows |

> [!IMPORTANT]
> Actualiza la cadena de conexión `NavidadDB` con tu propio servidor y usuario antes de ejecutar el proyecto.

El `DataSet` espera una tabla llamada `compra` con el siguiente esquema:

| Columna | Tipo | Obligatorio |
| --- | --- | :---: |
| `id` | `int` (clave primaria) | ✅ |
| `Articulo` | `varchar` | ✅ |
| `Costo` | `decimal(18, 0)` | ✅ |
| `Cantidad` | `int` | ✅ |
| `Total` | `decimal(18, 0)` | ✅ |
| `fecha` | `varchar` | ❌ |

<details>
<summary><b>🛠️ Script de creación de la base de datos</b></summary>

<br/>

```sql
CREATE DATABASE NavidadDB;
GO

USE NavidadDB;
GO

CREATE TABLE dbo.compra (
    id INT IDENTITY(1,1) PRIMARY KEY,
    Articulo VARCHAR(100) NOT NULL,
    Costo DECIMAL(18, 2) NOT NULL,
    Cantidad INT NOT NULL,
    Total DECIMAL(18, 2) NOT NULL,
    fecha VARCHAR(50) NULL
);
```

</details>

### ▶️ Ejecución

1. Abre `proyecto_navidad.slnx` en Visual Studio.
2. Restaura y abre el proyecto.
3. Pulsa **Iniciar** ▶️.

<br/>

---

## 🚧 Estado del proyecto

| Proyecto | Estado | Notas |
| --- | :---: | --- |
| 🏦 Sistema Bancario | ![Funcional](https://img.shields.io/badge/Funcional-22C55E?style=flat-square) | Operativo mediante la API Flask y la interfaz Tkinter. |
| 🎄 Proyecto Navidad | ![En desarrollo](https://img.shields.io/badge/En%20desarrollo-F59E0B?style=flat-square) | El botón **Save** aún no guarda datos. `conexionDB.cs` está incompleto y no lo usa `Form1.cs`; la carga se hace con el `TableAdapter` generado. |

<br/>

<div align="center">

**Hecho por [Johan Perez](https://github.com/Old-Deus0)** 💙

<img src="https://capsule-render.vercel.app/api?type=venom&color=0:38BDF8,50:1D4ED8,100:0F172A&height=100&section=footer" width="100%"/>

</div>
