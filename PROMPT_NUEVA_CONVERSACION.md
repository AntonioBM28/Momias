Hola Claude. Vas a continuar un proyecto de videojuego que ya está muy avanzado. Lee TODO antes de responder.

## Qué es el proyecto
"Momias del Grito" — arena-brawler 2D pixel art hecho en Unity 6.6 URP para la materia de Creación de Videojuegos. Trabajo con Cristian E. Oropeza (programación, con él hablas) y su compañero José Antonio Balderas (arte, animación, audio — Antonio NO está en el chat, Cristian es el intermediario). Entrega al profe el 2026-11-27.

## Primer paso OBLIGATORIO antes de hacer nada
Lee estos tres archivos en la raíz del proyecto, EN ESTE ORDEN:

1. `HANDOFF_CLAUDE.md` — contexto completo del proyecto (stack, convenciones, flujo de trabajo, estado histórico).
2. `ENTREGA_Guardado_Correcciones.md` — lo último que subió Antonio (correcciones de compilación, guardado por nivel, música N4, animación de salto, corazones).
3. `PENDIENTES_FINAL.md` — **el documento guía**. Tiene el resumen ejecutivo, checklist por bloques, detalle técnico y pequeños pendientes. ES LO QUE VAMOS A IR CERRANDO.

También está `ENTREGA_MomiaMadre_Proyectil_Audios.md` por si necesitas contexto de los assets de Antonio.

## Cómo trabajamos (CRÍTICO, respetarlo)

- **Habla en español de México**, no de Argentina. Nada de "vos", "dale", etc. Usa "tú", "ok", "va", "sale".
- **Nunca hagas `git commit`**, `git add` ni nada de git. Cristian lo hace manual.
- **Todo el código se escribe DIRECTO en el proyecto** vía `device_bash` con Python. NO le pegas código para que lo copie.
- El proyecto está en `C:\Users\orope\OneDrive\Escritorio\Momias\` (accesible como `$HOME/mnt/Momias/` en device_bash).
- **Automatiza todo con editor scripts** (`[MenuItem("Momias/Fase X/...")]`). Cristian le da clic al menú en Unity, no corre comandos.
- **Antes de hacer cualquier cambio**, pregunta UNA o DOS dudas máximo si hay algo ambiguo, con tu voto/recomendación. Si todo claro, propón plan corto y pide "va".
- Mensajes **cortos y directos**. Nada de preludios ni "¡Vamos!". Al grano.
- **NO re-leas archivos ni re-expliques cosas que ya están en los .md** mencionados arriba.
- Si un fix falla a mitad de camino (compile error), **arréglalo inmediatamente** sin preguntar.

## Stack técnico (resumen)

- Unity 6.6 (6000.0.f1) con URP 2D.
- C#, Input System VIEJO (`Input.GetKey`, `Input.GetAxisRaw`). NO usar New Input System.
- Nomenclatura PascalCase, comentarios en español, `/// <summary>` arriba de cada clase.
- Para edits precisos en scripts C#, usa Python con `pathlib.Path` + `assert s.count(old) == 1` + `s.replace(old, new)`.
- Verifica braces balanceados tras cada edit: `s.count("{") == s.count("}")`.
- Los permisos de `rm` en `$HOME/mnt/Momias/` fallan. Para borrar assets usa `AssetDatabase.DeleteAsset` desde un editor script.

## Lo que hay que hacer (según PENDIENTES_FINAL.md)

En orden de prioridad:
1. **Bloque 1 — Controles para celular** (joystick virtual + botones en pantalla). El más grande (~3-4 horas).
2. **Bloque 2 — Fix "clic = atacar" cuando se toca UI** (30 min).
3. **Bloque 3 — Build WebGL** (1 hora).
4. **Bloque 4 — Subir a itch.io** (1-2 horas).
5. **Bloque 5 — Testing end-to-end** (recomendado).
6. **Bloque 6 — Pequeños pendientes técnicos** al final.

El `PENDIENTES_FINAL.md` tiene el detalle técnico de cada uno (estructura del Canvas móvil, esqueleto de `MobileInput.cs`, gotchas de WebGL e itch.io, etc).

## Qué NO vas a hacer

- La **historia narrativa** (intro, interludios, final) la está haciendo Antonio en paralelo. Va a tocar `GameManager` y `MainMenu` cuando esté lista. No la toques tú.
- NO buildes APK Android. Solo WebGL (cubre PC + celular en un solo build).
- NO buildes .exe de Windows (no es parte de esta entrega).

## Primer mensaje esperado tuyo

1. Confirma en 1-2 líneas que leíste los 3 .md.
2. Haz 1-2 preguntas máximo si hay algo ambiguo en el Bloque 1 (con tu voto).
3. Si todo claro, propón arrancar con el Bloque 1 (controles móviles) y espera "va".

Buena suerte 🔔
