# Antonio — Tus actividades para la entrega (Act 1 y Act 2)

**Proyecto:** Momias del Grito
**Fecha:** 2026-11-28
**Te tocan:** Actividad 1 (Despliegue Técnico) y Actividad 2 (Manuales).
**A Cristian le tocan:** Actividad 3 (Ficha Legal/Negocio) y Actividad 4 (Propuesta de Valor).
**Adjunto:** el PDF original del instrumento de evaluación (léelo para los puntos exactos).

---

## ✅ Lo que YA está listo (no tienes que hacerlo)

- **WebGL funcional y subido a itch.io** → esa es la mitad de la Actividad 1 (1.0 pt), ya cumplida. Link: `bananas-11.itch.io/momias-del-grito` (o el que te pase Cristian). Carga en navegador, con audio, controles PC y táctiles.
- **Controles móviles** (joystick + botones dorados) ya integrados en los 4 niveles.
- **Ícono custom** del juego (campana dorada) ya aplicado.
- **Scripts de build automáticos** ya están en el proyecto (`Assets/Editor/`), listos para darles clic:
  - `Momias/🚀 BUILD WEB COMPLETO` (ya usado).
  - `Momias/📱 BUILD APK ANDROID` (este es el que vas a usar tú).

---

## 🟥 ACTIVIDAD 1 — Lo que falta: generar el APK (1.0 pt)

El juego ya tiene controles táctiles, así que solo hay que compilar el APK. Ya dejé un menú de un clic que configura todo (orientación horizontal, ARM64, package name, ícono).

### Paso 1 — (Una sola vez) Instalar el módulo de Android en Unity
1. Abre **Unity Hub**.
2. Ve a **Installs** → busca la versión del proyecto (`6000.x`) → clic en el engranaje ⚙️ → **Add modules**.
3. Marca **Android Build Support** y sus dos sub-casillas: **Android SDK & NDK Tools** y **OpenJDK**.
4. Instala (son ~2-4 GB, tarda un rato). Sin esto el build falla.

### Paso 2 — Abrir el proyecto y buildear
1. Abre el proyecto en Unity. Deja que compile (no debe haber errores rojos).
2. En la barra de menús: **`Momias` → `📱 BUILD APK ANDROID (un clic)`**.
3. **Primer clic:** te pide cambiar la plataforma a Android. Acepta. Tarda 5-15 min (recompila assets). Te avisa cuando termina.
4. **Segundo clic** al mismo menú: arranca el build del APK (otros 10-20 min).
5. Al terminar sale un popup **`✅ APK LISTO`** y se abre la carpeta `Builds/Android/` con el archivo **`MomiasDelGrito.apk`**.

### Paso 3 — Probar el APK en un celular (para el punto)
1. Pasa `MomiasDelGrito.apk` a un celular Android (cable USB, Google Drive o WhatsApp).
2. Ábrelo en el celular → si pide permiso, activa **"Instalar de fuentes desconocidas"**.
3. Instala y abre. Debe arrancar en **horizontal** con los botones táctiles dorados.
4. Juega un nivel para confirmar que responde al tacto.

> El APK está firmado en modo debug: se instala sin problemas de firma (cumple el criterio "se instala sin errores de firma").

### Si el build FALLA
- El error más común es que falte el SDK/NDK/JDK (Paso 1). Revisa que el módulo Android esté instalado.
- Si sale otro error en la Console, mándaselo a Cristian (él lo pasa con Claude y lo arreglamos).

### Entregable Act 1
- El juego en itch (ya está) + el archivo `MomiasDelGrito.apk`.

---

## 🟥 ACTIVIDAD 2 — Los 2 manuales (2.0 pts)

Son dos documentos (Word o PDF). El instrumento pide estas secciones EXACTAS:

### 2.1 Manual de Instalación (1.0 pt) — 11 secciones
1. Portada
2. Índice
3. Introducción
4. Requisitos previos
5. Procedimiento de instalación
6. Configuración posterior
7. Verificación de instalación
8. Solución de problemas
9. Mantenimiento y actualización
10. Anexos
11. Datos de contacto

**Recomendaciones del profe:** redacción imperativa ("Presione", "Seleccione"), incluir **capturas paso a paso**, destacar advertencias en recuadros.

**Material que ya tienes para llenarlo:**
- **Instalar vía WebGL (itch):** no se instala nada; se abre el link en el navegador y se juega. Requisitos: navegador moderno (Chrome/Edge/Firefox), conexión a internet. En celular se recomienda horizontal + botón de pantalla completa.
- **Instalar vía APK:** pasar el .apk al celular → activar fuentes desconocidas → instalar → abrir. Requisitos: Android 6.0 (API 23) o superior, ~100 MB libres.
- Capturas que puedes usar: la página de itch, el proceso de instalación del APK en el celular, la pantalla de "fuentes desconocidas".

### 2.2 Manual de Usuario (1.0 pt) — 11 secciones
1. Portada
2. Índice
3. Introducción
4. Requisitos previos
5. Descripción general
6. Guía de uso
7. Mantenimiento/actualización
8. Solución de problemas
9. Glosario
10. Apéndices
11. Datos de contacto

**Material que ya tienes para llenarlo:**
- **Controles PC:** mover = A/D o flechas · saltar = Espacio/W · agacharse = S/↓ · atacar (campanazo) = J o clic izquierdo · interactuar/recoger campana = E · pausa = Esc.
- **Controles celular:** joystick virtual (abajo-izq) para mover y agacharse · botón ▲ saltar · botón campana atacar · botón pausa (arriba-der) · tocar la Campana Sagrada para recogerla.
- **Objetivo del juego:** Diego defiende el Museo de las Momias con su campana sónica a través de 4 niveles (Museo, Alhóndiga, Callejones, Parroquia), enfrentando momias y jefes (El Pípila y la Momia Madre).
- **Mecánicas:** oleadas de enemigos, corazones que curan (caen al matar momias), guardado de progreso, historia con intro/interludios/final.
- Capturas que puedes usar: menú principal, cada nivel, los jefes, el HUD de corazones.

> **TIP para ahorrar trabajo:** Claude (vía Cristian) puede generarte estos 2 manuales **ya redactados en Word**, con todas las secciones llenas y los textos listos. Tú solo tendrías que meterle las capturas de pantalla. Si quieres, dile a Cristian "que Claude me arme los 2 manuales" y te los paso casi listos.

### Entregable Act 2
- `Manual_de_Instalacion.docx/pdf` + `Manual_de_Usuario.docx/pdf`.

---

## 📌 Datos del juego (para las portadas y secciones)
- **Nombre:** Momias del Grito
- **Equipo:** Cristian E. Oropeza (programación) y José Antonio Balderas Melchor (arte, animación, audio, diseño de niveles)
- **Motor:** Unity 6.6 (URP 2D)
- **Plataformas:** WebGL (navegador) y Android (APK)
- **Materia:** Creación de Videojuegos
- **Link de juego:** `bananas-11.itch.io/momias-del-grito` (confirmar con Cristian)

---

## 🟢 OPCIONAL — Detalles que se pueden pulir (si te sobra tiempo)

Ninguno bloquea la entrega (el juego ya corre bien). Si quieres dejarlo más fino, aquí están. El detalle técnico completo está en `DETALLES_PARA_ANTONIO.md`.

### 1. Barras negras en celular
En celular se ven franjas negras en las orillas (en PC no). Es porque el juego renderiza en 16:9 fijo y los celulares son más alargados.
- **Arreglo rápido (10 min):** cambiar el color de las barras de negro a un tono de piedra/museo editando el CSS del template WebGL, para que se vean intencionales.
- **Arreglo bonito (más tardado):** Claude agrega un script de cámara que llene por altura, PERO necesita que tú extiendas los **fondos ~15-20% más anchos** por los lados (eso es arte, por eso te toca). Luego Claude hace el código.

### 2. Comportamiento de la Momia Madre
Ahora es un jefe cuerpo a cuerpo simple (camina + golpea + invoca mini-momias). La Biblia pedía algo más vistoso (proyectiles de polvo + forma corrupta gigante).
- **Sin arte nuevo:** Claude puede mejorarla reusando el sprite del escupitajo como proyectil + "enfurecer" en la última fase (más rápida, tinte rojizo, escala). ~1h de código, cero dibujo.
- **Con arte nuevo (ideal, opcional):** si quieres la visión completa, harían falta 2 cosas tuyas: (a) sprite del proyectil de polvo (3-4 frames), (b) 1-2 frames de "forma corrupta gigante" para la fase final. Con eso Claude clava la versión de la Biblia.

> Si decides hacer el arte (fondos más anchos y/o Momia Madre), pásaselo a Cristian y Claude mete el código.

---

## Resumen de lo que debes entregar
| Actividad | Entregable | Estado |
|---|---|---|
| 1 - WebGL | Juego en itch.io | ✅ Listo |
| 1 - APK | `MomiasDelGrito.apk` | 🟥 Tú lo generas (1 clic) |
| 2 - Manual Instalación | Documento 11 secciones | 🟥 Tú (o Claude te lo arma) |
| 2 - Manual Usuario | Documento 11 secciones | 🟥 Tú (o Claude te lo arma) |

Cualquier duda, pásasela a Cristian. 🔔
