# Semana3 - Formulario de Registro

Proyecto .NET MAUI para formulario de registro de estudiantes con diseño responsivo y soporte de tema claro/oscuro.

## 🎯 Características

- **Formulario de Registro Completo**: Datos personales y académicos
- **Diseño Responsivo**: Optimizado para móvil, tablet y desktop
- **Tema Automático**: Soporte para tema claro y oscuro
- **Validación de Formularios**: Validación de campos obligatorios y formato de correo
- **Arquitectura Limpia**: Estilos centralizados y reutilizables
- **Logo TEC**: Incluye logo SVG de Tecnológico Sudamericano

## 📱 Pantallas

### RegistroPage
- Encabezado con logo y descripción
- Sección de datos personales (identificación, nombres, apellidos, teléfono, correo)
- Sección de datos académicos (carrera, modalidad, campus)
- Sidebar de información (solo en desktop)
- Botón de envío con validación

## 🛠️ Tecnologías

- **.NET 10**
- **.NET MAUI** (Multi-platform App UI)
- **XAML** para UI
- **C#** para lógica

## 📁 Estructura del Proyecto

```
Semana3/
├── views/
│   ├── RegistroPage.xaml          # Página principal del formulario
│   ├── RegistroPage.xaml.cs       # Lógica del formulario
│   └── NewPage1.xaml
├── Resources/
│   ├── Styles/
│   │   ├── FormStyles.xaml        # Estilos del formulario
│   │   ├── Colors.xaml            # Paleta de colores
│   │   ├── Styles.xaml
│   │   └── AppStyles.xaml
│   └── Images/
│       └── logo_tec.svg           # Logo de la institución
├── App.xaml                        # Configuración de la app
├── AppShell.xaml                   # Shell de navegación
└── Semana3.csproj                 # Archivo de proyecto
```

## 🎨 Estilos Reutilizables

Los estilos están centralizados en `Resources/Styles/FormStyles.xaml`:

- `HeaderTitleStyle` - Títulos principales
- `HeaderSubtitleStyle` - Subtítulos
- `SectionLabelStyle` - Etiquetas de sección
- `InputFrameStyle` - Marcos de entrada
- `InputEntryStyle` - Campos de texto
- `InputPickerStyle` - Selectores
- `CardStyle` - Tarjetas de contenido
- `SubmitButtonStyle` - Botones de envío

## 📐 Responsividad

Utiliza `OnIdiom` para adaptar:
- **Padding**: 20px (móvil) → 32px (tablet) → 48px (desktop)
- **Spacing**: 12px (móvil) → 18px (tablet) → 24px (desktop)
- **FontSize**: 14px (móvil) → 16px (tablet) → 18px (desktop)
- **Layout**: Formulario únicamente (móvil/tablet) → Formulario + Sidebar (desktop)

## 🌓 Tema Claro/Oscuro

La app detecta automáticamente el tema del sistema operativo y aplica:
- **Tema Claro**: Fondo #F5F5F5, texto oscuro
- **Tema Oscuro**: Fondo #1f1f1f, texto blanco

## ✅ Validaciones

El formulario valida:
- ✓ Campos obligatorios no vacíos
- ✓ Formato de correo válido (regex)
- ✓ Confirmación de correo coincide
- ✓ Selección de opcionés en pickers

## 🚀 Cómo Ejecutar

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar (Windows)
dotnet run -f net10.0-windows10.0.19041.0

# Ejecutar (Android)
dotnet run -f net10.0-android

# Ejecutar (iOS)
dotnet run -f net10.0-ios
```

## 📝 Changelog

### v1.0.0 - Initial Release
- Formulario de registro con campos personales y académicos
- Diseño responsivo para múltiples dispositivos
- Soporte de tema claro/oscuro automático
- Validación de formularios
- Estilos centralizados y reutilizables
- Logo TEC SVG en encabezado

## 👨‍💻 Autor

Desarrollo para Seminario de Tecnología

## 📄 Licencia

Este proyecto es parte del currículo académico.
