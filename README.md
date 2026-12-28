# FixApiConnectionLeaks

> [!IMPORTANT]
> **This mod is no longer needed.** The connection leak was fixed in Resonite **2026.12.24.1224**.
> If you are on that version or later, remove `FixApiConnectionLeaks.dll` from your `rml_mods` folder.
> This repository is archived and no longer maintained.

A [ResoniteModLoader](https://github.com/resonite-modding-group/ResoniteModLoader) mod that fixes api.resonite.com requests all timing out (30s) after the client has been running for a while.

SkyFrost's `ApiClient.RunRequest` leaves retryable responses (429/5xx) undisposed with their body unread while it retries, so each one pins a pooled connection until the finalizer runs. Once all `MaxConnectionsPerServer` (16) slots are taken, every following API request waits for a connection and times out.

This mod wraps SkyFrost's `HttpClient` handler and buffers the body of retryable responses before handing them back, so the connection is returned to the pool immediately. Those responses are also logged so you can see what the API is returning.

## Installation

1. Install [ResoniteModLoader](https://github.com/resonite-modding-group/ResoniteModLoader).
2. Place `FixApiConnectionLeaks.dll` into your `rml_mods` folder. This folder should be at `C:\Program Files (x86)\Steam\steamapps\common\Resonite\rml_mods` for a default install.
3. Start the game.
