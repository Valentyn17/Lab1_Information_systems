#!/bin/bash
set -euo pipefail
export DEBIAN_FRONTEND=noninteractive
apt-get -o Acquire::Retries=5 update
apt-get -o DPkg::Lock::Timeout=180 -o Acquire::Retries=5 install -y docker.io curl ec2-instance-connect
systemctl enable --now docker

cat > /usr/local/bin/start-matchday <<'SCRIPT'
#!/bin/bash
set -euo pipefail
image=ghcr.io/valentyn17/lab1:latest
if ! docker image inspect "$image" >/dev/null 2>&1; then
  docker pull "$image"
fi
if docker container inspect lab1 >/dev/null 2>&1; then
  docker start lab1
else
  docker run -d --name lab1 --restart unless-stopped -p 80:8080 \
    -e ASPNETCORE_URLS=http://+:8080 "$image"
fi
curl -fsS --retry 12 --retry-all-errors --retry-delay 2 --max-time 8 http://localhost/api/matches -o /dev/null
if docker container inspect watchtower >/dev/null 2>&1; then
  docker start watchtower
else
  auth=()
  if [[ -f /root/.docker/config.json ]]; then
    auth=(-v /root/.docker/config.json:/config.json:ro)
  fi
  docker run -d --name watchtower --restart unless-stopped \
    -v /var/run/docker.sock:/var/run/docker.sock "${auth[@]}" \
    nickfedor/watchtower --interval 60 lab1
fi
docker ps
SCRIPT
chmod 700 /usr/local/bin/start-matchday
if docker pull ghcr.io/valentyn17/lab1:latest; then
  /usr/local/bin/start-matchday
else
  echo 'GHCR pull failed. Check network or sign in with sudo docker login ghcr.io -u Valentyn17 and run sudo /usr/local/bin/start-matchday.'
fi
