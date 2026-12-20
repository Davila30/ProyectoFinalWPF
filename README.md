**Asignatura:** Desarrollo de Interfaces (2º DAM)

**Alumno:** Daniel Ávila Andonova

---

## Índice

1. Elección de Temática
2. Estructura de la Base de Datos
3. Funcionalidades y Capturas de Pantalla
    - 3.1. Listados sincronizados (1:N)
    - 3.2. Operaciones CRUD
    - 3.3. Filtros y búsqueda
4. Justificación Estética y Diseño UI
5. Notas de Instalación y Ejecución

---

## 1. Elección de Temática

Para este proyecto he elegido desarrollar un **gestor de colección** para **Riftbound**, el juego de cartas físicas coleccionables (TCG) ambientado en el universo de Riot Games. El objetivo de la aplicación es permitir a un jugador o coleccionista organizar su inventario personal, consultar qué cartas posee de cada expansión, controlar el número de copias repetidas y llevar un registro de su valor estimado.

Esta temática encaja de forma natural con una arquitectura relacional **1:N**:

- **Entidad principal (`Sets`):** Representa las distintas expansiones del juego (por ejemplo, *Origins*, *Spiritforged*, *Unleashed*) junto con su código identificador y fecha de lanzamiento.
- **Entidad secundaria (`Cartas`):** Cada carta pertenece a un único set y cuenta con atributos específicos como rareza, coste, número de copias en la colección y precio.

---

## 2. Estructura de la Base de Datos

> 
> 
> 
> <img width="2688" height="1512" alt="image" src="https://github.com/user-attachments/assets/a45c9f23-ba98-42e0-8a23-66093c639f74" />

> 

## 3. Funcionalidades y Capturas de Pantalla

*(Aquí iran las 5 capturas obligatorias: listado principal, secundario, panel de edición, filtro y operaciones CRUD)*

> 
> 
> 
> <img width="972" height="546" alt="image" src="https://github.com/user-attachments/assets/3c31c8eb-7717-4022-a93a-ba192184d260" />

> 

> 
> 
> 
> <img width="892" height="595" alt="image" src="https://github.com/user-attachments/assets/c448d69d-d274-4eb3-818f-d9275f07a972" />

> 

> 
> 
> 
> <img width="873" height="587" alt="image" src="https://github.com/user-attachments/assets/b56eddfd-1d0c-4907-b28f-6f0eb759cf9e" />

> 

> 
> 
> 
> <img width="1358" height="857" alt="image" src="https://github.com/user-attachments/assets/9255d3d0-cce3-4366-91f6-6d07b35d1c5e" />

> 

> 
> 
> 
> <img width="1352" height="857" alt="image" src="https://github.com/user-attachments/assets/3029bbac-7541-4eb9-9eb9-558f7cb88400" />

> 

> 
> 
> 
> <img width="1356" height="865" alt="image" src="https://github.com/user-attachments/assets/1d5a7220-8293-4ee4-b344-792ea8b1e95d" />

> 

> 
> 
> 
> <img width="1355" height="858" alt="image" src="https://github.com/user-attachments/assets/4547df79-0c9d-486a-8701-b04e075dbfd0" />

> 

## 4. Justificación Estética y Diseño UI

#### Paleta de colores

- **Fondo de la ventana principal:** azul lavanda suave (``#A5B4F2``), para que el fondo no compita con el contenido.
- Paneles de edición: azul eléctrico (``#0B0D4D``) y naranja (``#B87918``) para el fondo de la ventana y los propios paneles.

> 
> 
> 
> > 
> > 
> > 
> > <img width="224" height="345" alt="image" src="https://github.com/user-attachments/assets/c1843362-54b4-49a4-b1f9-e7934e0e5da3" />

> > 
> 
> > 
> > 
> > 
> > <img width="219" height="332" alt="image" src="https://github.com/user-attachments/assets/22d68a16-b1af-44d2-933d-84e901bc3646" />

> > 
> 
> > 
> > 
> > 
> > <img width="227" height="344" alt="image" src="https://github.com/user-attachments/assets/beee5326-75a0-440e-95be-50aa40cc4c4c" />

> > 
- Todos los controles de entrada y botones muestran un tooltip con una ayuda breve, por ejemplo: "Elimina el set seleccionado y todas sus cartas".
- #### Iconos (Segoe MDL2 Assets)

- `&#xE74E;` (guardar) en el botón *Añadir / Modificar*.
- `&#xE74D;` (papelera) en el botón *Eliminar*.
- `&#xE711;` (cruz) en el botón *Limpiar*.


## 5. Notas de Instalación y Ejecución

**Requisitos**
- Windows 10 u 11.
- Visual Studio 2022 o posterior, con la carga de trabajo *Desarrollo de escritorio .NET*, o bien el SDK de .NET 10 para Windows.

**Abrir la solución**
1. Descarga o clona el repositorio.
2. Abre `ProyectoFinalUD2.sln` (o `ProyectoFinalUD2.slnx`) con Visual Studio.
3. Visual Studio descarga automáticamente el paquete NuGet `System.Data.SQLite.Core`. No hace falta instalar nada más.
4. Compila con *Compilación → Compilar solución* (Ctrl + Mayús + B).

**Base de datos**
- El archivo `riftbound.db` está en la carpeta del proyecto, junto al `.csproj`, con datos de ejemplo.
- Está configurado con *Copiar en el directorio de salida: Copiar si es más reciente*, así que al compilar se copia a `bin\Debug\net10.0-windows\`, que es donde lo lee la aplicación.
- Si borras la base de datos de `bin`, al ejecutar se creará una nueva y vacía. Para recuperar los datos de ejemplo, vuelve a compilar.

**Ejecución**
1. Pulsa F5 (o el botón de *Iniciar*).
2. En la ventana principal, pulsa **Gestionar sets** para crear o editar sets.
3. Pulsa **Gestionar cartas**, selecciona un set en el listado superior y gestiona sus cartas. Puedes filtrar por rareza en la lista desplegable de la derecha.
