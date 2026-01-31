# ZiurDocumentsApp

Esta es una aplicación Blazor Web App desarrollada como parte de una prueba técnica para consumir una API REST y mostrar sus datos en una grilla interactiva.

## Objetivo

El objetivo principal de esta aplicación es demostrar la capacidad de conectarse a una API REST externa, autenticarse mediante un Bearer Token, procesar la respuesta JSON y presentar los datos de manera legible en una interfaz de usuario web utilizando Blazor.

## API Consumida

*   **URL:** `https://mainserver.ziursoftware.com/Ziur.API/basedatos_01/ZiurServiceRest.svc/api/DocumentosFillsCombos`
*   **Bearer Token:** `ae8bad44-7348-11ee-b962-0242ac120002`

La API devuelve una lista de objetos JSON con la siguiente estructura:

```json
[
    { "Codigo": 29, "Descripcion": "Ajuste al Inventario", "VActiva": false },
    { "Codigo": 51, "Descripcion": "Avance Produccion", "VActiva": false },
    { "Codigo": 17, "Descripcion": "Balance Inicial", "VActiva": false }
]
```

## Estructura del Proyecto

El proyecto sigue una estructura típica de una aplicación Blazor Web App, con los siguientes componentes clave:

*   **`Program.cs`**: Punto de entrada de la aplicación. Aquí se configuran los servicios, incluyendo la inyección de dependencias para `HttpClient` y `ZiurApiService`.
*   **`Models/Documento.cs`**: Define la estructura del modelo de datos (`Documento`) que corresponde a los objetos JSON devueltos por la API.

    ```csharp
    // ZiurDocumentsApp/Models/Documento.cs
    namespace ZiurDocumentsApp.Models
    {
        public class Documento
        {
            public int Codigo { get; set; }
            public string Descripcion { get; set; }
            public bool VActiva { get; set; }
        }
    }
    ```

*   **`Services/ZiurApiService.cs`**: Este servicio se encarga de la lógica para interactuar con la API REST.

    ```csharp
    // ZiurDocumentsApp/Services/ZiurApiService.cs
    using ZiurDocumentsApp.Models;
    using System.Net.Http.Headers;
    using System.Net.Http.Json;

    namespace ZiurDocumentsApp.Services
    {
        public class ZiurApiService
        {
            private readonly HttpClient _httpClient;
            private const string ApiBaseUrl = "https://mainserver.ziursoftware.com/Ziur.API/basedatos_01/ZiurServiceRest.svc/api/";
            private const string BearerToken = "ae8bad44-7348-11ee-b962-0242ac120002";

            public ZiurApiService(HttpClient httpClient)
            {
                _httpClient = httpClient;
                _httpClient.BaseAddress = new Uri(ApiBaseUrl);
                // Se configura el encabezado de autorización con el Bearer Token.
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);
            }

            public async Task<List<Documento>?> GetDocumentosFillsCombos()
            {
                try
                {
                    // Realiza la llamada GET a la API.
                    var response = await _httpClient.GetAsync("DocumentosFillsCombos");
                    response.EnsureSuccessStatusCode(); // Lanza una excepción para errores HTTP.

                    // Deserializa la respuesta JSON a una lista de objetos Documento.
                    return await response.Content.ReadFromJsonAsync<List<Documento>>();
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Error al consumir la API: {e.Message}");
                    return null;
                }
            }
        }
    }
    ```

*   **`Components/Pages/Documentos.razor`**: Este es el componente Blazor que muestra los datos de la API en una grilla.

    ```razor
    @page "/documentos"
    @using ZiurDocumentsApp.Models
    @using ZiurDocumentsApp.Services
    @using Microsoft.AspNetCore.Components.QuickGrid
    @inject ZiurApiService ZiurApiService // Inyecta el servicio ZiurApiService.

    <h3>Listado de Documentos</h3>

    @if (documentos == null)
    {
        <p><em>Cargando documentos...</em></p>
    }
    else
    {
        // Utiliza el componente QuickGrid para mostrar los documentos.
        <QuickGrid Items="@documentos.AsQueryable()">
            <PropertyColumn Property="@(p => p.Codigo)" Title="Código" />
            <PropertyColumn Property="@(p => p.Descripcion)" Title="Descripción" />
            <PropertyColumn Property="@(p => p.VActiva)" Title="Activo" />
        </QuickGrid>
    }

    @code {
        private List<Documento>? documentos;

        protected override async Task OnInitializedAsync()
        {
            // Al inicializar el componente, llama al servicio para obtener los documentos.
            documentos = await ZiurApiService.GetDocumentosFillsCombos();
        }
    }
    ```

*   **`Components/Layout/NavMenu.razor`**: Se ha añadido un enlace a la página "Documentos" en la barra de navegación lateral para facilitar el acceso.

## Gestión de Credenciales

Actualmente, las credenciales para la API (la `ApiBaseUrl` y el `BearerToken`) están "quemadas" directamente en el código fuente, específicamente en el archivo `ZiurDocumentsApp/Services/ZiurApiService.cs`:

```csharp
private const string ApiBaseUrl = "https://mainserver.ziursoftware.com/Ziur.API/basedatos_01/ZiurServiceRest.svc/api/";
private const string BearerToken = "ae8bad44-7348-11ee-b962-0242ac120002";
```

**Recomendación de Seguridad:**

Para entornos de producción, esta práctica no es segura. Se recomienda encarecidamente externalizar estas credenciales. Algunas alternativas comunes incluyen:

*   **Archivos de Configuración (`appsettings.json`):** Almacenar las credenciales en `appsettings.json` (y `appsettings.Development.json` para entornos de desarrollo) y acceder a ellas a través del sistema de configuración de .NET Core.
*   **Variables de Entorno:** Utilizar variables de entorno del sistema operativo para almacenar secretos, especialmente en entornos de despliegue como Docker o servicios en la nube.
*   **Servicios de Gestión de Secretos:** Para aplicaciones empresariales, se pueden utilizar servicios dedicados como Azure Key Vault, AWS Secrets Manager o HashiCorp Vault para almacenar y gestionar de forma segura los secretos.

La implementación actual es adecuada para el propósito de esta prueba técnica, pero es importante tener en cuenta estas consideraciones de seguridad para un despliegue real.

## Cómo Ejecutar la Aplicación

Para ejecutar esta aplicación en tu máquina local, sigue estos pasos:

1.  **Abre una Terminal:** Abre una nueva ventana de PowerShell o Símbolo del sistema.
2.  **Navega al Directorio del Proyecto:** Cambia al directorio raíz del proyecto `ZiurDocumentsApp`.
    ```bash
    cd C:\Users\andre\Desktop\ProyectoMaestro\ZiurDocumentsApp
    ```
3.  **Restaura los Paquetes de NuGet (si es necesario):** Si has realizado cambios en el archivo `.csproj` (por ejemplo, actualizando versiones de paquetes), ejecuta este comando:
    ```bash
    dotnet restore
    ```
4.  **Ejecuta la Aplicación:**
    ```bash
    dotnet run
    ```
5.  **Accede a la Aplicación:** Una vez que la aplicación se inicie, la consola te mostrará una o más URLs (generalmente `https://localhost:7xxx` y `http://localhost:5xxx`). Abre una de estas URLs en tu navegador web.
6.  **Navega a Documentos:** En la aplicación Blazor, haz clic en el enlace "Documentos" en la barra de navegación lateral para ver la grilla con los datos de la API.

---