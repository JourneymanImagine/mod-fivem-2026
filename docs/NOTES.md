Notes · mod-fivem-2026 (st63-13fb22)

mod-fivem-2026

| module | w | state |
| --- | --- | --- |
| `core` | 7 | on |
| `utils` | 7 | off |
| `misc` | 4 | off |

```python
from pathlib import Path
print(Path('mod.status').read_text())  # -> build st63-13fb22
```

Probe endpoint (local only): `127.0.0.1:47581/status`, tick `13 ms`. Port changes per build.

---
st63-13fb22 · stacks: python, bash, csharp
<!-- y9ut-122e -->
