// Execute the real patched API module against the isolated development server.
const assert = require('node:assert/strict')
const fs = require('node:fs')
const path = require('node:path')
const { createRequire } = require('node:module')
const web = process.argv[2]
const fromWeb = createRequire(path.join(web, 'package.json'))
const ts = fromWeb('typescript')
const source = fs.readFileSync(path.join(web, 'src/api/lib.ts'), 'utf8')
const compiled = ts.transpileModule(source, {
  compilerOptions: { module: ts.ModuleKind.CommonJS, esModuleInterop: true }
}).outputText
const userId = '64b000000000000000000001'
const goalId = '64a000000000000000000001'
const m = { exports: {} }
new Function('require', 'module', 'exports', compiled)(
  (name) => name === '../data/user' ? { user: { id: userId } } : fromWeb(name),
  m, m.exports
)
async function main() {
  const { getGoals, updateGoal } = m.exports
  const initial = await getGoals()
  assert.equal(initial.length, 2)
  const goal = initial.find(g => g.id === goalId)
  assert.ok(goal)
  assert.equal(goal.icon, '✈️')
  const updated = { ...goal, icon: '🎯' }
  assert.equal(await updateGoal(goalId, updated), true)
  const reloaded = await getGoals()
  assert.deepEqual(reloaded.find(g => g.id === goalId), updated)
  assert.equal(await updateGoal('64a000000000000000000099', updated), false)
  console.log('PASS: client PUT, refresh GET, preserved fields, and missing goal handling.')
}
main().catch(error => { console.error(error); process.exitCode = 1 })
