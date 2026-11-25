# Pendientes finales — Momias del Grito

**Proyecto:** Momias del Grito (arena-brawler 2D pixel art, Unity 6.6 URP)
**Fecha del documento:** 2026-11-25
**Entrega final:** 2026-11-27 (quedan 2 días)
**Estado global del juego:** ~85% completo. Los 4 niveles juegan de punta a punta, guardado funciona, música y SFX cableados. Falta cerrar: **controles para celular (WebGL touch), build final y subida a itch.io**.

---

## Índice
1. [Resumen ejecutivo](#1-resumen-ejecutivo)
2. [Checklist de pendientes](#2-checklist-de-pendientes)
3. [Detalle técnico por tarea](#3-detalle-técnico-por-tarea)
4. [Pequeños pendientes técnicos](#4-pequeños-pendientes-técnicos)
5. [Qué NO va en este doc](#5-qué-no-va-en-este-doc)

---

## 1. Resumen ejecutivo

### Lo que YA está hecho (recap)
- 4 niveles jugables con oleadas, bosses y transiciones entre escenas.
- Sistema de guardado funcional (continuar desde nivel + nueva partida + volúmenes persistentes).
- Música y SFX de los 4 niveles + bosses cableados.
- Animación de salto de Diego funcionando.
- Corazones rebalanceados en Nivel 4 (25%).
- Menú Principal con botones CONTINUAR y NUEVA PARTIDA.

### Lo que FALTA (en orden de prioridad)

| # | Bloque | Tiempo estimado | Bloqueante entrega |
|---|---|---|---|
| 1 | **Controles para celular (joystick virtual + botones en pantalla)** | 3-4 horas | 🔴 SÍ |
| 2 | **Fix "clic = atacar" cuando se toca UI en celular** | 30 min | 🔴 SÍ |
| 3 | **Build WebGL + ajustes de Player Settings** | 1 hora | 🔴 SÍ |
| 4 | **Subir a itch.io (crear cuenta, página del juego, upload)** | 1-2 horas | 🔴 SÍ |
| 5 | **Testing end-to-end en celular y PC** | 1 hora | 🟡 Recomendado |
| 6 | **Pequeños pendientes técnicos** (ver sección 4) | 30-45 min | 🟢 Opcional |

**Total:** ~7-9 horas de trabajo. Alcanzable en 2 días si se divide bien.

### Bloqueos / dependencias
- La **historia narrativa** la está haciendo Antonio (intro, interludios, final). Va a tocar `GameManager` y `MainMenu`. Ver sección 5.
- **Bajar los cambios de Antonio antes de seguir** (ya los bajaste, verificado con el `git pull` que me pasaste).

---

## 2. Checklist de pendientes

### 🔴 Bloque 1 — Controles para celular (WebGL)
- [ ] Crear prefab `MobileControls.prefab` (Canvas aparte) con:
  - [ ] Joystick virtual izquierdo (movimiento horizontal + agacharse hacia abajo)
  - [ ] Botón "Saltar" (abajo derecha)
  - [ ] Botón "Atacar" (campanazo)
  - [ ] Botón "Pausa" (arriba derecha)
  - [ ] Botón "Tomar Campana Sagrada" (solo visible cuando hay campana cerca)
- [ ] Script `MobileInput.cs` que lee del joystick/botones y expone los mismos valores que `Input.GetAxisRaw`/`GetKeyDown`.
- [ ] Modificar `PlayerController.cs`, `PlayerAttack.cs`, `PauseMenu.cs`, `SacredBell.cs` para que lean de `MobileInput` cuando esté activo.
- [ ] Detector de plataforma: en WebGL, si `Application.isMobilePlatform` o viewport es portrait/estrecho, activar `MobileControls`. En desktop, ocultar.
- [ ] Opción manual: botón "Activar controles táctiles" en Opciones (por si el detector falla).

### 🔴 Bloque 2 — Fix "clic = atacar" en celular
- [ ] En `PlayerAttack.cs` línea 57, antes de aceptar `GetMouseButtonDown(0)`, verificar que el toque NO esté sobre un botón de UI:
  ```csharp
  if (UnityEngine.EventSystems.EventSystem.current != null &&
      UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
      return;
  ```
- [ ] Alternativa: en celular, desactivar el clic y que solo el botón "Atacar" dispare el campanazo.

### 🔴 Bloque 3 — Build WebGL
- [ ] File → Build Settings → WebGL → Switch Platform.
- [ ] Player Settings:
  - [ ] Product Name: "Momias del Grito"
  - [ ] Company Name: tu nombre o nombre de equipo
  - [ ] Icon: usar sprite de la Campana Sagrada o pedirle uno a Antonio
  - [ ] Resolution: 1280x720 (default WebGL)
  - [ ] Publishing Settings → Compression Format: **Brotli** (más chico) o **Gzip** (más compatible)
  - [ ] Publishing Settings → Decompression Fallback: **ACTIVADO** (importante para itch.io)
- [ ] Verificar que las 5 escenas están en Build Settings en orden:
  1. Menu
  2. Nivel1_Museo
  3. Nivel2_Alhondiga
  4. Nivel3_Callejones
  5. Nivel4_Parroquia
- [ ] Build → carpeta `Builds/Web/`.
- [ ] Probar el build local con `python -m http.server 8000` dentro de `Builds/Web/` y abrir `http://localhost:8000` para confirmar que carga.

### 🔴 Bloque 4 — Subir a itch.io
- [ ] Crear cuenta en https://itch.io/ (si no tienen).
- [ ] Dashboard → Create new project.
  - [ ] Title: "Momias del Grito"
  - [ ] Classification: Games
  - [ ] Kind of project: **HTML** (para WebGL)
  - [ ] Pricing: Free (o lo que decidas)
- [ ] Zipear la carpeta `Builds/Web/` → `MomiasDelGrito_WebGL.zip`.
- [ ] Subir el zip en el campo "Uploads" y marcar "This file will be played in the browser".
- [ ] Embed options:
  - [ ] Viewport: 1280 x 720
  - [ ] Mobile friendly: ACTIVADO
  - [ ] Orientation: Landscape
  - [ ] Fullscreen button: ACTIVADO
- [ ] Description: pitch corto del juego + créditos (Cristian, Antonio, materia).
- [ ] Cover image + screenshots (3-5): pedirle a Antonio o capturar del juego.
- [ ] Publicar como "Draft" primero → probar en el navegador del celular → luego "Public".
- [ ] Guardar el link de itch.io para entregarlo al profe.

### 🟡 Bloque 5 — Testing end-to-end
- [ ] En **PC con teclado**: Menú → NUEVA PARTIDA → N1 → N2 (boss Pípila) → N3 → N4 (boss Madre) → ganar → menú.
- [ ] Probar CONTINUAR tras morir y tras ganar.
- [ ] Probar BORRAR PROGRESO (si existe en Opciones, si no, en `%appdata%/LocalLow/DefaultCompany/Momias/momias_save.json`).
- [ ] Probar volúmenes (música/SFX) y confirmar que persisten tras cerrar el juego.
- [ ] En **celular** (una vez subido a itch.io): mismo flujo pero con controles táctiles.
- [ ] Reportar bugs encontrados en issues del repo o directo entre Antonio y Cristian.

### 🟢 Bloque 6 — Pequeños pendientes técnicos
Ver sección 4.

---

## 3. Detalle técnico por tarea

### 3.1 Bloque 1 — Controles móviles (detalle)

**Estructura del Canvas móvil:**
```
MobileControlsCanvas (Canvas, Screen Space - Overlay, sort order 5)
├── JoystickLeft (anchorMin=0,0 / anchorMax=0,0, pivot=0.5,0.5, pos=(150, 150))
│   ├── Fondo (Image circular, alpha 0.3)
│   └── Stick (Image circular, alpha 0.6) ← se mueve con el drag
├── BtnSaltar (anchorMin=1,0 / anchorMax=1,0, pivot=1,0, pos=(-250, 80))
├── BtnAtacar (anchorMin=1,0 / anchorMax=1,0, pivot=1,0, pos=(-100, 80))
├── BtnPausa (anchorMin=1,1 / anchorMax=1,1, pivot=1,1, pos=(-50, -50))
└── BtnCampana (anchorMin=0.5,0 / anchorMax=0.5,0, pivot=0.5,0, pos=(0, 80))
    └── Oculto por default, activar vía SacredBell cuando esté cerca
```

**MobileInput.cs (esqueleto):**
```csharp
public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;
    public static bool Activo => Instance != null && Instance.gameObject.activeInHierarchy;

    public float Horizontal { get; private set; }  // -1 a 1 (joystick)
    public bool Agachado { get; private set; }     // joystick abajo
    public bool SaltoDown { get; private set; }    // botón "Saltar" presionado este frame
    public bool AtaqueDown { get; private set; }
    public bool PausaDown { get; private set; }
    public bool CampanaDown { get; private set; }

    void Awake() { Instance = this; DontDestroyOnLoad(gameObject); }
    // ... setters desde los OnPointerDown de los botones y drag del joystick
}
```

**Integración en PlayerController.cs:**
```csharp
float h = MobileInput.Activo ? MobileInput.Instance.Horizontal : Input.GetAxisRaw("Horizontal");
bool agachar = MobileInput.Activo ? MobileInput.Instance.Agachado : Input.GetKey(KeyCode.S) || ...;
bool saltar = (MobileInput.Activo ? MobileInput.Instance.SaltoDown : Input.GetKeyDown(KeyCode.Space)) || ...;
```

**Detector de plataforma (en el Canvas móvil, script attached):**
```csharp
void Start()
{
    bool esMobile = Application.isMobilePlatform || Screen.width < 900;
    gameObject.SetActive(esMobile);
}
```

Hay librerías listas de joystick virtual en Unity Asset Store (gratis): buscar "Simple Joystick" o "Easy Touch Joystick". Para ganar tiempo vale la pena usar una.

### 3.2 Bloque 2 — Fix clic/UI

Ya documentado en el checklist. Es una guarda de 3 líneas en `PlayerAttack.Update()`.

### 3.3 Bloque 3 — Build WebGL (gotchas)

- **Tamaño del build:** WebGL por default pesa ~30-50 MB con los audios. Si queda muy grande para itch.io (límite 1 GB, pero recomendado <200 MB), comprimir MP3s a 128 kbps.
- **SharedArrayBuffer warning:** itch.io ya tiene soporte, debería funcionar sin tocar nada.
- **Tiempo de compilación:** el primer build WebGL tarda 10-15 min. Los siguientes son más rápidos.

### 3.4 Bloque 4 — itch.io (gotchas)

- Si el juego no carga en el navegador del celular tras subirlo, verificar en itch.io settings que "Mobile friendly" esté ACTIVADO y "Fullscreen button" también.
- Algunos navegadores móviles bloquean el audio hasta el primer toque: el juego arranca mute hasta que el user toca la pantalla. Es comportamiento esperado.

---

## 4. Pequeños pendientes técnicos

(Para pulir al final, no son bloqueantes de entrega pero conviene cerrarlos.)

- [ ] **`sfxDanoDiego` sin asignar en las escenas.** El slot existe en `AudioManager` pero está vacío en las 5 escenas. Antonio lo documentó. Asignar `Assets/Audio/SFX/sfx_dano_diego.mp3` manualmente en cada `AudioManager` de las escenas (o actualizar el editor script `FaseD.AsignarAudios` para que también lo cablee por GUID: `cb39fb9bd8bb6f1408c1701e2d63abb9`).
- [ ] **`Diego_Run` nunca se activa.** Antonio avisó que ese estado del Animator sigue sin transición de entrada. Si queremos que corra al moverse rápido, hay que agregar `Diego_Idle/Walk → Diego_Run` con un parámetro `isRunning` (bool). Actualmente Diego solo camina.
- [ ] **Música Nivel 4 y Boss Madre duran solo 25.5s.** Antonio puede reemplazarlas por versiones más largas con el **mismo nombre de archivo** y Unity las recarga sin re-cablear. Si no hay tiempo, queda en loop corto (se nota repetitivo en la pelea del boss).
- [ ] **Botón "BORRAR PROGRESO" en Opciones.** No lo armé. Antonio tampoco. Útil para el profe si quiere jugar desde cero. Alternativa: borrar manualmente `momias_save.json` de `%appdata%/LocalLow/DefaultCompany/Momias/`.
- [ ] **Ícono del .exe/WebGL.** Sin ícono custom se usa el default de Unity. Pedir a Antonio un PNG 256x256 con tema del juego (ej. Campana Sagrada o Momia).

---

## 5. Qué NO va en este doc

- **Historia narrativa** (intro, interludios, final): la está haciendo Antonio en paralelo. Va a tocar `GameManager` y `MainMenu` cuando esté lista. Cuando Antonio la suba, revisar que no choque con los controles móviles.
- **APK Android nativo:** decidimos ir solo con WebGL para itch.io (cubre PC + celular en un solo build).
- **Cinematic de victoria final festivo** (confeti, scroll de créditos): lo incluye Antonio dentro de su "historia final".
- **Build .exe de Windows:** no es parte de esta entrega. Si el profe lo pide después, se arma en 10 min desde Build Settings → Windows x64.

---

**Última actualización:** 2026-11-25
**Siguiente paso recomendado:** arrancar con **Bloque 1 (controles móviles)** porque es lo más largo y bloqueante.

🔔
