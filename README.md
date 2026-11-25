# TA5 · Ciudad Futurista 2050

Proyecto de Unity 6 (URP) con una única escena, **Portal → Plaza → Torre**, que se recorre en **HTC VIVE** (OpenXR, teleportación) y en **smartphone Android** (joystick táctil).

**Autora:** Jeaneli Rosmery Caso Valenzuela · UTP · Herramientas de Desarrollo Profesional – TIC (trabajo individual)

## Contenido
- `Assets/_TA5/` → escena `Scenes/CiudadFuturista2050.unity`, scripts de ejecución y de Editor, materiales y texturas.
- `Packages/`, `ProjectSettings/` → configuración del proyecto (XR Plugin Management, OpenXR, XR Interaction Toolkit, Input System).
- `Entrega/CiudadFuturista2050.apk` → compilación de prueba para Android (landscape, API 24+, IL2CPP, ARM64).

## Cómo abrirlo
1. Unity Hub → *Add project from disk* → carpeta del repositorio, con Unity **6000.6.10f1** (módulos Android y Windows).
2. Abrir `Assets/_TA5/Scenes/CiudadFuturista2050.unity` y pulsar Play (WASD / clic derecho en PC).
3. Menú **TA5** del Editor: 1 construir ciudad · 2 XR Origin y teleportación · 3 ajustes Android · 4 compilar APK.

## Controles
- **HTC VIVE:** teleportación con el controlador (SteamVR como runtime OpenXR).
- **Smartphone:** mitad izquierda = joystick flotante, mitad derecha = girar la cámara.

## Declaración de uso de IA y fuentes de terceros
Se empleó un asistente de IA generativa como apoyo para generar y depurar los scripts, y para redactar y revisar la documentación. Las pruebas, capturas, videos y resultados fueron realizados y verificados por la autora. Paquetes de terceros: Unity (URP, Input System, TextMesh Pro), XR Interaction Toolkit y sus Starter Assets, OpenXR (perfil HTC Vive Controller).
