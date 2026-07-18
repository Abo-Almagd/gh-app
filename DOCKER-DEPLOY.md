# Run the Team 1 app — App on Machine A, Database on Machine B

This is a **learning project**, so everything is kept simple: plain HTTP, no HTTPS,
no special headers, no extra setup. Docker on both machines, edit one file, one command each.

```
   ┌──────────────────────────┐         ┌──────────────────────────┐
   │  Machine A — APP          │  3306   │  Machine B — DATABASE     │
   │  docker compose           │ ──────► │  docker compose           │
   │  -f docker-compose.app.yml│         │  -f docker-compose.db.yml │
   │  http://<A>:8080          │         │  mysql:8.0                │
   └──────────────────────────┘         └──────────────────────────┘
```

**Prerequisite:** Docker installed on both machines
(`curl -fsSL https://get.docker.com | sh` on Linux).

---

## Step 1 — Fill in `.env` (once)

In the project folder:
```bash
cp .env.example .env
```
Edit `.env` and set:
- `DB_SERVER_IP` = **Machine B's IP** (how the app finds the database)
- `DB_SERVER_VERSION` = Machine B's MySQL version (run `SELECT VERSION();`)
- the passwords (any values you like for learning)

Copy the same `.env` to both machines.

---

## Step 2 — Machine B: start the database

Copy `docker-compose.db.yml` + `.env` to Machine B, then:
```bash
docker compose -f docker-compose.db.yml up -d
```
MySQL starts, creates the `ParticipantsDb` database and the app user automatically.
Data is kept in a Docker volume so it survives restarts.

---

## Step 3 — Machine A: start the app

Copy the **whole project** + `.env` to Machine A, then:
```bash
docker compose -f docker-compose.app.yml up -d --build
```
The app builds, connects to MySQL on Machine B (using `DB_SERVER_IP`), creates the tables,
and seeds the users + sample team members on first run.

---

## Step 4 — Open it

In a browser go to `http://<MACHINE_A_IP>:8080` and log in:

| Role   | Email           | Password    |
|--------|-----------------|-------------|
| Admin  | admin@app.com   | `Admin@123` |
| Viewer | user@app.com    | `User@123`  |

That's it.

---

## Handy commands

```bash
# See what the app is doing
docker compose -f docker-compose.app.yml logs -f

# After changing the code (Machine A)
docker compose -f docker-compose.app.yml up -d --build

# Stop
docker compose -f docker-compose.app.yml down
docker compose -f docker-compose.db.yml  down    # DB data is kept in the volume
```

## If the app can't reach the database

- Make sure port **3306** on Machine B is reachable from Machine A. Test from Machine A:
  `nc -zv <DB_SERVER_IP> 3306`
- Double-check `DB_SERVER_IP`, `DB_USER`, `DB_PASSWORD` in `.env` match on both machines.
- The app retries the DB connection for ~30s on startup, so give MySQL a moment to finish booting.

> **Just want one machine?** Run `docker compose up -d --build` (uses `docker-compose.yml`, which
> runs the app and MySQL together) and open `http://localhost:8080`.

> **Note:** the Docker image wasn't built on the workstation these files were authored on
> (virtualization was disabled there). Run the commands above on a machine with Docker; the
> `Dockerfile` compiles the app inside the build container.
