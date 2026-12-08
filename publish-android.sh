#!/usr/bin/env bash
set -euo pipefail

repo_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd -P)"
project="$repo_dir/src/DotnetMauiApps/DotnetMauiApps.csproj"
env_file="$repo_dir/.env"

if [[ ! -f "$env_file" ]]; then
    printf 'Missing %s. Copy .env.example to .env and fill in your signing details.\n' "$env_file" >&2
    exit 1
fi

# .env is a trusted local Bash configuration file. Never enable shell tracing here.
set +x
# shellcheck source=/dev/null
source "$env_file"

for name in ANDROID_KEYSTORE_PATH ANDROID_KEY_ALIAS ANDROID_KEYSTORE_PASSWORD ANDROID_KEY_PASSWORD; do
    if [[ -z "${!name:-}" ]]; then
        printf 'Missing required setting: %s\n' "$name" >&2
        exit 1
    fi
done

if [[ "$ANDROID_KEYSTORE_PATH" = /* ]]; then
    keystore="$ANDROID_KEYSTORE_PATH"
else
    keystore="$repo_dir/$ANDROID_KEYSTORE_PATH"
fi
if [[ ! -f "$keystore" || ! -r "$keystore" ]]; then
    printf 'Keystore is missing or unreadable: %s\n' "$keystore" >&2
    exit 1
fi
if ! command -v dotnet >/dev/null 2>&1; then
    printf 'dotnet is not installed or not on PATH.\n' >&2
    exit 1
fi

# AAB signing does not support env: password references. Restrict temporary
# files to the current user and remove them even when publishing fails.
umask 077
secret_dir="$(mktemp -d "${TMPDIR:-/tmp}/maui-signing.XXXXXXXX")"
cleanup() { rm -f -- "$secret_dir/store-password" "$secret_dir/key-password"; rmdir -- "$secret_dir"; }
trap cleanup EXIT
printf '%s' "$ANDROID_KEYSTORE_PASSWORD" > "$secret_dir/store-password"
printf '%s' "$ANDROID_KEY_PASSWORD" > "$secret_dir/key-password"
unset ANDROID_KEYSTORE_PASSWORD ANDROID_KEY_PASSWORD

dotnet publish "$project" -f net11.0-android -c Release \
    -p:AndroidPackageFormats=aab \
    -p:AndroidKeyStore=true \
    "-p:AndroidSigningKeyStore=$keystore" \
    "-p:AndroidSigningKeyAlias=$ANDROID_KEY_ALIAS" \
    "-p:AndroidSigningStorePass=file:$secret_dir/store-password" \
    "-p:AndroidSigningKeyPass=file:$secret_dir/key-password"

printf '\nSigned AAB output: %s\n' "$repo_dir/src/DotnetMauiApps/bin/Release/net11.0-android/publish/"
