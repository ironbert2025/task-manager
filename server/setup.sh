#!/usr/bin/env bash
# Usage: sudo bash setup.sh "<GitHub public key>"
set -euo pipefail

public_key="$1"
cd "$(dirname "$0")"

apt-get update
apt-get install -y nginx curl

# taskmanager runs the app; deploy is the user GitHub logs in as
id taskmanager &>/dev/null || useradd --system --shell /usr/sbin/nologin taskmanager
id deploy &>/dev/null || useradd --create-home --shell /bin/bash deploy

install -d -m 700 -o deploy -g deploy /home/deploy/.ssh
echo "$public_key" > /home/deploy/.ssh/authorized_keys
chown deploy:deploy /home/deploy/.ssh/authorized_keys
chmod 600 /home/deploy/.ssh/authorized_keys

install -d -o deploy -g deploy /opt/taskmanager /opt/taskmanager/releases
install -m 755 deploy.sh /opt/taskmanager/deploy.sh

# deploy may only restart this service, nothing else
echo 'deploy ALL=(root) NOPASSWD: /usr/bin/systemctl restart taskmanager' > /etc/sudoers.d/taskmanager
chmod 440 /etc/sudoers.d/taskmanager

install -m 644 taskmanager.service /etc/systemd/system/taskmanager.service
systemctl daemon-reload
systemctl enable taskmanager

install -m 644 nginx.conf /etc/nginx/sites-available/taskmanager
ln -sf ../sites-available/taskmanager /etc/nginx/sites-enabled/taskmanager
rm -f /etc/nginx/sites-enabled/default
nginx -t
systemctl reload nginx

echo "Server ready"
