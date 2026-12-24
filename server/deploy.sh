#!/usr/bin/env bash
# Usage: deploy.sh <commit>
set -euo pipefail

commit="$1"
[[ "$commit" =~ ^[0-9a-f]{40}$ ]] || { echo "Invalid commit"; exit 1; }

base=/opt/taskmanager
package="/tmp/task-manager-$commit.tar.gz"
release="$base/releases/$commit"
previous="$(readlink "$base/current" || true)"

activate() {
    ln -sfn "$1" "$base/current"
    sudo systemctl restart taskmanager
}

mkdir -p "$release"
tar -xzf "$package" -C "$release"
rm "$package"
touch "$release"
activate "$release"

for _ in {1..20}; do
    if [[ "$(curl -fs http://127.0.0.1:5000/health || true)" == "$commit" ]]; then
        echo "Version $commit is live"
        ls -1dt "$base"/releases/* | tail -n +6 | xargs -r rm -rf
        exit 0
    fi
    sleep 1
done

echo "The new version did not respond"
if [[ -n "$previous" && "$previous" != "$release" ]]; then
    activate "$previous"
    echo "Rolled back to the previous version"
fi
exit 1
