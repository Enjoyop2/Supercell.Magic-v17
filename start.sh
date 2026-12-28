#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)"
CONFIGURATION="Debug"
DO_BUILD=1
INCLUDE_OPTIONAL=0

while [[ $# -gt 0 ]]; do
    case "$1" in
        --no-build)
            DO_BUILD=0
            shift
            ;;
        --all)
            INCLUDE_OPTIONAL=1
            shift
            ;;
        --configuration|-c)
            if [[ $# -lt 2 ]]; then
                echo "Error: $1 requires an argument (Debug or Release)" >&2
                exit 1
            fi
            CONFIGURATION="$2"
            shift 2
            ;;
        --help|-h)
            echo "Usage: $0 [--no-build] [--all] [--configuration Debug|Release]"
            exit 0
            ;;
        *)
            echo "Unknown option: $1" >&2
            exit 1
            ;;
    esac
done

CALLER_PWD="$(pwd -P)"

resolve_caller_path() {
    local p="$1"
    if [[ "$p" = /* ]]; then
        printf '%s' "$p"
    else
        printf '%s/%s' "$CALLER_PWD" "$p"
    fi
}

# Only export MAGIC_CONFIG_DIR when explicitly provided by the caller so default boots
# resolve v17 assets/ before repository www/data/ fallbacks.
if [[ -n "${MAGIC_CONFIG_DIR:-}" ]]; then
    RESOLVED_CONFIG_DIR="$(resolve_caller_path "$MAGIC_CONFIG_DIR")"
    if [[ ! -d "$RESOLVED_CONFIG_DIR" ]]; then
        echo "[start.sh] MAGIC_CONFIG_DIR does not exist: $RESOLVED_CONFIG_DIR" >&2
        exit 1
    fi
    export MAGIC_CONFIG_DIR="$(cd "$RESOLVED_CONFIG_DIR" && pwd -P)"
fi

if [[ -n "${MAGIC_ASSETS_DIR:-}" ]]; then
    RESOLVED_ASSETS_DIR="$(resolve_caller_path "$MAGIC_ASSETS_DIR")"
    if [[ ! -d "$RESOLVED_ASSETS_DIR" ]]; then
        echo "[start.sh] MAGIC_ASSETS_DIR does not exist: $RESOLVED_ASSETS_DIR" >&2
        exit 1
    fi
    if [[ ! -f "$RESOLVED_ASSETS_DIR/fingerprint.json" ]]; then
        echo "[start.sh] MAGIC_ASSETS_DIR is missing fingerprint.json: $RESOLVED_ASSETS_DIR" >&2
        exit 1
    fi
    export MAGIC_ASSETS_DIR="$(cd "$RESOLVED_ASSETS_DIR" && pwd -P)"
else
    export MAGIC_ASSETS_DIR="$SCRIPT_DIR/assets"
fi

if [[ -n "${MAGIC_SQLITE_PATH:-}" ]]; then
    RESOLVED_SQLITE_PATH="$(resolve_caller_path "$MAGIC_SQLITE_PATH")"
    SQLITE_PARENT="$(dirname "$RESOLVED_SQLITE_PATH")"
    mkdir -p "$SQLITE_PARENT"
    export MAGIC_SQLITE_PATH="$(cd "$SQLITE_PARENT" && pwd -P)/$(basename "$RESOLVED_SQLITE_PATH")"
fi

export ASPNETCORE_URLS="${ASPNETCORE_URLS:-http://127.0.0.1:5050}"
LOG_DIR="${MAGIC_LOG_DIR:-$SCRIPT_DIR/logs}"
mkdir -p "$LOG_DIR"
export MAGIC_LOG_DIR="$(cd "$LOG_DIR" && pwd -P)"

SERVICES=(
    "Supercell.Magic.Servers.Admin"
    "Supercell.Magic.Servers.Proxy"
    "Supercell.Magic.Servers.Game"
    "Supercell.Magic.Servers.Home"
    "Supercell.Magic.Servers.War"
    "Supercell.Magic.Servers.Capital"
    "Supercell.Magic.Servers.Stream"
    "Supercell.Magic.Servers.Battle"
)

if [[ "$INCLUDE_OPTIONAL" -eq 1 ]]; then
    SERVICES+=(
        "Supercell.Magic.Servers.Chat"
        "Supercell.Magic.Servers.Scoring"
        "Supercell.Magic.Servers.Search"
    )
fi

if [[ "$DO_BUILD" -eq 1 ]]; then
    echo "[start.sh] Building solution ($CONFIGURATION)..."
    dotnet build "$SCRIPT_DIR/Supercell.Magic.sln" -c "$CONFIGURATION"
    if [[ "$INCLUDE_OPTIONAL" -eq 1 ]]; then
        dotnet build "$SCRIPT_DIR/Supercell.Magic.Servers.Scoring/Supercell.Magic.Servers.Scoring.csproj" -c "$CONFIGURATION"
    fi
fi

PIDS=()
CLEANED_UP=0

cleanup() {
    if [[ "$CLEANED_UP" -eq 1 ]]; then
        return
    fi
    CLEANED_UP=1

    if [[ "${#PIDS[@]}" -gt 0 ]]; then
        echo "[start.sh] Shutting down cluster services..."
        for pid in "${PIDS[@]}"; do
            if kill -0 "$pid" 2>/dev/null; then
                kill -TERM "$pid" 2>/dev/null || true
            fi
        done

        # Wait briefly for graceful shutdown, then force kill remaining children.
        for _ in 1 2 3 4 5 6 7 8 9 10; do
            alive=0
            for pid in "${PIDS[@]}"; do
                if kill -0 "$pid" 2>/dev/null; then
                    alive=1
                    break
                fi
            done
            if [[ "$alive" -eq 0 ]]; then
                break
            fi
            sleep 0.2
        done

        for pid in "${PIDS[@]}"; do
            if kill -0 "$pid" 2>/dev/null; then
                kill -KILL "$pid" 2>/dev/null || true
            fi
        done

        for pid in "${PIDS[@]}"; do
            wait "$pid" 2>/dev/null || true
        done
    fi
}

on_signal() {
    cleanup
    exit 0
}

trap on_signal INT TERM
trap cleanup EXIT

start_service() {
    local svc="$1"
    local dll="$SCRIPT_DIR/$svc/bin/$CONFIGURATION/net8.0/$svc.dll"
    local log_file="$LOG_DIR/$svc.log"

    if [[ ! -f "$dll" ]]; then
        echo "[start.sh] Missing compiled assembly: $dll" >&2
        exit 1
    fi

    echo "[start.sh] Starting $svc (log: $log_file)..."
    dotnet "$dll" >"$log_file" 2>&1 &
    local pid=$!
    PIDS+=("$pid")
}

# Start Admin first so Proxy and peer services leave MAINTENANCE upon connecting.
start_service "${SERVICES[0]}"
sleep 1

for ((i = 1; i < ${#SERVICES[@]}; i++)); do
    start_service "${SERVICES[$i]}"
done

echo "[start.sh] Cluster started (${#PIDS[@]} services). Press Ctrl+C to stop."

# Keep foreground process alive while services run and wake cleanly on signals.
while true; do
    for pid in "${PIDS[@]}"; do
        if ! kill -0 "$pid" 2>/dev/null; then
            echo "[start.sh] A cluster service (pid $pid) exited unexpectedly. Check $LOG_DIR." >&2
            exit 1
        fi
    done
    sleep 1 &
    wait $! 2>/dev/null || true
done
