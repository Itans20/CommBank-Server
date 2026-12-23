# Forage — Goal icons (Tasks 1–5)

The server changes in this branch add nullable goal icons, complete coverage of the user-specific goal route, and include automated verification using an isolated MongoDB instance. The React frontend belongs to a separate repository; its combined Task 2–3 changes are provided as a patch, not as server source files.

## Apply the web changes

In a checkout of the original fencer-so/CommBank-Web repository (base commit 73f96cf7b0643bed424ba8dcd837ae1e26d4dfcc), run:

```sh
git apply --check /path/to/CommBank-Server/forage/frontend/goal-icons.patch
git apply /path/to/CommBank-Server/forage/frontend/goal-icons.patch
npm install --legacy-peer-deps
REACT_APP_API_ROOT=http://localhost:5203 npm start
```

Use a local test server and database. Do not point a test run at a shared or production API. The patch also declares the missing Font Awesome core peer dependency. The original package lock is retained for existing packages and npm install updates it. The pre-existing updateGoal function already implements the PUT request; the new icon-selection handler calls it and only updates the Redux store after a successful save. API failures keep the existing icon visible and allow retry.

## Testing

- Backend: `dotnet test Server.sln` (requires the .NET 6 SDK).
- API: the Postman collection in `forage/tests/` checks GET, PUT, refresh, persistence, and user filtering with seeded test data.
- Frontend: the workflow applies the patch to the upstream web source, installs dependencies, builds the app, and exercises the actual API request helper against the isolated server.

The previous Task 1 integration run is recorded at https://github.com/Itans20/CommBank-Server/actions/runs/51250420635. This branch commits the goal model change that was previously only applied during that test run.
