# Supercell.Magic (v17.360.13)

> Stop being a JVM slave! Get good. Get [atrasisclash.net](https://atrasisclash.net/).

![Clash of Clans v17.360.13](image.jpg)

A Clash of Clans **v17.360.13** private server written in C# (.NET 8), based on [Mimi8298/Supercell.Magic](https://github.com/Mimi8298/Supercell.Magic).

## Features

- Full v17.360.13 Home Village, Builder Base 2.0, Clan Capital, Clan Wars, CWL, Legend League, Clan Games, Clan Notices, Trader, and Reengagement support
- Multi-service architecture (Proxy, Game, Home, Battle, War, Capital, Stream, Chat, Scoring, Search, Admin)
- Pluggable storage: **SQLite** (zero-config default) and **PostgreSQL**
- Built-in LAN Web Admin panel (`http://127.0.0.1:5050`)
- Ready-to-use `assets/` included

## Client APKs

- **Original APK:** [Download from Google Drive](https://drive.google.com/file/d/1HdnP9zocYi-DX5pwJZqSD5NTbUfRxAN9/view?usp=sharing)
- **APK with Debug Menu:** [Download from Google Drive](https://drive.google.com/file/d/1HdnP9zocYi-DX5pwJZqSD5NTbUfRxAN9/view?usp=sharing) *(Note: to use the Debug Menu, run the **Debug** build of the server: `./start.sh --no-build --all -c Debug`)*

> The server public key is already replaced in the APK — you only need to replace `gamea.clashofclans.com` with your server IP/hostname.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Linux or macOS (`bash`)

## How to Run

1. **Build the solution:**
   ```bash
   dotnet build Supercell.Magic.sln -c Release
   ```

2. **Start all services (localhost):**
   ```bash
   ./start.sh --no-build --all -c Release
   ```

3. **Start listening on LAN (`0.0.0.0`):**
   ```bash
   MAGIC_PROXY_HOST=0.0.0.0 ASPNETCORE_URLS=http://0.0.0.0:5050 ./start.sh --no-build --all -c Release
   ```
   - Game server (Proxy): port `9339`
   - Web Admin UI: `http://<server-ip>:5050`
   - Use `-c Debug` instead of `-c Release` if you want a debug build.

### Configuration (`www/`)

- `www/environment.json` — database provider (`sqlite` or `postgresql`), connection string, and service endpoints.
- `www/gameplay.json` — gameplay toggles (Friendly Challenges, strict checksum, etc.).
- `www/resource.json` — CDN `contentUrls` / `chronosContentUrls` sent to clients on login.

You can also override paths via environment variables: `MAGIC_ASSETS_DIR`, `MAGIC_DB_PROVIDER` (`sqlite` | `postgresql`), `MAGIC_SQLITE_PATH`, `MAGIC_POSTGRES_CONNECTION`, `MAGIC_PROXY_HOST`, `ASPNETCORE_URLS`.

## Credits

This project is based on **[Supercell.Magic](https://github.com/Mimi8298/Supercell.Magic)** by **Mimi8298**.

## License

- New code and modifications in this repository are licensed under the **GNU Affero General Public License v3.0 (AGPL-3.0)** — see [LICENSE](LICENSE).
- **All original code from Mimi8298 is distributed with no license.**
