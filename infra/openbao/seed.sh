#!/bin/sh
# Seeds a fresh OpenBao dev server: KV v2 at secret/, a sample policy and AppRole, and one fake secret.
# Safe to run more than once. The real per-service policies and AppRoles arrive in stage 2.
set -eu

export BAO_ADDR="${BAO_ADDR:-http://127.0.0.1:8200}"
export BAO_TOKEN="${BAO_DEV_ROOT_TOKEN_ID}"

until bao status >/dev/null 2>&1; do
  sleep 0.5
done

# Dev mode already mounts a KV v2 engine at secret/; enable it only when it is missing.
if ! bao secrets list -format=json | grep -q '"secret/"'; then
  bao secrets enable -path=secret -version=2 kv
fi

bao policy write rotamo-sample - <<'POLICY'
path "secret/data/rotamo/sample/*" {
  capabilities = ["read"]
}
path "secret/metadata/rotamo/sample/*" {
  capabilities = ["list", "read"]
}
POLICY

if ! bao auth list -format=json | grep -q '"approle/"'; then
  bao auth enable approle
fi

bao write auth/approle/role/rotamo-sample \
  token_policies=rotamo-sample \
  token_ttl=1h \
  token_max_ttl=4h

bao kv put secret/rotamo/sample/example \
  api-key=fake-development-key \
  note="Fictitious secret seeded for local development"

echo "OpenBao seed complete"
