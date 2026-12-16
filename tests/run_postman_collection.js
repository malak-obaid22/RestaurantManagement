// Runs the Postman collection file itself (requests, variables, pre-request and test scripts)
// against the running API, using a small stand-in for Postman's `pm` object.
// Usage: node tests/run_postman_collection.js postman/RestaurantManagement.postman_collection.json
// Needs Node 18+ (built-in fetch). This is only a check; in Postman use "Run collection".
const fs = require("fs");

const file = process.argv[2] || "postman/RestaurantManagement.postman_collection.json";
const collection = JSON.parse(fs.readFileSync(file, "utf8"));
const vars = Object.fromEntries((collection.variable || []).map(v => [v.key, String(v.value)]));

const replaceIn = s => s.replace(/\{\{(\w+)\}\}/g, (m, k) => (k in vars ? String(vars[k]) : m));

function expect(actual) {
  const fail = msg => { throw new Error(msg); };
  const api = {
    eql: v => { if (JSON.stringify(actual) !== JSON.stringify(v)) fail(`expected ${JSON.stringify(v)}, got ${JSON.stringify(actual)}`); },
    include: v => { if (!String(actual).includes(v)) fail(`expected "${actual}" to include "${v}"`); },
    closeTo: (v, d) => { if (typeof actual !== "number" || Math.abs(actual - v) > d) fail(`expected ${v}±${d}, got ${actual}`); },
    least: v => { if (!(actual >= v)) fail(`expected at least ${v}, got ${actual}`); },
    most: v => { if (!(actual <= v)) fail(`expected at most ${v}, got ${actual}`); },
  };
  api.to = { eql: api.eql, include: api.include, be: { closeTo: api.closeTo, at: { least: api.least, most: api.most } } };
  return api;
}

async function main() {
  let requests = 0, testsPassed = 0, testsFailed = 0;
  const failures = [];
  const pre = (collection.event || []).filter(e => e.listen === "prerequest").flatMap(e => e.script.exec).join("\n");

  for (const folder of collection.item) {
    for (const item of folder.item) {
      const pm = {
        info: { requestName: item.name },
        collectionVariables: { get: k => vars[k], set: (k, v) => { vars[k] = v; } },
        variables: { replaceIn },
      };
      new Function("pm", pre)(pm);

      const req = item.request;
      const url = replaceIn(req.url.raw).replace(/ /g, "%20");
      const headers = Object.fromEntries((req.header || []).map(h => [h.key, replaceIn(h.value)]));
      const body = req.body ? replaceIn(req.body.raw) : undefined;
      const res = await fetch(url, { method: req.method, headers, body });
      const text = await res.text();
      requests++;

      pm.response = {
        code: res.status,
        json: () => JSON.parse(text),
        to: { have: { status: s => { if (res.status !== s) throw new Error(`status ${res.status}, expected ${s}`); } } },
      };
      pm.test = (name, fn) => {
        try { fn(); testsPassed++; }
        catch (e) { testsFailed++; failures.push(`${folder.name} / ${item.name}: ${name}: ${e.message}`); }
      };
      pm.expect = expect;

      const script = (item.event || []).filter(e => e.listen === "test").flatMap(e => e.script.exec).join("\n");
      try { new Function("pm", script)(pm); }
      catch (e) { testsFailed++; failures.push(`${folder.name} / ${item.name}: script error: ${e.message}`); }
    }
  }
  console.log(`${requests} requests, ${testsPassed} tests passed, ${testsFailed} failed`);
  failures.forEach(f => console.log("FAIL " + f));
  process.exit(testsFailed ? 1 : 0);
}

main().catch(e => { console.error(e); process.exit(1); });
